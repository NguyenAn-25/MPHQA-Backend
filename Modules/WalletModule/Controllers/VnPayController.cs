using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController]
[Route("api/v1/payments/vnpay")]
public sealed class VnPayController(IVnPayService service, IOptions<PaymentCallbackConfiguration> options) : ControllerBase
{
    [HttpGet("ipn")]
    public async Task<IActionResult> Ipn(CancellationToken ct)
    {
        var values = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());
        var response = await service.HandleIpnAsync(values, ct);
        return Ok(response);
    }

    [HttpGet("return")]
    public IActionResult Return()
    {
        var values = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());
        return PaymentRedirector.Redirect(this, options.Value.FrontendReturnUrl,
            values.GetValueOrDefault("vnp_TxnRef"), service.VerifySignature(values));
    }
}
