using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IReviewService
    {
        Task<bool> CreateReviewAsync(ReviewRequest request, int userId);
        Task<List<ReviewResponse>> GetReviewsByPerformerIdAsync(int performerId);
        Task<PerformerRatingResponse> GetPerformerRatingAsync(int performerId);
        Task<bool> DeleteReviewAsync(int reviewId, int currentUserId);
        Task<List<ReviewResponse>> GetReviewsByUserIdAsync(int userId);
        Task<List<ReviewResponse>> GetReceivedReviewsByCurrentPerformerAsync(int userId);
        Task<ReviewResponse> AddReplyToReviewAsync(ReplyToReviewRequest request, int userId);
        Task<ReviewResponse> UpdateReviewAsync(UpdateReviewRequest request, int userId);

        Task<PagedResult<ReviewResponse>> GetFilteredReviewsAsync(ReviewFilterRequest filter, int userId);
        Task<List<ReviewResponse>> GetReviewsByServiceIdAsync(int serviceId);



    }
}
