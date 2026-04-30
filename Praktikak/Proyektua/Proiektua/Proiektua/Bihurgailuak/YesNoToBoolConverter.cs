using System.Globalization;

namespace Proiektua.Bihurgailuak;

public sealed class YesNoToBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) return false;
        if (value is not string s) return false;
        return string.Equals(s.Trim(), "Bai", StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

