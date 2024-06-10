using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BookingApp.WPF.View.Guest
{
    public class UsefulnessToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isUseful)
            {
                return new BitmapImage(new Uri(isUseful ? "file:///D:/SIMS_projekat/sims-ra-2024-group-5-team-b/Resources/Images/Guest/star.png" : "file:///D:/SIMS_projekat/sims-ra-2024-group-5-team-b/Resources/Images/Guest/white-star.png"));
            }
            return new BitmapImage(new Uri("file:///D:/SIMS_projekat/sims-ra-2024-group-5-team-b/Resources/Images/Guest/default_icon.png"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
