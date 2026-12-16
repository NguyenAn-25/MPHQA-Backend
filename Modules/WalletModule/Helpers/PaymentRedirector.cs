using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.WalletModule.Helpers;

internal static class PaymentRedirector
{
    public static IActionResult Redirect(ControllerBase controller, string url, string? orderCode, bool verified)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)))
            return controller.Ok(new { orderCode, verified, message = "Kiểm tra trạng thái đơn nạp xu qua API chi tiết." });
        var separator = url.Contains('?') ? '&' : '?';
        return controller.Redirect(url + separator + "orderCode=" + Uri.EscapeDataString(orderCode ?? "")
            + "&verified=" + verified.ToString().ToLowerInvariant());
    }
}
