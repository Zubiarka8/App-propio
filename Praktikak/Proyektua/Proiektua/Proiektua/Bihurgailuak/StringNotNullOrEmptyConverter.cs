using System.Globalization;

namespace Proiektua.Bihurgailuak;

/// <summary>
/// XAML-n testu bat hutsik dagoen ala ez erabakitzeko converter sinplea.
/// Zergatik: Label bat erakutsi/ezkutatzeko, errore mezuak daudenean bakarrik.
/// </summary>
public sealed class StringNotNullOrEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) return false;
        if (value is string testua) return !string.IsNullOrWhiteSpace(testua);
        return true;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

