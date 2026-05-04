
using TMS.Domain.Entities;

namespace TMS.Application.Abstractions.Identity;
public interface ITokenService
{
    Task<TokenResponse> GenerateTokenAsync(UserEntity user, CancellationToken cancellationToken = default);
    Task<TokenResponse> RefreshTokenAsync(string accessToken, string refreshToken, CancellationToken cancellationToken = default);
}

public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt);
