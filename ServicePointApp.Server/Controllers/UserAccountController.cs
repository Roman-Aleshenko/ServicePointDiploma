// Controllers/UserController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicePoint.DTOs;

[ApiController]
[Route("api/UserAccount")]
public class UserController : ControllerBase
{
    private readonly IUserAccountService _userService;

    public UserController(IUserAccountService userService)
    {
        _userService = userService;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _userService.RegisterAsync(request);
        return result.Success ? Ok(result.Message) : BadRequest(result.Message);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _userService.LoginAsync(request);
        return result.Success ? Ok(result.Data) : Unauthorized(result.Message);
    }

    [HttpPost("LogOut")]
    public async Task<IActionResult> LogOut([FromBody] string refreshToken)
    {
        var result = await _userService.LogoutAsync(refreshToken);

        if (!result.Success)
            return BadRequest(result.Message);

        return Ok(result.Message);
    }

    [HttpPost("VerifyEmail")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var result = await _userService.VerifyEmailAsync(request);
        
        if (!result.Success)
            return BadRequest(result.Message);

        return Ok(result.Data);
    }

    [HttpPost("RefreshToken")]
    public async Task<IActionResult> Refresh([FromBody] string refreshToken)
    {
        var result = await _userService.RefreshTokenAsync(refreshToken);
        return result.Success ? Ok(result.Data) : Unauthorized(result.Message);
    }


    [HttpPost("ForgotPassword")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await _userService.ForgotPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result.Message);
        }

        return Ok(result.Message);
    }

    [HttpPost("VerifyResetCode")]
    public async Task<IActionResult> VerifyResetCode([FromBody] VerifyResetCodeRequest request)
    {
        var result = await _userService.VerifyResetCodeAsync(request);

        if (!result.Success)
        {
            return BadRequest(result.Message);
        }

        return Ok(result.Message);
    }

    [HttpPost("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _userService.ResetPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result.Message);
        }

        return Ok(result.Message);
    }


    [HttpPost("ResendVerificationCode")]
    public async Task<IActionResult> ResendVerificationCode([FromBody] ForgotPasswordRequest request) // используем тот же DTO с Email
    {
        var result = await _userService.ResendVerificationCodeAsync(request.Email);
        return result.Success ? Ok(result.Message) : BadRequest(result.Message);
    }
}