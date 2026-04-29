using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace WarhammerAOS.WPF.Converters
{
    public class StringToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Si la valeur est null ou vide, on retourne null
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            string path = value.ToString();

            // Si le fichier n'existe pas, on retourne null
            if (!File.Exists(path))
                return null;

            // On crée un BitmapImage à partir du chemin
            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(path, UriKind.Absolute);
                image.EndInit();
                return image;
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // On n'a pas besoin de convertir dans l'autre sens
            throw new NotImplementedException();
        }
    }
}