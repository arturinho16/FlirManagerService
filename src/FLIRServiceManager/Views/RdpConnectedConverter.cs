using System.Globalization;
using System.Windows.Data;

namespace FLIRServiceManager.Views;

public sealed class RdpConnectedConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) =>
        values is [string address, IReadOnlySet<string> connected] && connected.Contains(address);

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
