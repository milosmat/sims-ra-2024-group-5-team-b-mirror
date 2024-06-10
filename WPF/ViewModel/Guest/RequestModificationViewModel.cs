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
    public class RequestModificationViewModel : INotifyPropertyChanged
    {
        private readonly ReservationModificationRequestService _reservationModificationService;
        public AccommodationReservation Reservation { get; set; }

        public ICommand SendRequestCommand { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private GuestMainWindow _guestMainWindow;

        public RequestModificationViewModel(AccommodationReservation reservation, GuestMainWindow guestMainWindow)
        {
            Reservation = reservation;
            _guestMainWindow = guestMainWindow;
            _reservationModificationService = new ReservationModificationRequestService(Injector.CreateInstance<IReservationModificationRequestRepository>());

            SendRequestCommand = new RelayCommand(SendRequest, CanSendRequestExecute);
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get { return _startDate; }
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    ValidateDates();
                    OnPropertyChanged(nameof(StartDate));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get { return _endDate; }
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    ValidateDates();
                    OnPropertyChanged(nameof(EndDate));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _startDateError;
        public string StartDateError
        {
            get { return _startDateError; }
            set
            {
                _startDateError = value;
                OnPropertyChanged(nameof(StartDateError));
            }
        }

        private string _endDateError;
        public string EndDateError
        {
            get { return _endDateError; }
            set
            {
                _endDateError = value;
                OnPropertyChanged(nameof(EndDateError));
            }
        }

        private bool _canSendRequest;
        public bool CanSendRequest
        {
            get { return _canSendRequest; }
            set
            {
                if (_canSendRequest != value)
                {
                    _canSendRequest = value;
                    OnPropertyChanged(nameof(CanSendRequest));
                }
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ValidateDates()
        {
            if (!StartDate.HasValue || !EndDate.HasValue)
            {
                EndDateError = "Oba datuma moraju biti selektovana.";
            }
            else if (StartDate.Value >= EndDate.Value)
            {
                EndDateError = "Datum završetka mora biti posle datuma početka.";
            }
            else if (StartDate.Value == EndDate.Value)
            {
                EndDateError = "Datum početka ne može biti isti kao datum završetka.";
            }
            else
            {
                EndDateError = null;
            }

            CanSendRequest = string.IsNullOrWhiteSpace(StartDateError) && string.IsNullOrWhiteSpace(EndDateError);
        }

        private bool CanSendRequestExecute(object parameter)
        {
            return CanSendRequest;
        }

        private void SendRequest(object parameter)
        {
            if (!CanSendRequestExecute(parameter))
            {
                return;
            }

            var page = parameter as RequestModification;
            if (page != null)
            {
                DateTime newStartDate = page.StartDatePicker.SelectedDate ?? DateTime.MinValue;
                DateTime newEndDate = page.EndDatePicker.SelectedDate ?? DateTime.MinValue;

                _reservationModificationService.SendRequest(Reservation.Id, newStartDate, newEndDate);
            }
            _guestMainWindow.MyReservationsOpener();
        }
    }
}
