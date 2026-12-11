namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record WalletResponseDto(int Id, int UserId, int Balance, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
