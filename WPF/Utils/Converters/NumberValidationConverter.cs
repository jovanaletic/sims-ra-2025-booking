using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace BookingApp.WPF.Utils.Converters
{
    public class NumberValidationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text && !string.IsNullOrWhiteSpace(text))
            {
                // Vrati true ako text SADRŽI brojeve (za crvenu boju)
                return text.Any(char.IsDigit);
            }

            // Vrati false ako je prazan tekst (nema greške)
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}