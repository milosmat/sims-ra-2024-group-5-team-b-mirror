using System;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.WPF.View.Guest
{
    public class AccommodationTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;

            string type = value.ToString().ToUpperInvariant();
            switch (type)
            {
                case "APARTMENT":
                    return "Apartman";
                case "HOUSE":
                    return "Kuća";
                case "COTTAGE":
                    return "Vikendica";
                default:
                    return "Nepoznato";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
