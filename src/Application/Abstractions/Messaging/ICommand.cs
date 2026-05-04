
using TMS.Domain.Common;

namespace TMS.Application.Abstractions.Messaging;
public interface ICommand : ICommand<Result>;

public interface ICommand<TResponse>;
