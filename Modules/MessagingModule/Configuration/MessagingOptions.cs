using System.ComponentModel.DataAnnotations;

namespace DotNetSkeleton.Modules.MessagingModule.Configuration;

public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    [Range(1, int.MaxValue)]
    public int MaxImagesPerRequest { get; init; } = 4;
}
