using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class ServiceService : IServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Shared EF-translatable projection
        private static readonly Expression<Func<Service, ServiceResponse>> ServiceProjection =
            s => new ServiceResponse
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price,
                Currency = s.Currency,
                IsRemote = s.IsRemote,
                IsActive = s.IsActive,
                PerformerId = s.PerformerId,
                PerformerName = s.Performer.User.Name ?? "Мастер",
                PerformerRating = s.Performer.Rating,
                PerformerRatingCount = s.Performer.RatingCount,
                PerformerCompletedOrders = s.Performer.CompletedOrdersCount,
                PerformerCity = s.Performer.User.City,
                CategoryId = s.CategoryId,
                CategoryName = s.Category != null ? s.Category.Name : null,
                BusinessId = s.BusinessId,
                BusinessAddressText = s.BusinessId != null ? s.Business!.AddressText : s.Performer.BusinessAddressText
            };

        public async Task<ServiceResponse> CreateServiceAsync(int userId, CreateServiceRequest request)
        {
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null)
                throw new Exception("Пользователь не является мастером!");

            var service = new Service
            {
                Title = request.Title,
                Description = request.Description,
                DurationMinutes = request.DurationMinutes,
                Price = request.Price,
                Currency = request.Currency,
                IsRemote = performer.IsRemoteWorker,
                CategoryId = request.CategoryId,
                PerformerId = performer.Id,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return await _context.Services
                .Where(s => s.Id == service.Id)
                .Select(ServiceProjection)
                .FirstAsync();
        }

        public async Task<List<ServiceResponse>> GetAllAsync()
        {
            return await _context.Services
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.Performer.Rating)
                .ThenByDescending(s => s.Id)
                .Select(ServiceProjection)
                .ToListAsync();
        }

        public async Task<List<ServiceResponse>> GetServicesByPerformerAsync(int performerId)
        {
            return await _context.Services
                .Where(s => s.PerformerId == performerId && s.IsActive)
                .OrderByDescending(s => s.Id)
                .Select(ServiceProjection)
                .ToListAsync();
        }

        public async Task<List<ServiceResponse>> GetMyServicesAsync(int userId)
        {
            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null) return new List<ServiceResponse>();

            return await _context.Services
                .Where(s => s.PerformerId == performer.Id && s.IsActive)
                .OrderByDescending(s => s.Id)
                .Select(ServiceProjection)
                .ToListAsync();
        }

        public async Task<List<ServiceResponse>> GetServicesByCategoryIdAsync(int categoryId)
        {
            return await _context.Services
                .Where(s => s.CategoryId == categoryId && s.IsActive)
                .OrderByDescending(s => s.Performer.Rating)
                .ThenByDescending(s => s.Id)
                .Select(ServiceProjection)
                .ToListAsync();
        }

        public async Task<List<ServiceResponse>> SearchAsync(ServiceSearchRequest request)
        {
            var q = _context.Services.Where(s => s.IsActive).AsQueryable();

            var text = request.Query?.Trim();

            if (!string.IsNullOrWhiteSpace(text))
                q = q.Where(s =>
                    EF.Functions.ILike(s.Title, $"%{text}%") ||
                    EF.Functions.ILike(s.Description ?? "", $"%{text}%"));

            if (request.CategoryId.HasValue)
                q = q.Where(s => s.CategoryId == request.CategoryId);
            if (request.MinPrice.HasValue)
                q = q.Where(s => s.Price >= request.MinPrice);
            if (request.MaxPrice.HasValue)
                q = q.Where(s => s.Price <= request.MaxPrice);
            if (request.IsRemote.HasValue)
                q = q.Where(s => s.IsRemote == request.IsRemote);

            var city = request.City?.Trim();
            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(s => EF.Functions.ILike(s.Performer.User.City ?? "", $"%{city}%"));

            if (!string.IsNullOrWhiteSpace(text))
            {
                return await q
                    .OrderByDescending(s => EF.Functions.ILike(s.Title, $"%{text}%"))
                    .ThenByDescending(s => s.Performer.Rating)
                    .ThenByDescending(s => s.Id)
                    .Select(ServiceProjection)
                    .ToListAsync();
            }

            return await q
                .OrderByDescending(s => s.Performer.Rating)
                .ThenByDescending(s => s.Id)
                .Select(ServiceProjection)
                .ToListAsync();
        }

        public async Task<List<string>> GetCitiesAsync()
        {
            return await _context.Services
                .Where(s => s.IsActive && s.Performer.User.City != null && s.Performer.User.City != "")
                .Select(s => s.Performer.User.City!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<List<ServiceSuggestionResponse>> GetSuggestionsAsync(string query, string? city)
        {
            var text = query.Trim();
            if (string.IsNullOrWhiteSpace(text)) return new List<ServiceSuggestionResponse>();

            var q = _context.Services
                .Where(s => s.IsActive &&
                    (EF.Functions.ILike(s.Title, $"%{text}%") ||
                     EF.Functions.ILike(s.Description ?? "", $"%{text}%")));

            var ordered = string.IsNullOrWhiteSpace(city)
                ? q.OrderByDescending(s => s.Performer.Rating)
                : q.OrderByDescending(s => s.Performer.User.City == city)
                   .ThenByDescending(s => s.Performer.Rating);

            return await ordered
                .Take(8)
                .Select(s => new ServiceSuggestionResponse
                {
                    Id = s.Id,
                    Title = s.Title,
                    PerformerName = s.Performer.User.Name ?? "Мастер",
                    PerformerCity = s.Performer.User.City,
                    CategoryName = s.Category != null ? s.Category.Name : null,
                    IsRemote = s.IsRemote
                })
                .ToListAsync();
        }

        public async Task<ServiceResponse?> GetByIdAsync(int id)
        {
            return await _context.Services
                .Where(s => s.Id == id && s.IsActive)
                .Select(ServiceProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<ServiceResponse?> UpdateServiceAsync(int id, int userId, CreateServiceRequest request)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return null;

            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null || service.PerformerId != performer.Id) return null;

            service.Title = request.Title;
            service.Description = request.Description;
            service.DurationMinutes = request.DurationMinutes;
            service.Price = request.Price;
            service.Currency = request.Currency;
            service.CategoryId = request.CategoryId;
            service.IsRemote = performer.IsRemoteWorker;
            service.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await _context.Services
                .Where(s => s.Id == id)
                .Select(ServiceProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DeleteServiceAsync(int id, int userId)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return false;

            var performer = await _context.Performers.FirstOrDefaultAsync(p => p.UserId == userId);
            if (performer == null || service.PerformerId != performer.Id) return false;

            service.IsActive = false;
            service.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
