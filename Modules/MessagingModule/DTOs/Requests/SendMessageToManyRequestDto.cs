using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class SendMessageToManyRequestDto : IValidatableObject
{
    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public IReadOnlyList<int> UserIds { get; init; } = [];

    [MaxLength(5000)]
    public string? Content { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (UserIds is null)
            yield break;
        if (UserIds.Any(id => id < 1))
            yield return new ValidationResult("Mỗi userId phải là số nguyên dương.", [nameof(UserIds)]);
        if (UserIds.Distinct().Count() != UserIds.Count)
            yield return new ValidationResult("Danh sách userIds không được trùng lặp.", [nameof(UserIds)]);
    }
}
