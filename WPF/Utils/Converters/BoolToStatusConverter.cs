using System;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.WPF.Utils.Converters
{
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isOpen)
            {
                return isOpen ? "Otvoren" : "Zatvoren";
            }
            return "Nepoznat";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}