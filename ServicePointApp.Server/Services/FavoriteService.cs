using Microsoft.EntityFrameworkCore;
using ServicePoint.Data;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using ServicePoint.Services.Interfaces;

namespace ServicePoint.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToFavoritesAsync(int userId, int serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || !service.IsActive) return false;

            bool exists = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.ServiceId == serviceId);
            if (exists) return false;

            _context.Favorites.Add(new Favorite { UserId = userId, ServiceId = serviceId });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromFavoritesAsync(int userId, int serviceId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ServiceId == serviceId);
            if (favorite == null) return false;

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<FavoriteResponse>> GetFavoritesAsync(int userId)
        {
            return await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => new FavoriteResponse
                {
                    ServiceId = f.ServiceId,
                    Title = f.Service.Title,
                    Description = f.Service.Description,
                    Price = f.Service.Price,
                    Currency = f.Service.Currency,
                    DurationMinutes = f.Service.DurationMinutes,
                    PerformerId = f.Service.PerformerId,
                    PerformerName = f.Service.Performer.User.Name,
                    PerformerRating = f.Service.Performer.Rating,
                    PerformerRatingCount = f.Service.Performer.RatingCount,
                    IsRemote = f.Service.IsRemote
                })
                .ToListAsync();
        }
    }
}