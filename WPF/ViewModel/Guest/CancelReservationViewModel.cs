using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;
using MaterialDesignThemes.Wpf;
using System.ComponentModel;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class CancelReservationViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationReservationService _reservationService;
        public AccommodationReservation Reservation { get; set; }
        public Accommodation Accommodation { get; set; }
        public ICommand ConfirmCancellationCommand { get; private set; }
        public ICommand NavigateToAccommodationReservationFormCommand { get; private set; }
        private readonly User _guest;
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly GuestMainWindow _guestMainWindow;
        private readonly SnackbarMessageQueue _messageQueue;

        public CancelReservationViewModel(AccommodationReservation reservation, Accommodation accommodation, GuestMainWindow guestMainWindow, User user, SnackbarMessageQueue messageQueue)
        {
            Reservation = reservation;
            _guestMainWindow = guestMainWindow;
            _guest = user;
            _messageQueue = messageQueue;
            var _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _reservationService = new AccommodationReservationService(_accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            Accommodation = accommodation;
            ConfirmCancellationCommand = new RelayCommand(ConfirmCancellation);
            NavigateToAccommodationReservationFormCommand = new RelayCommand(NavigateToAccommodationReservationForm);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ConfirmCancellation(object parameter)
        {
            var success = _reservationService.CancelReservation(Reservation);
            if (success)
            {
                _messageQueue.Enqueue("Rezervacija je uspešno otkazana."); // Koristite Snackbar za prikaz poruke
            }
            else
            {
                _messageQueue.Enqueue("Nije moguće otkazati rezervaciju. Rok za otkazivanje je prošao."); // Koristite Snackbar za prikaz poruke
            }
            _guestMainWindow.MyReservationsOpener();
        }

        private void NavigateToAccommodationReservationForm(object parameter)
        {
            var selectedAccommodation = parameter as Accommodation;
            if (selectedAccommodation != null)
            {
                _guestMainWindow.AccommodationReservationFormOpener(selectedAccommodation, _guest);
            }
        }
    }
}
