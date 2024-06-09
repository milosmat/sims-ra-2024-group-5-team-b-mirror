using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class ReservationConfirmationViewModel : INotifyPropertyChanged
    {
        private int _guestNumber;
        private readonly int _guestId;
        private readonly string _selectedDateRange;
        private readonly int _days;
        private readonly int _maxCapacity;
        public Accommodation Accommodation { get; private set; }
        private AccommodationReservationService _accommodationReservationService;
        private SuperGuestService _superGuestService;
        private GuestMainWindow _guestMainWindow;

        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand ConfirmReservationCommand { get; private set; }

        public ReservationConfirmationViewModel(Accommodation accommodation, int guestId, string selectedDateRange, int days, int maxCapacity, GuestMainWindow guestMainWindow)
        {
            Accommodation = accommodation;
            _guestId = guestId;
            _selectedDateRange = selectedDateRange;
            _days = days;
            _maxCapacity = maxCapacity;
            _guestMainWindow = guestMainWindow;
            InitializeServices();

            ConfirmReservationCommand = new RelayCommand(ConfirmReservation);
        }

        private void InitializeServices()
        {
            var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _accommodationReservationService = new AccommodationReservationService(accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            _superGuestService = new SuperGuestService(Injector.CreateInstance<ISuperGuestRepository>(), _accommodationReservationService);
        }

        public int GuestNumber
        {
            get { return _guestNumber; }
            set
            {
                if (_guestNumber != value)
                {
                    _guestNumber = value;
                    OnPropertyChanged(nameof(GuestNumber));
                }
            }
        }

        public void ConfirmReservation(object parameter)
        {
            if (_guestNumber > _maxCapacity || _guestNumber < 1)
            {
                MessageBox.Show($"Number of people cannot exceed {_maxCapacity}. Please enter a valid number.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _superGuestService.ConfirmReservation(_guestNumber, Accommodation.AccommodationId, _guestId, _selectedDateRange, _days, _maxCapacity);
            _guestMainWindow.AccommodationsOpener();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
