using Microsoft.EntityFrameworkCore;

namespace ServicePoint.BackgroundService
{
    public class RemoverOldTokens
    {
        /*
               var oldTokens = await _dbContext.RefreshTokens
           .Where(t => t.IsUsed || t.ExpiryDate<DateTime.UtcNow)
           .ToListAsync();

               _dbContext.RefreshTokens.RemoveRange(oldTokens);
           await _dbContext.SaveChangesAsync();

        */
    }
}
