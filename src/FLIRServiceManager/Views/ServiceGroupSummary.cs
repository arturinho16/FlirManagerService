using System.Globalization;
using System.Windows.Data;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Views;

/// <summary>Resumen visual de los registros filtrados de una categoría.</summary>
public sealed class ServiceGroupSummary : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not CollectionViewGroup group) return string.Empty;
        int running = 0, stopped = 0;
        foreach (var service in group.Items.OfType<ServiceRecord>())
        {
            if (service.State.Equals("Running", StringComparison.OrdinalIgnoreCase)) running++;
            else if (service.State.Equals("Stopped", StringComparison.OrdinalIgnoreCase)) stopped++;
        }
        int others = group.ItemCount - running - stopped;
        string result = $"{running} en ejecución   ·   {stopped} {(stopped == 1 ? "detenido" : "detenidos")}";
        return others == 0 ? result : $"{result}   ·   Otros estados {others}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

/// <summary>Reserva espacio para el control nativo de expansión y el margen de la fila.</summary>
public sealed class ServiceHeaderWidth : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double width && double.IsFinite(width) ? Math.Max(0, width - 32) : 0d;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
