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
    public class CancelReservationViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationReservationService _reservationService;
        public AccommodationReservation Reservation { get; set; }
        public Accommodation Accommodation { get; set; }
        public ICommand ConfirmCancellationCommand { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private GuestMainWindow _guestMainWindow;

        public CancelReservationViewModel(AccommodationReservation reservation,Accommodation accommodation, GuestMainWindow guestMainWindow)
        {
            Reservation = reservation;
            _guestMainWindow = guestMainWindow;
            var _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _reservationService = new AccommodationReservationService(_accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            Accommodation = accommodation;
            ConfirmCancellationCommand = new RelayCommand(ConfirmCancellation);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ConfirmCancellation(object parameter)
        {
            var result = MessageBox.Show("Da li ste sigurni da želite da otkažete rezervaciju?", "Potvrda otkazivanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                var success = _reservationService.CancelReservation(Reservation);
                if (success)
                {
                    MessageBox.Show("Rezervacija je uspešno otkazana.", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Nije moguće otkazati rezervaciju. Rok za otkazivanje je prošao.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                _guestMainWindow.MyReservationsOpener();
            }
        }
    }
}
