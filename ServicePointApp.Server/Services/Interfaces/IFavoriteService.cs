using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<bool> AddToFavoritesAsync(int userId, int serviceId);
        Task<bool> RemoveFromFavoritesAsync(int userId, int serviceId);
        Task<List<FavoriteResponse>> GetFavoritesAsync(int userId);
    }
}