using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WarhammerAOS.WPF.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Si la valeur est null → Collapsed (caché)
            // Si la valeur n'est pas null → Visible
            if (parameter != null && parameter.ToString() == "inverse")
                return value == null ? Visibility.Visible : Visibility.Collapsed;

            return value == null ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}