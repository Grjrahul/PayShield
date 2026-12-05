using PayShield.Models.Entities;

namespace PayShield.Services;

public interface IAuthService
{
    Task<AppUser?> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);
}
