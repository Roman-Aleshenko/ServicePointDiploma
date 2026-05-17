using ServicePoint.DTOs;

namespace ServicePoint.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileResponse?> GetProfileAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, UpdateProfileRequest request);
        Task<bool> UpdatePasswordAsync(int userId, UpdatePasswordRequest request);
        Task<bool> BecomePerformerAsync(int userId, BecomePerformerRequest request);
        Task<bool> ChangeWorkModeAsync(int userId, ChangeWorkModeRequest request);
        Task<bool> UpdateBusinessAddressAsync(int userId, UpdateBusinessAddressRequest request);
        Task<PublicPerformerProfileResponse?> GetPublicPerformerProfileAsync(int performerId);

    }
}