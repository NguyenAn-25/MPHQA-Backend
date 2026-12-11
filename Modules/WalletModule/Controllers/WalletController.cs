using DotNetSkeleton.Modules.WalletModule.Services;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using DotNetSkeleton.Shared.Controllers;
using DotNetSkeleton.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotNetSkeleton.Modules.WalletModule.Controllers;

[ApiController, Authorize(Roles = "USER,ADMIN")]
[Route("api/v1/wallet/me")]
public sealed class WalletController(IWalletService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var wallet = await service.GetWalletAsync(User.GetRequiredUserId(), ct);
        return wallet is null ? NotFoundResponse("Không tìm thấy ví.") : OkResponse(wallet).Result!;
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> Transactions([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string? type = null, CancellationToken ct = default)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (long)(page - 1) * pageSize > int.MaxValue || !WalletService.TryParseType(type, out var parsed))
            return BadRequestResponse("Tham số phân trang hoặc loại giao dịch không hợp lệ.");
        return OkResponse(await service.GetTransactionsAsync(User.GetRequiredUserId(), page, pageSize, parsed, ct)).Result!;
    }
}
