using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BookingApp.WPF.View.Guest
{
    public class AllImagesPathConverter : IValueConverter
    {
        private readonly ImageService _imageService;

        public AllImagesPathConverter()
        {
            _imageService = new ImageService(Injector.CreateInstance<IImageRepository>());
        }

        public object Convert(object value, System.Type targetType, object parameter, CultureInfo culture)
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

            var images = _imageService.GetImagesByEntityAndType(accommodation.AccommodationId, ImageResourceType.ACCOMMODATION)
                                      .Where(img => accommodation.ImageIds.Contains(img.Id))
                                      .Select(img => new BitmapImage(new Uri(img.Path, UriKind.RelativeOrAbsolute)))
                                      .ToList();

            if (images.Any())
            {
                Debug.WriteLine($"Found {images.Count} images for Accommodation ID {accommodation.AccommodationId}");
                return images;
            }
            else
            {
                Debug.WriteLine($"No images found for Accommodation ID {accommodation.AccommodationId}");
            }

            return null; // Default image or null if not found
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
