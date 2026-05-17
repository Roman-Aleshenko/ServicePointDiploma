using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Hubs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly ApplicationDbContext _context;

        private readonly IHubContext<ChatHub> _hubContext;

        private readonly IEmailService _emailService;


        public BusinessService(ApplicationDbContext context, IHubContext<ChatHub> hubContext, IEmailService emailService)
        {
            _context = context;
            _hubContext = hubContext;
            _emailService = emailService;
        }

        public async Task<BusinessResponse> CreateBusinessAsync(int userId, CreateBusinessRequest request)
        {
            var user = await _context.UserAccounts.FindAsync(userId);
            if (user == null) throw new Exception("Пользователь не найден");

            var existing = await _context.Businesses.FirstOrDefaultAsync(b => b.OwnerId == userId);
            if (existing != null)
                throw new InvalidOperationException("У вас уже есть компания. Мастер может иметь только одну компанию.");

            var business = new Business
            {
                Name = request.Name,
                Description = request.Description,
                OwnerId = userId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                AddressText = request.AddressText,
                CreatedAt = DateTime.UtcNow
            };

            _context.Businesses.Add(business);
            await _context.SaveChangesAsync();

            // Добавляем владельца как исполнителя компании, чтобы он мог управлять графиком
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer != null)
            {
                bool alreadyMember = await _context.BusinessPerformers
                    .AnyAsync(bp => bp.BusinessId == business.Id && bp.PerformerId == performer.Id);
                if (!alreadyMember)
                {
                    _context.BusinessPerformers.Add(new BusinessPerformer
                    {
                        BusinessId = business.Id,
                        PerformerId = performer.Id,
                        IsActive = true
                    });
                    await _context.SaveChangesAsync();
                }
            }

            return new BusinessResponse
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                Latitude = business.Latitude,
                Longitude = business.Longitude,
                AddressText = business.AddressText
            };
        }

        public async Task<BusinessResponse?> GetMyBusinessAsync(int userId)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.OwnerId == userId);
            if (business == null) return null;

            return new BusinessResponse
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                Latitude = business.Latitude,
                Longitude = business.Longitude,
                AddressText = business.AddressText
            };
        }

        public async Task<bool> AddPerformerAsync(int userId, int businessId, AddPerformerToBusinessRequest request)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.Id == businessId && b.OwnerId == userId);
            if (business == null) return false;

            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.Id == request.PerformerId);
            if (performer == null) return false;

            bool alreadyIn = await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == businessId && bp.PerformerId == performer.Id);
            if (alreadyIn) return false;

            _context.BusinessPerformers.Add(new BusinessPerformer
            {
                BusinessId = businessId,
                PerformerId = performer.Id,
                IsActive = true
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemovePerformerAsync(int userId, int businessId, int performerId)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.Id == businessId && b.OwnerId == userId);
            if (business == null) return false;

            var bp = await _context.BusinessPerformers
                .FirstOrDefaultAsync(bp => bp.BusinessId == businessId && bp.PerformerId == performerId && bp.IsActive);
            if (bp == null) return false;

            // Получаем пользователя-мастера
            var performerUser = await _context.Performers
                .Include(p => p.User)
                .Where(p => p.Id == performerId)
                .Select(p => p.User)
                .FirstOrDefaultAsync();

            if (performerUser != null)
            {
                // Отправка email
                string emailBody = $@"
            <h2>Вы были уволены из компании «{business.Name}»</h2>
            <p>Ваш доступ к услугам этой компании прекращён.</p>";
                try
                {
                    await _emailService.SendAsync(performerUser.Email, "Увольнение из компании", emailBody);
                }
                catch { /* игнорируем ошибки отправки */ }

                // Сохранение и отправка чат‑сообщения
                var chatMsg = new ChatMessage
                {
                    OrderId = null,
                    SenderId = userId,          // администратор
                    ReceiverId = performerUser.Id,
                    Text = $"Вы были уволены из компании **{business.Name}**. Ваш доступ прекращён.",
                    SentAt = DateTime.UtcNow
                };
                _context.ChatMessages.Add(chatMsg);
                await _context.SaveChangesAsync();

                await _hubContext.Clients.User(performerUser.Id.ToString()).SendAsync("ReceiveMessage", new
                {
                    id = chatMsg.Id,
                    orderId = (int?)null,
                    senderUserId = chatMsg.SenderId,
                    text = chatMsg.Text,
                    sentAt = chatMsg.SentAt
                });

                // Копия администратору
                await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveMessage", new
                {
                    id = chatMsg.Id,
                    orderId = (int?)null,
                    senderUserId = chatMsg.SenderId,
                    text = chatMsg.Text,
                    sentAt = chatMsg.SentAt
                });
            }

            bp.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<PerformerShortDto>> GetPerformersAsync(int businessId)
        {
            return await _context.BusinessPerformers
                .Where(bp => bp.BusinessId == businessId && bp.IsActive)
                .Select(bp => new PerformerShortDto
                {
                    Id = bp.Performer.Id,
                    Name = bp.Performer.User.Name,
                    Rating = bp.Performer.Rating,
                    CompletedOrdersCount = bp.Performer.CompletedOrdersCount
                }).ToListAsync();
        }

        public async Task<ServiceResponse> CreateBusinessServiceAsync(int userId, CreateBusinessServiceRequest request)
        {
            var user = await _context.UserAccounts
                .Include(u => u.PerformerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user?.PerformerProfile == null)
                throw new Exception("Только мастер может создавать услуги компании");

            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.OwnerId == userId);
            if (business == null) throw new Exception("Вы не владелец компании");

            // Проверяем, что назначенный мастер состоит в компании
            bool isPerformerInBusiness = await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == business.Id && bp.PerformerId == request.PerformerId && bp.IsActive);
            if (!isPerformerInBusiness)
                throw new Exception("Мастер не является сотрудником компании");

            var service = new Service
            {
                Title = request.Title,
                Description = request.Description,
                DurationMinutes = request.DurationMinutes,
                Price = request.Price,
                Currency = request.Currency,
                IsRemote = false, // услуга компании всегда стационарна
                BusinessId = business.Id,
                PerformerId = request.PerformerId,
                CategoryId = request.CategoryId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return MapToDto(service);
        }

        // Обновление и удаление аналогичны, проверяя права владельца и принадлежность услуги компании
        // ...

        private static ServiceResponse MapToDto(Service service)
        {
            return new ServiceResponse
            {
                Id = service.Id,
                Title = service.Title,
                Description = service.Description,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Currency = service.Currency,
                IsRemote = service.IsRemote,
                IsActive = service.IsActive,
                PerformerId = service.PerformerId
            };
        }

        public async Task<ServiceResponse> UpdateBusinessServiceAsync(int userId, int serviceId, CreateBusinessServiceRequest request)
        {
            var user = await _context.UserAccounts
                .Include(u => u.PerformerProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user?.PerformerProfile == null)
                throw new Exception("Только мастер может изменять услуги компании");

            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.OwnerId == userId);
            if (business == null) throw new Exception("Вы не владелец компании");

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.BusinessId == business.Id);
            if (service == null) return null;

            bool isPerformerInBusiness = await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == business.Id && bp.PerformerId == request.PerformerId && bp.IsActive);
            if (!isPerformerInBusiness)
                throw new Exception("Мастер не является сотрудником компании");

            service.Title = request.Title;
            service.Description = request.Description;
            service.DurationMinutes = request.DurationMinutes;
            service.Price = request.Price;
            service.Currency = request.Currency;
            service.CategoryId = request.CategoryId;
            service.PerformerId = request.PerformerId;
            service.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToDto(service);
        }

        public async Task<bool> DeleteBusinessServiceAsync(int userId, int serviceId)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.OwnerId == userId);
            if (business == null) return false;

            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.BusinessId == business.Id);
            if (service == null) return false;

            service.IsActive = false;
            service.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }






        public async Task<List<ServiceResponse>> GetBusinessServicesAsync(int businessId)
        {
            return await _context.Services
                .Where(s => s.BusinessId == businessId && s.IsActive)
                .Select(s => new ServiceResponse
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    DurationMinutes = s.DurationMinutes,
                    Price = s.Price,
                    Currency = s.Currency,
                    IsRemote = s.IsRemote,
                    IsActive = s.IsActive,
                    PerformerId = s.PerformerId
                })
                .ToListAsync();
        }

        public async Task<PerformerShortDto?> FindPerformerByIdAsync(int performerId)
        {
            var performer = await _context.Performers
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == performerId);
            if (performer == null) return null;
            return new PerformerShortDto
            {
                Id = performer.Id,
                Name = performer.User?.Name ?? "",
                Rating = performer.Rating,
                CompletedOrdersCount = performer.CompletedOrdersCount
            };
        }

        // Проверка, что пользователь – владелец компании и мастер принадлежит этой компании
        private async Task<bool> CheckBusinessOwnerAndPerformer(int userId, int businessId, int performerId)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.Id == businessId && b.OwnerId == userId);
            if (business == null) return false;

            return await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == businessId && bp.PerformerId == performerId && bp.IsActive);
        }

        public async Task<List<WorkScheduleResponse>> GetPerformerScheduleAsync(int userId, int businessId, int performerId)
        {
            if (!await CheckBusinessOwnerAndPerformer(userId, businessId, performerId))
                return new List<WorkScheduleResponse>();

            var schedules = await _context.WorkSchedules
                .Where(ws => ws.PerformerId == performerId)
                .ToListAsync();

            return schedules.Select(ws => new WorkScheduleResponse
            {
                Id = ws.Id,
                DayOfWeek = ws.DayOfWeek,
                StartTime = ws.StartTime,
                EndTime = ws.EndTime,
                IsRemoteWork = ws.IsRemoteWork
            }).ToList();
        }

        public async Task<WorkScheduleResponse> CreateOrUpdatePerformerScheduleAsync(int userId, int businessId, int performerId, WorkScheduleRequest request)
        {
            if (!await CheckBusinessOwnerAndPerformer(userId, businessId, performerId))
                throw new UnauthorizedAccessException("Нет прав на изменение графика этого сотрудника");

            if (request.StartTime >= request.EndTime)
                throw new Exception("Время начала должно быть меньше времени окончания");

            var existing = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.PerformerId == performerId && ws.DayOfWeek == request.DayOfWeek);

            if (existing != null)
            {
                existing.StartTime = request.StartTime;
                existing.EndTime = request.EndTime;
                existing.IsRemoteWork = request.IsRemoteWork;
            }
            else
            {
                existing = new WorkSchedule
                {
                    PerformerId = performerId,
                    DayOfWeek = request.DayOfWeek,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    IsRemoteWork = request.IsRemoteWork
                };
                _context.WorkSchedules.Add(existing);
            }

            await _context.SaveChangesAsync();

            return new WorkScheduleResponse
            {
                Id = existing.Id,
                DayOfWeek = existing.DayOfWeek,
                StartTime = existing.StartTime,
                EndTime = existing.EndTime,
                IsRemoteWork = existing.IsRemoteWork
            };
        }

        public async Task<bool> DeletePerformerScheduleAsync(int userId, int businessId, int performerId, int scheduleId)
        {
            if (!await CheckBusinessOwnerAndPerformer(userId, businessId, performerId))
                return false;

            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(ws => ws.Id == scheduleId && ws.PerformerId == performerId);
            if (schedule == null) return false;

            _context.WorkSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<InvitationResponse> InvitePerformerByEmailAsync(int userId, int businessId, InvitePerformerRequest request)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.Id == businessId && b.OwnerId == userId);
            if (business == null) throw new Exception("Бизнес не найден или вы не владелец");

            var user = await _context.UserAccounts
                .FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) throw new Exception("Пользователь с такой почтой не найден");

            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (performer == null) throw new Exception("Пользователь не является мастером");

            bool alreadyIn = await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == businessId && bp.PerformerId == performer.Id && bp.IsActive);
            if (alreadyIn) throw new Exception("Мастер уже является сотрудником");

            string token = Guid.NewGuid().ToString("N");
            var invitation = new BusinessInvitation
            {
                BusinessId = businessId,
                Email = request.Email,
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddDays(7),
                IsUsed = false
            };
            _context.BusinessInvitations.Add(invitation);
            await _context.SaveChangesAsync();

            var chatMsg = new ChatMessage
            {
                OrderId = null,
                SenderId = userId,          // админ
                ReceiverId = user.Id,       // мастер
                Text = $"Приглашение в компанию **{business.Name}**.\nДля принятия перейдите по ссылке: /api/business/accept-invitation?token={token}",
                SentAt = DateTime.UtcNow,
                IsRead = false
            };
            _context.ChatMessages.Add(chatMsg);
            await _context.SaveChangesAsync();

            // Отправляем через SignalR мастеру
            await _hubContext.Clients.User(user.Id.ToString()).SendAsync("ReceiveMessage", new
            {
                id = chatMsg.Id,
                orderId = (int?)null,
                senderUserId = chatMsg.SenderId,
                text = chatMsg.Text,
                sentAt = chatMsg.SentAt
            });

            // Отправляем копию администратору для его истории
            await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveMessage", new
            {
                id = chatMsg.Id,
                orderId = (int?)null,
                senderUserId = chatMsg.SenderId,
                text = chatMsg.Text,
                sentAt = chatMsg.SentAt
            });

            return new InvitationResponse
            {
                InvitationLink = $"/api/business/accept-invitation?token={token}",
                Message = $"Приглашение для мастера {request.Email} отправлено."
            };
        }

        public async Task<bool> AcceptInvitationAsync(string token, int userId)
        {
            var invitation = await _context.BusinessInvitations
                .FirstOrDefaultAsync(i => i.Token == token && !i.IsUsed && i.ExpiryDate > DateTime.UtcNow);
            if (invitation == null) return false;

            // Находим текущего пользователя и проверяем, что его email совпадает
            var user = await _context.UserAccounts.FindAsync(userId);
            if (user == null || user.Email != invitation.Email)
                throw new UnauthorizedAccessException("Это приглашение не для вас");

            // Получаем исполнителя
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) throw new Exception("Вы не мастер");

            // Проверяем, не состоит ли уже
            bool alreadyIn = await _context.BusinessPerformers
                .AnyAsync(bp => bp.BusinessId == invitation.BusinessId && bp.PerformerId == performer.Id && bp.IsActive);
            if (alreadyIn) throw new Exception("Вы уже являетесь сотрудником этой компании");

            // Добавляем в бизнес
            _context.BusinessPerformers.Add(new BusinessPerformer
            {
                BusinessId = invitation.BusinessId,
                PerformerId = performer.Id,
                IsActive = true
            });

            // Помечаем приглашение использованным
            invitation.IsUsed = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<BusinessResponse?> GetBusinessByPerformerIdAsync(int performerId)
        {
            var business = await _context.BusinessPerformers
                .Where(bp => bp.PerformerId == performerId && bp.IsActive)
                .Select(bp => bp.Business)
                .FirstOrDefaultAsync();

            if (business == null) return null;

            return new BusinessResponse
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                Latitude = business.Latitude,
                Longitude = business.Longitude,
                AddressText = business.AddressText
            };
        }

        public async Task<BusinessResponse> UpdateBusinessAsync(int userId, UpdateBusinessRequest request)
        {
            var business = await _context.Businesses
                .FirstOrDefaultAsync(b => b.Id == request.Id && b.OwnerId == userId);
            if (business == null) throw new Exception("Бизнес не найден или вы не владелец");

            business.Name = request.Name;
            business.Description = request.Description;
            business.AddressText = request.AddressText;
            business.Latitude = request.Latitude;
            business.Longitude = request.Longitude;
            // Не трогаем OwnerId и CreatedAt

            await _context.SaveChangesAsync();

            return new BusinessResponse
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                Latitude = business.Latitude,
                Longitude = business.Longitude,
                AddressText = business.AddressText
            };
        }

        public async Task<List<BusinessResponse>> GetAllPublicAsync()
        {
            return await _context.Businesses
                .Select(b => new BusinessResponse
                {
                    Id = b.Id,
                    Name = b.Name,
                    Description = b.Description,
                    Latitude = b.Latitude,
                    Longitude = b.Longitude,
                    AddressText = b.AddressText
                })
                .ToListAsync();
        }

        public async Task<BusinessResponse?> GetByIdAsync(int businessId)
        {
            var business = await _context.Businesses.FindAsync(businessId);
            if (business == null) return null;
            return new BusinessResponse
            {
                Id = business.Id,
                Name = business.Name,
                Description = business.Description,
                Latitude = business.Latitude,
                Longitude = business.Longitude,
                AddressText = business.AddressText
            };
        }
    }
}