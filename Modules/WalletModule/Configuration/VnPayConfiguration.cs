namespace DotNetSkeleton.Modules.WalletModule.Configuration;

public sealed class VnPayConfiguration
{
    public const string SectionName = "Payments:VnPay";

    public string PaymentUrl { get; set; } = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
    public string TmnCode { get; set; } = string.Empty;
    public string HashSecret { get; set; } = string.Empty;
}
