namespace DotNetSkeleton.Modules.WalletModule.Configuration;

public sealed class PaymentCallbackConfiguration
{
    public const string SectionName = "Payments";

    public string PublicBaseUrl { get; set; } = string.Empty;
    public string FrontendReturnUrl { get; set; } = string.Empty;
}
