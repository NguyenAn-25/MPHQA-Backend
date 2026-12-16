using System.Globalization;
using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController]
[Route("api/v1/payments/zalopay")]
public sealed class ZaloPayController(
    IZaloPayService service,
    ITopUpOrderService orders,
    IOptions<PaymentCallbackConfiguration> options) : ControllerBase
{
    [HttpPost("callback")]
    public async Task<IActionResult> Callback([FromBody] ZaloPayCallbackRequestDto request, CancellationToken ct) =>
        Ok(await service.HandleCallbackAsync(request, ct));

    [HttpGet("return")]
    public async Task<IActionResult> Return([FromQuery] ZaloPayRedirectRequestDto request, CancellationToken ct)
    {
        var verified = service.VerifyRedirectSignature(request);
        var orderId = verified ? service.GetTopUpOrderId(request.Apptransid) : null;
        var order = orderId is { } id
            ? await orders.GetOrderAsync(id.ToString(CultureInfo.InvariantCulture), ct)
            : null;
        if (verified && order?.Status == "PENDING")
            await service.ReconcileSuccessfulRedirectAsync(request, order.OrderCode, ct);
        return PaymentRedirector.Redirect(this, options.Value.FrontendReturnUrl, order?.OrderCode, verified);
    }
}
