using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IKart.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser<Guid>> _userManager;
    private readonly SignInManager<IdentityUser<Guid>> _signInManager;

    public AuthController(UserManager<IdentityUser<Guid>> userManager, SignInManager<IdentityUser<Guid>> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing is not null) return Conflict("Duplicate email.");

        var user = new IdentityUser<Guid> { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        return Ok(new { userId = user.Id, verifyToken = token });
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(EmailVerifyRequest request)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null) return NotFound();
        var result = await _userManager.ConfirmEmailAsync(user, request.Token);
        return result.Succeeded ? Ok() : BadRequest("Expired/invalid verification token.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _signInManager.PasswordSignInAsync(request.Email, request.Password, true, true);
        if (result.IsLockedOut) return StatusCode(423, "Account locked after failed attempts.");
        if (!result.Succeeded) return Unauthorized("Invalid credentials.");
        return Ok(new { Message = "Logged in." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return Ok();
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return Ok(new { token });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null) return NotFound();
        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        return result.Succeeded ? Ok() : BadRequest(result.Errors);
    }
}

public sealed record RegisterRequest(string Email, string Password);
public sealed record EmailVerifyRequest(Guid UserId, string Token);
public sealed record LoginRequest(string Email, string Password);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(Guid UserId, string Token, string NewPassword);
