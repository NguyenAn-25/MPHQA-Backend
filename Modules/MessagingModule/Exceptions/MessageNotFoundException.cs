using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.MessagingModule.Exceptions;

public sealed class MessageNotFoundException()
    : AppException(StatusCodes.Status404NotFound, "Không tìm thấy tin nhắn.");
