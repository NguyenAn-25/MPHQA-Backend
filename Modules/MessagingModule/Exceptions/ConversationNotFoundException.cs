using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.MessagingModule.Exceptions;

public sealed class ConversationNotFoundException()
    : AppException(StatusCodes.Status404NotFound, "Không tìm thấy cuộc trò chuyện.");
