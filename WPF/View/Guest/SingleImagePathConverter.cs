using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BookingApp.WPF.View.Guest
{
    public class SingleImagePathConverter : IValueConverter
    {
        private readonly ImageService _imageService;

        public SingleImagePathConverter()
        {
            _imageService = new ImageService(Injector.CreateInstance<IImageRepository>());
        }

        public object Convert(object value,  System.Type targetType, object parameter, CultureInfo culture)
        {
            var accommodation = value as Accommodation;

            if (accommodation == null)
            {
                Debug.WriteLine("Accommodation is null.");
                return null;
            }

            if (accommodation.ImageIds == null || !accommodation.ImageIds.Any())
            {
                Debug.WriteLine($"No Image IDs for Accommodation ID {accommodation.AccommodationId}");
                return null;
            }

            var image = _imageService.GetImagesByEntityAndType(accommodation.AccommodationId, ImageResourceType.ACCOMMODATION)
                                      .FirstOrDefault(img => accommodation.ImageIds.Contains(img.Id));

            if (image != null)
            {
                Debug.WriteLine($"Image Path for Accommodation ID {accommodation.AccommodationId}: {image.Path}");
                return new BitmapImage(new Uri(image.Path, UriKind.RelativeOrAbsolute));
            }
            else
            {
                Debug.WriteLine($"No image found for Accommodation ID {accommodation.AccommodationId}");
            }

            return null; // Default image or null if not found
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
