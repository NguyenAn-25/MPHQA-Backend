using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.MessagingModule.Exceptions;

public sealed class ConversationAlreadyExistsException()
    : AppException(StatusCodes.Status409Conflict, "Cuộc trò chuyện giữa hai người dùng đã tồn tại.");
