using DotNetSkeleton.Shared.Exceptions;

namespace DotNetSkeleton.Modules.JobModule.Exceptions;

public sealed class JobFeedbackCreationException(int statusCode, string message, string code)
    : AppException(statusCode, message, code);
