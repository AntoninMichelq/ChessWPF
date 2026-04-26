using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Data;

namespace ChessEngine.Converters
{
    internal class StringToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return new Uri("pack://application:,,,/Component/Piece/" + (string) value + ".png");
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
