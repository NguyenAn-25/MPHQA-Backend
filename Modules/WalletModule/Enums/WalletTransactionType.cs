using System.ComponentModel;
using DotNetSkeleton.Modules.WalletModule.Converters;

namespace DotNetSkeleton.Modules.WalletModule.Enums;

[TypeConverter(typeof(WalletTransactionTypeTypeConverter))]
public enum WalletTransactionType
{
    Topup,
    PostFee,
    ConnectionFee,
    Refund
}
