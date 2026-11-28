using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.MessagingModule.Exceptions;

public sealed class MessageRequestInvalidException(string message)
    : AppException(StatusCodes.Status400BadRequest, message);
