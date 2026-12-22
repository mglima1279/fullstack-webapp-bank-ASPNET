using app_bank.Models;
using app_bank.Models.DTOs;
using System.Security.Claims;

namespace app_bank.Controllers.Services;

public interface IAuthService
{
    public bool isCredentialsValid(LoginDTO model, User? existingUser);

    public ClaimsIdentity SetUserClaims(User user);
}
