namespace DotNetSkeleton.Modules.WalletModule.Configuration;

public sealed class ZaloPayConfiguration
{
    public const string SectionName = "Payments:ZaloPay";

    public int AppId { get; set; }
    public string Key1 { get; set; } = string.Empty;
    public string Key2 { get; set; } = string.Empty;
    public string CreateOrderUrl { get; set; } = string.Empty;
    public string QueryOrderUrl { get; set; } = string.Empty;
    public string CallbackUrl { get; set; } = string.Empty;
    public string RedirectUrl { get; set; } = string.Empty;
}
