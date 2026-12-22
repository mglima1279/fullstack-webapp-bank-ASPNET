using app_bank.Models;
using app_bank.Models.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace app_bank.Controllers.Services;

public class AuthService : IAuthService
{
    private readonly IHashService _hashService;

    public AuthService() => _hashService = new BCryptService();

    public AuthService(IHashService hashService) => _hashService = hashService;

    public bool isCredentialsValid(LoginDTO model, User? existingUser)
    {
        if (existingUser == null)
        {
            return false;
        }

        if (!_hashService.HashMatch(model.Password, existingUser.PasswordHash))
        {
            return false;
        }

        return true;
    }

    public ClaimsIdentity SetUserClaims(User user)
    {
        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim("Document", user.Document),
                new Claim("Email", user.Email)
            };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        return claimsIdentity;
    }
}
