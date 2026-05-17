public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
    Task SendVerificationCodeAsync(string to, string code);
}