namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayRedirectRequestDto(
    string? Appid,
    string? Apptransid,
    string? Pmcid,
    string? Bankcode,
    string? Amount,
    string? Discountamount,
    string? Status,
    string? Checksum);
