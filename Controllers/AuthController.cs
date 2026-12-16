using app_bank.Controllers.Services;
using app_bank.Models;
using app_bank.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace app_bank.Controllers;

public class AuthController : Controller
{
    private readonly IHashService _hashService;
    private readonly DbBankContext _context;

    public AuthController(DbBankContext context)
    {
        _hashService = new BCryptService();
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Transactions");
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDTO model)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Document == model.Username || u.Email == model.Username);

        if (existingUser == null)
        {
            ModelState.AddModelError("", "Invalid Credentials");
            return View(model);
        }

        if(!_hashService.HashMatch(model.Password, existingUser.PasswordHash))
        {
            ModelState.AddModelError("", "Invalid Credentials");
            return View(model);
        }

        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),
                new Claim(ClaimTypes.Name, existingUser.Name),
                new Claim("Document", existingUser.Document),
                new Claim("Email", existingUser.Email)
            };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Transactions");
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDTO model)
    {
        if (!ModelState.IsValid) return View(model);

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Document == model.Document || u.Email == model.Email);

        if (existingUser != null)
        {
            ModelState.AddModelError("", "Existing User");
            return View(model);
        }

        if(model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords Must Be Equal");
            return View(model);
        }

        var NewUser = new User
        {
            Name = model.Name,
            Document = model.Document,
            Email = model.Email,
            PasswordHash = _hashService.HashString(model.Password),
            TransactionPinHash = _hashService.HashString(model.TransactionPin),
            IsActive = true,
            CreatedAt = DateTime.UtcNow

        };

        _context.Users.Add(NewUser);

        var NewAccount = new Account
        {
            UserNavigation = NewUser,
            Balance = 0
        };

        _context.Accounts.Add(NewAccount);
        await _context.SaveChangesAsync();

        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, NewUser.Id.ToString()),
                new Claim(ClaimTypes.Name, NewUser.Name),
                new Claim("Document", NewUser.Document),
                new Claim("Email", NewUser.Email)
            };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Transactions");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}
