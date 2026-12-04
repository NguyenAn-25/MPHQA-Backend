using System.ComponentModel;
using System.Globalization;
using DotNetSkeleton.Modules.WalletModule.Enums;

namespace DotNetSkeleton.Modules.WalletModule.Converters;

public sealed class WalletTransactionTypeTypeConverter : EnumConverter
{
    public WalletTransactionTypeTypeConverter() : base(typeof(WalletTransactionType))
    {
    }

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is string text)
        {
            return text.Trim().ToUpperInvariant() switch
            {
                "TOPUP" => WalletTransactionType.Topup,
                "POST_FEE" => WalletTransactionType.PostFee,
                "CONNECTION_FEE" => WalletTransactionType.ConnectionFee,
                "REFUND" => WalletTransactionType.Refund,
                _ => throw new FormatException(
                    "type phải là TOPUP, POST_FEE, CONNECTION_FEE hoặc REFUND.")
            };
        }

        return base.ConvertFrom(context, culture, value);
    }
}
