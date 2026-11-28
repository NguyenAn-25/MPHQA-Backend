using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.MessagingModule.Exceptions;

public sealed class ConversationForbiddenException()
    : AppException(StatusCodes.Status403Forbidden, "Bạn không tham gia cuộc trò chuyện này.");
