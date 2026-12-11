using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.Services;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Shared.Controllers;
using DotNetSkeleton.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController, Authorize(Roles = "USER,ADMIN")]
[Route("api/v1/topup-orders")]
public sealed class TopUpOrdersController(ITopUpOrderService service) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTopUpOrderRequestDto request, CancellationToken ct)
    {
        Console.WriteLine(HttpContext.Connection.RemoteIpAddress?.ToString());

        var result = await service.CreateAsync(User.GetRequiredUserId(), request,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1", ct);
        return result is null ? NotFoundResponse("Không tìm thấy phương thức thanh toán.") : CreatedResponse(result).Result!;
    }

    [HttpGet("{idOrCode}")]
    public async Task<IActionResult> Detail(string idOrCode, CancellationToken ct)
    {
        var owner = await service.GetOrderOwnerAsync(idOrCode, ct);
        if (owner is null) return NotFoundResponse("Không tìm thấy đơn nạp xu.");
        if (!User.IsInRole("ADMIN") && owner != User.GetRequiredUserId()) return ForbiddenResponse();
        var order = await service.GetOrderAsync(idOrCode, ct);
        return order is null ? NotFoundResponse("Không tìm thấy đơn nạp xu.") : OkResponse(order).Result!;
    }
}
