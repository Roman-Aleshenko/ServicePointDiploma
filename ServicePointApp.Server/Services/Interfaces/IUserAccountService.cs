using ServicePoint.DTOs;

public interface IUserAccountService
{
    Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request);
    Task<(bool Success, string Message, LoginResponse Data)> LoginAsync(LoginRequest request);
    Task<(bool Success, string Message)> LogoutAsync(string refreshToken);
    Task<(bool Success, string Message, LoginResponse? Data)> VerifyEmailAsync(VerifyEmailRequest request);
    Task<(bool Success, string Message, LoginResponse Data)> RefreshTokenAsync(string refreshToken);


    Task<(bool Success, string Message)> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<(bool Success, string Message)> VerifyResetCodeAsync(VerifyResetCodeRequest request);
    Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request);
    // Services/Interfaces/IUserAccountService.cs
    Task<(bool Success, string Message)> ResendVerificationCodeAsync(string email);
}