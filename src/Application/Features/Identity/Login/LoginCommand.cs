
using TMS.Application.Abstractions.Identity;
using TMS.Application.Abstractions.Messaging;
using TMS.Domain.Common;

namespace TMS.Application.Features.Identity.Login;
public sealed record LoginCommand(string Email, string Password) : ICommand<Result<TokenResponse>>;
