
using TMS.Application.Abstractions.Identity;
using TMS.Application.Abstractions.Messaging;
using TMS.Domain.Common;
using TMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace TMS.Application.Features.Identity.Login;
public sealed class LoginCommandHandler(
    UserManager<UserEntity> userManager,
    ITokenService tokenService) : ICommandHandler<LoginCommand, Result<TokenResponse>>
{
    public async Task<Result<TokenResponse>> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(command.Email);
        if (user is null)
            return Result.Failure<TokenResponse>(Error.Validation("Auth.InvalidCredentials", "Invalid email or password."));

        var isValidPassword = await userManager.CheckPasswordAsync(user, command.Password);
        if (!isValidPassword)
            return Result.Failure<TokenResponse>(Error.Validation("Auth.InvalidCredentials", "Invalid email or password."));

        var token = await tokenService.GenerateTokenAsync(user, cancellationToken);
        return Result.Success(token);
    }
}
