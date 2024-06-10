using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;
using MaterialDesignThemes.Wpf;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class ReservationConfirmationViewModel : INotifyPropertyChanged
    {
        private int? _guestNumber;
        private readonly int _guestId;
        private readonly string _selectedDateRange;
        private readonly int _days;
        private readonly int _maxCapacity;
        public Accommodation Accommodation { get; private set; }
        private AccommodationReservationService _accommodationReservationService;
        private SuperGuestService _superGuestService;
        private GuestMainWindow _guestMainWindow;
        public SingleImagePathConverter pathConverter;
        public event PropertyChangedEventHandler PropertyChanged;

        private User Guest;

        public ICommand ConfirmReservationCommand { get; private set; }
        public ICommand NavigateToAccommodationReservationFormCommand { get; private set; }

        public SnackbarMessageQueue MessageQueue { get; set; }

        public ReservationConfirmationViewModel(Accommodation accommodation, int guestId, string selectedDateRange, int days, int maxCapacity, GuestMainWindow guestMainWindow, User guest, SnackbarMessageQueue MessageQueue)
        {
            Accommodation = accommodation;
            _guestId = guestId;
            _selectedDateRange = selectedDateRange;
            _days = days;
            Guest = guest;
            _maxCapacity = maxCapacity;
            _guestMainWindow = guestMainWindow;
            this.MessageQueue = MessageQueue;
            InitializeServices();
            pathConverter = new SingleImagePathConverter();
            ConfirmReservationCommand = new RelayCommand(ConfirmReservation, CanConfirmReservationExecute);
            NavigateToAccommodationReservationFormCommand = new RelayCommand(NavigateToAccommodationReservationForm);
        }

        private void InitializeServices()
        {
            var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _accommodationReservationService = new AccommodationReservationService(accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            _superGuestService = new SuperGuestService(Injector.CreateInstance<ISuperGuestRepository>(), _accommodationReservationService);
        }

        private string _guestNumberString;
        public string GuestNumberString
        {
            get { return _guestNumberString; }
            set
            {
                if (_guestNumberString != value)
                {
                    _guestNumberString = value;
                    ValidateGuestNumber();
                    OnPropertyChanged(nameof(GuestNumberString));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _guestNumberError;
        public string GuestNumberError
        {
            get { return _guestNumberError; }
            set
            {
                _guestNumberError = value;
                OnPropertyChanged(nameof(GuestNumberError));
            }
        }

        private bool _canConfirmReservation;
        public bool CanConfirmReservation
        {
            get { return _canConfirmReservation; }
            set
            {
                if (_canConfirmReservation != value)
                {
                    _canConfirmReservation = value;
                    OnPropertyChanged(nameof(CanConfirmReservation));
                }
            }
        }

        private void ValidateGuestNumber()
        {
            if (string.IsNullOrWhiteSpace(GuestNumberString))
            {
                GuestNumberError = "Broj ljudi je obavezan.";
                _guestNumber = null;
            }
            else if (!int.TryParse(GuestNumberString, out int result))
            {
                GuestNumberError = "Broj ljudi mora biti broj.";
                _guestNumber = null;
            }
            else if (result <= 0)
            {
                GuestNumberError = "Broj ljudi mora biti pozitivan broj.";
                _guestNumber = null;
            }
            else if (result > _maxCapacity)
            {
                GuestNumberError = $"Broj ljudi ne može biti veći od {_maxCapacity}.";
                _guestNumber = null;
            }
            else
            {
                GuestNumberError = null;
                _guestNumber = result;
            }

            CanConfirmReservation = string.IsNullOrWhiteSpace(GuestNumberError);
        }

        private bool CanConfirmReservationExecute(object parameter)
        {
            return CanConfirmReservation;
        }

        public void ConfirmReservation(object parameter)
        {
            if (!CanConfirmReservationExecute(parameter))
            {
                return;
            }

            _superGuestService.ConfirmReservation(_guestNumber ?? 0, Accommodation.AccommodationId, _guestId, _selectedDateRange, _days, _maxCapacity);

            // Prikaz poruke o uspešnoj rezervaciji
            MessageQueue?.Enqueue("Rezervacija je uspešno obavljena.", "OK", () => { });

            _guestMainWindow.AccommodationsOpener();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void NavigateToAccommodationReservationForm(object parameter)
        {
            var selectedAccommodation = parameter as Accommodation;
            if (selectedAccommodation != null)
            {
                _guestMainWindow.AccommodationReservationFormOpener(selectedAccommodation, Guest);
            }
        }
    }
}
