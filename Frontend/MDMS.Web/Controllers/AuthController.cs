using Microsoft.AspNetCore.Mvc;

namespace Mdms.Web.Controllers;

public sealed class AuthController : Controller
{
    [HttpGet("/")]
    [HttpGet("/login")]
    public IActionResult Login() => View();

    [HttpGet("/forgot-password")]
    public IActionResult ForgotPassword() => View();

    [HttpGet("/check-email")]
    public IActionResult CheckEmail() => View();

    [HttpGet("/reset-password/{token}")]
    public IActionResult ResetPassword(string token) => View();

    [HttpGet("/password-updated")]
    public IActionResult PasswordUpdated() => View();
}
