namespace DotNetSkeleton.Modules.WalletModule.Helpers;

public static class WalletPricing
{
    public const decimal VndPerCoin = 1_000m;

    public static bool HasValidTopUpAmount(int coinAmount, decimal moneyAmount) =>
        coinAmount > 0
        && moneyAmount == coinAmount * VndPerCoin
        && moneyAmount == decimal.Truncate(moneyAmount);
}
