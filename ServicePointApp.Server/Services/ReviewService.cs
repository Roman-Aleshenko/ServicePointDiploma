using Microsoft.EntityFrameworkCore;
using ServicePoint.DTOs;
using ServicePoint.Data.Entities;
using ServicePoint.Services.Interfaces;
using System.Threading.Tasks;

namespace ServicePoint.Services
{
    public class ReviewService: IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateReviewAsync(ReviewRequest request, int userId)
        {
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.Id == request.ToPerformerId);
            if (performer == null)
                throw new ArgumentException("Мастер не найден");

            if (performer.UserId == userId)
                throw new ArgumentException("Нельзя оставить отзыв самому себе");

            // Uniqueness: one review per user per service (or per performer if no service)
            if (request.ServiceId.HasValue)
            {
                var existingServiceReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.FromUserId == userId && r.ServiceId == request.ServiceId);
                if (existingServiceReview != null)
                    throw new ArgumentException("Вы уже оставили отзыв на эту услугу");
            }
            else
            {
                var existingReview = await _context.Reviews
                    .FirstOrDefaultAsync(r => r.FromUserId == userId && r.ToPerformerId == request.ToPerformerId && r.ServiceId == null);
                if (existingReview != null)
                    throw new ArgumentException("Вы уже оставили отзыв этому мастеру");
            }

            var review = new Review
            {
                FromUserId = userId,
                ToPerformerId = request.ToPerformerId,
                Rating = request.Rating,
                Comment = request.Comment,
                ServiceId = request.ServiceId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await UpdatePerformerRatingAsync(request.ToPerformerId);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ReviewResponse>> GetReviewsByServiceIdAsync(int serviceId)
        {
            return await _context.Reviews
                .Where(r => r.ServiceId == serviceId)
                .Include(r => r.FromUser)
                .Include(r => r.Service)
                .Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    FromUserId = r.FromUserId,
                    FromUserName = r.FromUser!.Name ?? "Аноним",
                    FromUserAvatarUrl = r.FromUser.AvatarUrl,
                    ToPerformerId = r.ToPerformerId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    ReplyText = r.ReplyText,
                    ReplyDate = r.ReplyDate,
                    ServiceId = r.ServiceId,
                    ServiceTitle = r.Service != null ? r.Service.Title : null,
                    IsEditable = DateTime.UtcNow - r.CreatedAt < TimeSpan.FromDays(7)
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> DeleteReviewAsync(int reviewId, int currentUserId)
        {
            // Находим отзыв по ID и проверяем, что он принадлежит текущему пользователю
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.FromUserId == currentUserId);

            if (review == null)
                return false;

            // Удаляем отзыв
            _context.Reviews.Remove(review);

            // Обновляем рейтинг мастера после удаления
            await UpdatePerformerRatingAsync(review.ToPerformerId);

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<ReviewResponse>> GetReviewsByPerformerIdAsync(int performerId)
        {
            return await _context.Reviews
                .Where(r => r.ToPerformerId == performerId)
                .Include(r => r.FromUser)
                .Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    FromUserId = r.FromUserId,
                    FromUserName = r.FromUser!.Name ?? "Аноним",
                    FromUserAvatarUrl = r.FromUser.AvatarUrl,
                    ToPerformerId = r.ToPerformerId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<PerformerRatingResponse> GetPerformerRatingAsync(int performerId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ToPerformerId == performerId)
                .Select(r => r.Rating)
                .ToListAsync();

            if (!reviews.Any())
                return new PerformerRatingResponse
                {
                    AverageRating = 0,
                    TotalReviews = 0
                };

            var average = reviews.Average();
            var distribution = reviews
                .GroupBy(r => r)
                .ToDictionary(g => g.Key, g => g.Count());

            return new PerformerRatingResponse
            {
                AverageRating = Math.Round(average, 2),
                TotalReviews = reviews.Count,
                RatingDistribution = distribution
            };
        }

        public async Task<List<ReviewResponse>> GetReviewsByUserIdAsync(int userId)
        {
            return await _context.Reviews
                .Where(r => r.FromUserId == userId)
                .Include(r => r.ToPerformer).ThenInclude(p => p.User)
                .Include(r => r.Service)
                .Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    FromUserId = r.FromUserId,
                    FromUserName = r.FromUser!.Name ?? "Аноним",
                    FromUserAvatarUrl = r.FromUser.AvatarUrl,
                    ToPerformerId = r.ToPerformerId,
                    ToPerformerName = r.ToPerformer.User != null ? r.ToPerformer.User.Name : null,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    ReplyText = r.ReplyText,
                    ReplyDate = r.ReplyDate,
                    ServiceId = r.ServiceId,
                    ServiceTitle = r.Service != null ? r.Service.Title : null,
                    IsEditable = DateTime.UtcNow - r.CreatedAt < TimeSpan.FromDays(7)
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ReviewResponse>> GetReceivedReviewsByCurrentPerformerAsync(int userId)
        {
            // Проверка: является ли пользователь мастером
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);


            if (performer == null)
                throw new UnauthorizedAccessException("Только мастера могут просматривать отзывы");

            // Получение отзывов для мастера
            return await _context.Reviews
                .Where(r => r.ToPerformerId == performer.Id)
                .Include(r => r.FromUser)
                .Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    FromUserId = r.FromUserId,
                    FromUserName = r.FromUser!.Name ?? "Аноним",
                    FromUserAvatarUrl = r.FromUser.AvatarUrl,
                    ToPerformerId = r.ToPerformerId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<ReviewResponse> AddReplyToReviewAsync(ReplyToReviewRequest request, int userId)
        {
            // Проверка: является ли пользователь мастером (через UserId)
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (performer == null)
                throw new UnauthorizedAccessException("Только мастера могут оставлять ответы на отзывы");

            // Поиск отзыва, который принадлежит этому мастеру
            var review = await _context.Reviews
                .Include(r => r.FromUser)
                .FirstOrDefaultAsync(r => r.Id == request.ReviewId && r.ToPerformerId == performer.Id);

            if (review == null)
                throw new KeyNotFoundException("Отзыв не найден или не принадлежит мастеру");

            // Обновление отзыва
            review.ReplyText = request.ReplyText;
            review.ReplyDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ReviewResponse
            {
                Id = review.Id,
                FromUserId = review.FromUserId,
                FromUserName = review.FromUser!.Name ?? "Аноним",
                FromUserAvatarUrl = review.FromUser.AvatarUrl,
                ToPerformerId = review.ToPerformerId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                ReplyText = review.ReplyText,
                ReplyDate = review.ReplyDate,
                IsEditable = false // Мастер не редактирует отзыв клиента
            };
        }


        public async Task<ReviewResponse> UpdateReviewAsync(UpdateReviewRequest request, int userId)
        {
            // Поиск отзыва клиента
            var review = await _context.Reviews
                .Include(r => r.FromUser)
                .FirstOrDefaultAsync(r => r.Id == request.ReviewId && r.FromUserId == userId);

            if (review == null)
                throw new KeyNotFoundException("Отзыв не найден или не принадлежит пользователю");

            // Проверка: прошло ли 7 дней с момента создания
            if (review.CreatedAt < DateTime.UtcNow.AddDays(-7))
                throw new InvalidOperationException("Нельзя редактировать отзыв старше 7 дней");

            // Обновление полей
            if (request.Rating.HasValue) review.Rating = request.Rating.Value;
            if (!string.IsNullOrEmpty(request.Comment)) review.Comment = request.Comment;

            await _context.SaveChangesAsync();

            return new ReviewResponse
            {
                Id = review.Id,
                FromUserId = review.FromUserId,
                FromUserName = review.FromUser!.Name ?? "Аноним",
                FromUserAvatarUrl = review.FromUser.AvatarUrl,
                ToPerformerId = review.ToPerformerId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                ReplyText = review.ReplyText,
                ReplyDate = review.ReplyDate,
                IsEditable = DateTime.UtcNow - review.CreatedAt < TimeSpan.FromDays(7)
            };
        }

        public async Task<PagedResult<ReviewResponse>> GetFilteredReviewsAsync(ReviewFilterRequest filter, int userId)
        {
            // Определяем, является ли пользователь мастером
            var performer = await _context.Performers
                .FirstOrDefaultAsync(p => p.UserId == userId);

            var isPerformer = performer != null;

            // Строим базовый запрос
            var query = _context.Reviews
                .Include(r => r.FromUser)
                .AsQueryable();

            // Применяем фильтрацию
            if (isPerformer)
            {
                // Мастер видит отзывы, оставленные ему
                query = query.Where(r => r.ToPerformerId == performer.Id);
            }
            else
            {
                // Клиент видит отзывы, которые он оставил
                query = query.Where(r => r.FromUserId == userId);
            }

            if (filter.MinRating.HasValue)
                query = query.Where(r => r.Rating >= filter.MinRating.Value);
            if (filter.MaxRating.HasValue)
                query = query.Where(r => r.Rating <= filter.MaxRating.Value);
            if (filter.StartDate.HasValue)
                query = query.Where(r => r.CreatedAt >= filter.StartDate.Value);
            if (filter.EndDate.HasValue)
                query = query.Where(r => r.CreatedAt <= filter.EndDate.Value);
            if (!string.IsNullOrEmpty(filter.SearchText))
                query = query.Where(r => r.Comment.Contains(filter.SearchText));

            // Применяем сортировку
            query = filter.SortBy.ToLower() switch
            {
                "rating" => filter.SortOrder.ToLower() == "asc"
                    ? query.OrderBy(r => r.Rating)
                    : query.OrderByDescending(r => r.Rating),
                "createdAt" or _ => filter.SortOrder.ToLower() == "asc"
                    ? query.OrderBy(r => r.CreatedAt)
                    : query.OrderByDescending(r => r.CreatedAt)
            };

            // Подсчёт общего количества
            var totalCount = await query.CountAsync();

            // Пагинация
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => new ReviewResponse
                {
                    Id = r.Id,
                    FromUserId = r.FromUserId,
                    FromUserName = r.FromUser!.Name ?? "Аноним",
                    FromUserAvatarUrl = r.FromUser.AvatarUrl,
                    ToPerformerId = r.ToPerformerId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    ReplyText = r.ReplyText,
                    ReplyDate = r.ReplyDate,
                    IsEditable = DateTime.UtcNow - r.CreatedAt < TimeSpan.FromDays(7)
                })
                .ToListAsync();

            return new PagedResult<ReviewResponse>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }




        private async Task UpdatePerformerRatingAsync(int performerId)
        {
            var performer = await _context.Performers
                .Include(p => p.ReviewsReceived)
                .FirstOrDefaultAsync(p => p.Id == performerId);

            if (performer == null) return;

            var ratings = performer.ReviewsReceived.Select(r => r.Rating);
            performer.Rating = ratings.Any() ? Math.Round(ratings.Average(), 2) : 0;
            performer.RatingCount = ratings.Count();
        }


    }
}

