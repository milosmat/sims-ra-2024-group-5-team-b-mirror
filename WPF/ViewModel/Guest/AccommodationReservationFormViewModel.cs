using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Linq;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class AccommodationReservationFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public Accommodation Accommodation { get; private set; }
        public User Guest { get; private set; }
        public AllImagesPathConverter _ImagesPathConverter;
        private GuestMainWindow _guestMainWindow;
        public ICommand CheckAvailabilityCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }

        private ImageService _imageService;
        private int _currentImageIndex;

        public AccommodationReservationFormViewModel(Accommodation accommodation, User guest, GuestMainWindow guestMainWindow)
        {
            Accommodation = accommodation;
            Guest = guest;
            _guestMainWindow = guestMainWindow;
            CheckAvailabilityCommand = new RelayCommand(_ => CheckAvailability(), _ => CanCheckAvailability);
            _ImagesPathConverter = new AllImagesPathConverter();
            NextImageCommand = new RelayCommand(_ => NextImage());
            PreviousImageCommand = new RelayCommand(_ => PreviousImage());

            _imageService = new ImageService(Injector.CreateInstance<IImageRepository>());
            LoadImages();
        }

        private ObservableCollection<BitmapImage> _images;
        public ObservableCollection<BitmapImage> Images
        {
            get => _images;
            set
            {
                _images = value;
                OnPropertyChanged(nameof(Images));
            }
        }

        public BitmapImage CurrentImage
        {
            get
            {
                if (Images != null && Images.Count > 0)
                    return Images[_currentImageIndex];
                return null;
            }
        }

        private void LoadImages()
        {
            if (Accommodation != null && Accommodation.ImageIds != null && Accommodation.ImageIds.Any())
            {
                var images = _imageService.GetImagesByEntityAndType(Accommodation.AccommodationId, ImageResourceType.ACCOMMODATION)
                                          .Where(img => Accommodation.ImageIds.Contains(img.Id))
                                          .Select(img => new BitmapImage(new Uri(img.Path, UriKind.RelativeOrAbsolute)))
                                          .ToList();
                Images = new ObservableCollection<BitmapImage>(images);
                _currentImageIndex = 0;
                OnPropertyChanged(nameof(CurrentImage));
            }
        }

        private void NextImage()
        {
            if (_currentImageIndex < Images.Count - 1)
            {
                _currentImageIndex++;
            }
            else
            {
                _currentImageIndex = 0;
            }
            OnPropertyChanged(nameof(CurrentImage));
        }

        private void PreviousImage()
        {
            if (_currentImageIndex > 0)
            {
                _currentImageIndex--;
            }
            else
            {
                _currentImageIndex = Images.Count - 1;
            }
            OnPropertyChanged(nameof(CurrentImage));
        }

        private string _daysString;
        public string DaysString
        {
            get => _daysString;
            set
            {
                if (_daysString != value)
                {
                    _daysString = value;
                    ValidateDays();
                    OnPropertyChanged(nameof(DaysString));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private int? _days;
        public int? Days
        {
            get => _days;
            private set
            {
                if (_days != value)
                {
                    _days = value;
                    OnPropertyChanged(nameof(Days));
                }
            }
        }

        private string _daysError;
        public string DaysError
        {
            get => _daysError;
            set
            {
                _daysError = value;
                OnPropertyChanged(nameof(DaysError));
            }
        }

        private bool _canCheckAvailability;
        public bool CanCheckAvailability
        {
            get => _canCheckAvailability;
            set
            {
                if (_canCheckAvailability != value)
                {
                    _canCheckAvailability = value;
                    OnPropertyChanged(nameof(CanCheckAvailability));
                }
            }
        }

        private void ValidateDays()
        {
            if (string.IsNullOrWhiteSpace(DaysString))
            {
                DaysError = "Broj dana je obavezan.";
                Days = null;
            }
            else if (!int.TryParse(DaysString, out int result))
            {
                DaysError = "Broj dana mora biti broj.";
                Days = null;
            }
            else if (result <= 0)
            {
                DaysError = "Broj dana mora biti pozitivan broj.";
                Days = null;
            }
            else if (result < Accommodation.MinReservations)
            {
                DaysError = $"Broj dana ne može biti manji od minimalnog broja dana ({Accommodation.MinReservations}).";
                Days = null;
            }
            else
            {
                DaysError = null;
                Days = result;
            }

            CanCheckAvailability = string.IsNullOrWhiteSpace(DaysError);
        }

        public void CheckAvailability()
        {
            // Validate input
            if (Days < Accommodation.MinReservations)
            {
                return;
            }

            // Navigate to AvailableDates page
            _guestMainWindow.AvailableDatesOpener(Accommodation, Guest, StartDate, EndDate, Days ?? 0, _guestMainWindow);
        }

        private DateTime _startDate = DateTime.Today;
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }

        private DateTime _endDate = DateTime.Today;
        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }
    }
}
