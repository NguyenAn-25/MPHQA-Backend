using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.DTOs.Requests;

public sealed class CreateMessageImagesRequestDto
{
    [Required]
    [MinLength(1)]
    public List<string?> Images { get; init; } = [];
}
