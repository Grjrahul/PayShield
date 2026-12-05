using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PayShield.Data;
using PayShield.Models.Entities;

namespace PayShield.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AppUser?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        var normalizedEmail = email.Trim().ToLower();

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && u.IsActive, cancellationToken);

        if (user == null)
            return null;

        var hasher = new PasswordHasher<AppUser>();
        var verifyResult = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (verifyResult == PasswordVerificationResult.Success ||
            verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            return user;
        }

        return null;
    }
}
