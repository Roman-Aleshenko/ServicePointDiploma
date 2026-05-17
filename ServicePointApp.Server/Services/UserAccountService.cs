using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using ServicePoint.Data.Entities;
using ServicePoint.DTOs;
using System.Security.Cryptography;

public class UserAccountService : IUserAccountService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly PasswordHasher _passwordHasher;
    private readonly TokenProvider _tokenProvider;
    private readonly IEmailService _emailService;

    public UserAccountService(
        ApplicationDbContext dbContext,
        PasswordHasher passwordHasher,
        TokenProvider tokenProvider,
        IEmailService emailService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
        _emailService = emailService;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)                                                // Регистрация
    {
        if (await _dbContext.UserAccounts.AnyAsync(u => u.Email == request.Email))
            return (false, "Email уже зарегистрирован");

        var verificationCode = new Random()
        .Next(100000, 999999)
        .ToString();

        var hashedPassword = _passwordHasher.Hash(request.Password);
        var user = new UserAccount { Email = request.Email, PasswordHash = hashedPassword, IsVerified = false };

        await _dbContext.UserAccounts.AddAsync(user);
        await _dbContext.SaveChangesAsync();

        _dbContext.VerificationCodes.Add(new VerificationCode
        {
            UserId = user.Id,
            Code = verificationCode,
            Type = VerificationCodeType.EmailVerification,
            ExpiryDate = DateTime.UtcNow.AddMinutes(5),
            CreatedAt = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync();

        await _emailService.SendVerificationCodeAsync(user.Email, verificationCode);

        return (true, "Код верификации отправлен");
    }

    public async Task<(bool Success, string Message, LoginResponse Data)> LoginAsync(LoginRequest request)                                  // Авторизация
    {
        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return (false, "Неверные учетные данные", null);

        var accessToken = _tokenProvider.CreateToken(user);
        var refreshToken = _tokenProvider.CreateRefreshToken();

        var activeRefreshTokens = await _dbContext.RefreshTokens.Where(u => u.UserId == user.Id && !u.IsUsed).ToListAsync();

        foreach (var token in activeRefreshTokens)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
        }
        
        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            IsUsed = false,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
        });
        
            
        await _dbContext.SaveChangesAsync();

        return (true, "Успешно", new LoginResponse { AccessToken = accessToken, RefreshToken = refreshToken });
    }

    public async Task<(bool Success, string Message)> LogoutAsync(string refreshtoken)                                                          // Выход
    {
        var token = await _dbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshtoken);

        if (token == null)
        {
            return (false, "Токен не найден");
        }

        if (token.IsUsed)
        {
            return (false, "Сессия уже завершена");
        }

        token.IsUsed = true;
        token.UsedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return (true, "Выход выполнен успешно");
    }

    public async Task<(bool Success, string Message, LoginResponse ? Data)> VerifyEmailAsync(VerifyEmailRequest request)                                          //Верификация почты
    {
        var user = await _dbContext.UserAccounts
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user == null)
            return (false, "Пользователь не найден", null);

        var verificationCode = await _dbContext.VerificationCodes.Where(u => u.UserId == user.Id && u.Type == VerificationCodeType.EmailVerification && !u.IsUsed).OrderByDescending(u => u.CreatedAt).FirstOrDefaultAsync(); 

        if (verificationCode == null)
        {
            return (false, "Код подтверждения не найден", null);
        }

        if (verificationCode.Code != request.Code)
        {
            return (false, "Неверный код", null);
        }

        if (verificationCode.ExpiryDate <= DateTime.UtcNow)
        {
            return (false, "Код недействителен", null);
        }

        user.IsVerified = true;

        verificationCode.IsUsed = true;
        verificationCode.UsedAt = DateTime.UtcNow;

        var accessToken = _tokenProvider.CreateToken(user);
        var refreshToken = _tokenProvider.CreateRefreshToken();

        var activeRefreshTokens = await _dbContext.RefreshTokens.Where(u => u.UserId == user.Id && !u.IsUsed).ToListAsync();

        foreach (var token in activeRefreshTokens)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
        }

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            IsUsed = false,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
        });


        await _dbContext.SaveChangesAsync();

        return (true, "Email подтверждён!", new LoginResponse { AccessToken = accessToken, RefreshToken = refreshToken });
    }

    public async Task<(bool Success, string Message)> ResendVerificationCodeAsync(string email)
    {
        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
            return (false, "Пользователь не найден");

        // Деактивируем все предыдущие неиспользованные коды
        var oldCodes = await _dbContext.VerificationCodes
            .Where(c => c.UserId == user.Id && c.Type == VerificationCodeType.EmailVerification && !c.IsUsed)
            .ToListAsync();
        foreach (var code in oldCodes)
        {
            code.IsUsed = true;
            code.UsedAt = DateTime.UtcNow;
        }

        var verificationCode = new Random().Next(100000, 999999).ToString();
        _dbContext.VerificationCodes.Add(new VerificationCode
        {
            UserId = user.Id,
            Code = verificationCode,
            Type = VerificationCodeType.EmailVerification,
            ExpiryDate = DateTime.UtcNow.AddMinutes(5),
            CreatedAt = DateTime.UtcNow
        });

        await _dbContext.SaveChangesAsync();

        await _emailService.SendVerificationCodeAsync(user.Email, verificationCode);

        return (true, "Новый код отправлен");
    }

    public async Task<(bool Success, string Message, LoginResponse Data)> RefreshTokenAsync(string refreshToken)                            //Обновление долгих токенов
    {
        var token = await _dbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (token == null )
        {
            return (false, "Недействительный refresh token", null);
        }
            
        if (token.ExpiryDate < DateTime.Now)
        {
            return (false, "Refresh Token истёк", null);
        }

        if (token.IsUsed)
        {
            return (false, "Токен был использован ранее", null);
        }

        var user = await _dbContext.UserAccounts.FindAsync(token.UserId);
        if (user == null)
        {
            return (false, "Пользователь не найден", null);
        }

        token.IsUsed = true;
        token.UsedAt = DateTime.UtcNow;

        var activeRefreshTokens = await _dbContext.RefreshTokens.Where(u => u.UserId == user.Id && !u.IsUsed).ToListAsync();

        foreach (var token_ in activeRefreshTokens)
        {
            token_.IsUsed = true;
            token_.UsedAt = DateTime.UtcNow;
        }

        var newAccessToken = _tokenProvider.CreateToken(user);
        var newRefreshToken = _tokenProvider.CreateRefreshToken();

        _dbContext.RefreshTokens.Add(new RefreshToken 
        { 
            Token = newRefreshToken, 
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,    
            IsUsed = false,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
        });

        await _dbContext.SaveChangesAsync();

        return (true, "Токен обновлен", new LoginResponse { AccessToken = newAccessToken, RefreshToken = newRefreshToken });
    }

    public async Task<(bool Success, string Message)> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            return (true, "Код отправлен, если аккаунт существует ");
        }

        var oldCodes = await _dbContext.VerificationCodes.Where(u => u.UserId == user.Id && u.Type == VerificationCodeType.PasswordReset && !u.IsUsed).ToListAsync();

        foreach (var oldCode in oldCodes)
        {
            {
                oldCode.IsUsed = true;
                oldCode.UsedAt = DateTime.UtcNow;
            }
        }

        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

        _dbContext.VerificationCodes.Add(new VerificationCode
        {
            UserId = user.Id,
            Code = code,
            Type = VerificationCodeType.PasswordReset,
            ExpiryDate = DateTime.UtcNow.AddMinutes(5),
            CreatedAt = DateTime.UtcNow
        });
        
        await _dbContext.SaveChangesAsync();

        await _emailService.SendVerificationCodeAsync(user.Email, code);

        return (true, "Код отправлен, если аккаунт существует");

    }

    public async Task<(bool Success, string Message)> VerifyResetCodeAsync(VerifyResetCodeRequest request)
    {
        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            return (false, "Пользователь не найден!");
        }

        var code = await _dbContext.VerificationCodes.Where(u => u.UserId == user.Id && u.Type == VerificationCodeType.PasswordReset && !u.IsUsed).OrderByDescending(u => u.CreatedAt).FirstOrDefaultAsync();

        if (code == null)
        {
            return (false, "Код не найден!");
        }

        if (code.Code != request.Code)
        {
            return (false, "Неверный код!");
        }

        if (code.ExpiryDate <= DateTime.UtcNow)
        {
            return (false, "Срок действия кода истёк!");
        }

        return (true, "Код подтверждён!");
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordRequest request)
    {
        if (request.NewPassword != request.ConfirmPassword)
        {
            return (false, "пароли не совпадают!");
        }

        var user = await _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            return (false, "Пользователь не найден!");
        }

        var code = await _dbContext.VerificationCodes.Where(u => u.UserId == user.Id && u.Type == VerificationCodeType.PasswordReset && !u.IsUsed).OrderByDescending(u => u.CreatedAt).FirstOrDefaultAsync();

        if (code == null)
        {
            return (false, "Код не найден!");
        }

        if (code.Code != request.Code)
        {
            return (false, "Неверный код!");
        }

        if (code.ExpiryDate <= DateTime.UtcNow)
        {
            return (false, "Срок действия кода истёк!");
        }
        

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);

        code.IsUsed = true;
        code.UsedAt = DateTime.UtcNow;

        var activeTokens = await _dbContext.RefreshTokens.Where(u => u.UserId == user.Id && !u.IsUsed).ToListAsync();

        foreach (var token in activeTokens)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync();

        return (true, "Пароль успешно изменён!");
    }


    /*public Task RegisterAsync(Microsoft.AspNetCore.Identity.Data.RegisterRequest request)
    {
        throw new NotImplementedException();
    }*/
}