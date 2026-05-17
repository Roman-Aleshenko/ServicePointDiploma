using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _dbcontext;
        private readonly PasswordHasher _passwordHasher;
        private readonly IEmailService _emailService;

        public ProfileService(ApplicationDbContext dbContext, PasswordHasher passwordHasher, IEmailService emailService)
        {
            _dbcontext = dbContext;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
        }

        // ---------- Свой профиль (расширенный) ----------
        public async Task<ProfileResponse?> GetProfileAsync(int userId)
        {
            var user = await _dbcontext.UserAccounts
                .Include(u => u.PerformerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var response = new ProfileResponse
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                Role = user.Role.ToString()
            };

            // Если пользователь – мастер, добавляем поля
            if (user.PerformerProfile != null)
            {
                var p = user.PerformerProfile;
                response.PerformerId = p.Id;
                response.Rating = p.Rating;
                response.RatingCount = p.RatingCount;
                response.CompletedOrdersCount = p.CompletedOrdersCount;
                response.Description = p.Description;
                response.PortfolioUrl = p.PortfolioUrl;
                response.Certificates = p.Certificates;
                response.IsRemoteWorker = p.IsRemoteWorker;
                response.BusinessLatitude = p.BusinessLatitude;
                response.BusinessLongitude = p.BusinessLongitude;
                response.BusinessAddressText = p.BusinessAddressText;
            }

            return response;
        }

        // ---------- Публичный профиль мастера ----------
        public async Task<PublicPerformerProfileResponse?> GetPublicPerformerProfileAsync(int performerId)
        {
            var performer = await _dbcontext.Performers
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == performerId);

            if (performer == null) return null;

            return new PublicPerformerProfileResponse
            {
                PerformerId = performer.Id,
                UserId = performer.UserId,
                Name = performer.User?.Name ?? "",
                City = performer.User?.City,
                Rating = performer.Rating,
                RatingCount = performer.RatingCount,
                CompletedOrdersCount = performer.CompletedOrdersCount,
                Description = performer.Description,
                PortfolioUrl = performer.PortfolioUrl,
                Certificates = performer.Certificates,
                IsRemoteWorker = performer.IsRemoteWorker,
                BusinessLatitude = performer.BusinessLatitude,
                BusinessLongitude = performer.BusinessLongitude,
                BusinessAddressText = performer.BusinessAddressText
            };
        }

        // ---------- Обновление общих полей ----------
        // внутри класса ProfileService

        public async Task<bool> UpdateProfileAsync(int userId, UpdateProfileRequest request)
        {
            var user = await _dbcontext.UserAccounts.FindAsync(userId);
            if (user == null) return false;

            // Обновляем только те поля, которые были переданы
            if (request.Name != null) user.Name = request.Name;
            if (request.PhoneNumber != null) user.PhoneNumber = request.PhoneNumber;
            if (request.City != null) user.City = request.City;
            user.UpdatedAt = DateTime.UtcNow;

            // Если есть мастерские поля, обновляем их (пользователь может и не быть мастером – просто проигнорируем)
            if (request.Description != null || request.PortfolioUrl != null || request.Certificates != null)
            {
                var performer = await _dbcontext.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
                if (performer != null)
                {
                    if (request.Description != null) performer.Description = request.Description;
                    if (request.PortfolioUrl != null) performer.PortfolioUrl = request.PortfolioUrl;
                    if (request.Certificates != null) performer.Certificates = request.Certificates;
                }
                // Если пользователь не мастер – просто не обновляем эти поля, ошибки не будет
            }

            await _dbcontext.SaveChangesAsync();
            return true;
        }

        // ---------- Смена пароля ----------
        public async Task<bool> UpdatePasswordAsync(int userId, UpdatePasswordRequest request)
        {
            var user = await _dbcontext.UserAccounts.FindAsync(userId);
            if (user == null) return false;

            if (!_passwordHasher.Verify(request.OldPassword, user.PasswordHash))
                return false;

            if (_passwordHasher.Verify(request.NewPassword, user.PasswordHash))
                return false; // новый пароль совпадает со старым

            if (request.NewPassword.Length < 8)
                return false;

            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            var activeRefreshTokens = await _dbcontext.RefreshTokens
                .Where(u => u.UserId == user.Id && !u.IsUsed).ToListAsync();
            foreach (var token in activeRefreshTokens)
            {
                token.IsUsed = true;
                token.UsedAt = DateTime.UtcNow;
            }

            await _dbcontext.SaveChangesAsync();
            return true;
        }

        // ---------- Стать мастером ----------
        public async Task<bool> BecomePerformerAsync(int userId, BecomePerformerRequest request)
        {
            var user = await _dbcontext.UserAccounts
                .Include(u => u.PerformerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return false;
            if (user.PerformerProfile != null) return false;

            var performer = new Performer
            {
                UserId = user.Id,
                Description = request.Description,
                PortfolioUrl = request.PortfolioUrl,
                Certificates = request.Certificates,
                Rating = 0,
                RatingCount = 0,
                CompletedOrdersCount = 0
            };

            _dbcontext.Performers.Add(performer);
            await _dbcontext.SaveChangesAsync();
            return true;
        }


        // ---------- Смена режима работы ----------
        public async Task<bool> ChangeWorkModeAsync(int userId, ChangeWorkModeRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                var user = await _dbcontext.UserAccounts.FindAsync(userId);
                if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash!))
                    return false;
            }

            var performer = await _dbcontext.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return false;

            if (!request.IsRemoteWorker)
            {
                bool hasStoredAddress = !string.IsNullOrWhiteSpace(performer.BusinessAddressText);

                bool hasNewAddress = request.BusinessLatitude.HasValue
                                   && request.BusinessLongitude.HasValue
                                   && !string.IsNullOrWhiteSpace(request.BusinessAddressText);

                if (!hasStoredAddress && !hasNewAddress)
                {
                    // Ищем компанию мастера: сначала через BusinessPerformers, затем по OwnerId
                    var business = await _dbcontext.BusinessPerformers
                        .Where(bp => bp.PerformerId == performer.Id && bp.IsActive)
                        .Select(bp => bp.Business)
                        .FirstOrDefaultAsync()
                        ?? await _dbcontext.Businesses.FirstOrDefaultAsync(b => b.OwnerId == userId);

                    if (business == null) return false;

                    performer.BusinessLatitude = business.Latitude;
                    performer.BusinessLongitude = business.Longitude;
                    performer.BusinessAddressText = business.AddressText;
                }
                else if (hasNewAddress)
                {
                    performer.BusinessLatitude = request.BusinessLatitude.Value;
                    performer.BusinessLongitude = request.BusinessLongitude.Value;
                    performer.BusinessAddressText = request.BusinessAddressText;
                }
            }

            performer.IsRemoteWorker = request.IsRemoteWorker;

            var allServices = await _dbcontext.Services
                .Where(s => s.PerformerId == performer.Id)
                .ToListAsync();

            foreach (var service in allServices)
            {
                if (service.BusinessId != null)
                {
                    // Услуга компании: при переходе в выездной — скрываем (недоступна для записи),
                    // при возврате в стационарный — снова активируем.
                    service.IsActive = !request.IsRemoteWorker;
                }
                else
                {
                    // Личная услуга: меняем флаг выездной/стационарной.
                    service.IsRemote = request.IsRemoteWorker;
                }
            }

            // Отменяем только будущие заказы по личным услугам мастера.
            // Заказы в рамках компании (BusinessId != null у OrderItem) остаются —
            // компания их обрабатывает сама.
            var tomorrow = DateTime.UtcNow.Date.AddDays(1);
            var futurePersonalOrders = await _dbcontext.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .Where(o => o.PerformerId == performer.Id
                    && o.StartTime.Date >= tomorrow
                    && o.Status != OrderStatus.Cancelled
                    && o.Status != OrderStatus.Completed)
                .ToListAsync();

            // Отменяем только те заказы, где все услуги — личные (не привязаны к компании)
            var ordersToCancel = futurePersonalOrders
                .Where(o => o.Items.All(i =>
                {
                    var svc = allServices.FirstOrDefault(s => s.Id == i.ServiceId);
                    return svc?.BusinessId == null;
                }))
                .ToList();

            string reason = request.IsRemoteWorker
                ? "Мастер перешёл на выездной формат работы"
                : "Мастер перешёл на стационарный формат работы";

            foreach (var order in ordersToCancel)
            {
                order.Status = OrderStatus.Cancelled;
                order.CancellationReason = reason;
                order.CancelledByPerformer = true;
            }

            // СНАЧАЛА СОХРАНЯЕМ ВСЕ ИЗМЕНЕНИЯ
            await _dbcontext.SaveChangesAsync();

            // ПОТОМ ПЫТАЕМСЯ ОТПРАВИТЬ ПИСЬМА (ошибки не прерывают выполнение)
            foreach (var order in ordersToCancel)
            {
                if (order.Customer != null)
                {
                    try
                    {
                        string body = $@"
                    <h2>Ваш заказ №{order.Id} отменён</h2>
                    <p><b>Причина:</b> {reason}</p>
                    <p><b>Дата и время:</b> {order.StartTime:yyyy-MM-dd HH:mm}</p>
                    <p>Вы можете записаться к другому мастеру или выбрать новое время.</p>";
                        await _emailService.SendAsync(order.Customer.Email,
                            "Отмена заказа из-за изменения режима работы", body);
                    }
                    catch (Exception ex)
                    {
                        // Логируем ошибку, но не прерываем процесс
                        // _logger.LogWarning(ex, "Не удалось отправить email об отмене заказа {OrderId}", order.Id);
                    }
                }
            }

            return true;
        }

        // ---------- Обновить бизнес-адрес ----------
        public async Task<bool> UpdateBusinessAddressAsync(int userId, UpdateBusinessAddressRequest request)
        {
            var performer = await _dbcontext.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return false;

            performer.BusinessLatitude = request.Latitude;
            performer.BusinessLongitude = request.Longitude;
            performer.BusinessAddressText = request.AddressText;

            await _dbcontext.SaveChangesAsync();
            return true;
        }
    }
}