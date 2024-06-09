using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;
using BookingApp.WPF.View.Guest;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class AvailableAccommodationsViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationReservationService _reservationService;
        private readonly User _guest;
        private readonly GuestMainWindow _guestMainWindow;

        private List<Accommodation> _availableAccommodations;
        public List<Accommodation> AvailableAccommodations
        {
            get { return _availableAccommodations; }
            set
            {
                if (_availableAccommodations != value)
                {
                    _availableAccommodations = value;
                    OnPropertyChanged(nameof(AvailableAccommodations));
                }
            }
        }

        public AvailableAccommodationsViewModel(int numberOfPeople, DateTime startDate, DateTime endDate, int duration, User guest, GuestMainWindow guestMainWindow)
        {
            var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _reservationService = new AccommodationReservationService(accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            _guest = guest;
            _guestMainWindow = guestMainWindow;

            SearchAvailableAccommodations(numberOfPeople, startDate, endDate, duration);

            SelectAccommodationCommand = new RelayCommand(SelectAccommodation);
        }

        public ICommand SelectAccommodationCommand { get; }

        private void SearchAvailableAccommodations(int numberOfPeople, DateTime startDate, DateTime endDate, int duration)
        {
            var accommodations = _reservationService.FindAvailableAccommodationsWithDateRanges(numberOfPeople, startDate, endDate, duration)
                                                     .Select(a => a.Item1)
                                                     .Distinct()
                                                     .ToList();

            AvailableAccommodations = accommodations;
        }

        private void SelectAccommodation(object parameter)
        {
            var accommodation = parameter as Accommodation;
            if (accommodation != null)
            {
                MessageBox.Show($"You selected: {accommodation.Name}", "Accommodation Selected", MessageBoxButton.OK, MessageBoxImage.Information);
                // Implement any further action after selecting an accommodation, like navigating to details page.
                _guestMainWindow.AccommodationReservationFormOpener(accommodation, _guest);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
