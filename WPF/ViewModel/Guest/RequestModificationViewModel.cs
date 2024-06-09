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

            SendRequestCommand = new RelayCommand(SendRequest);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void SendRequest(object parameter)
        {
            var page = parameter as RequestModification;
            if (page != null)
            {
                DateTime newStartDate = page.StartDatePicker.SelectedDate ?? DateTime.MinValue;
                DateTime newEndDate = page.EndDatePicker.SelectedDate ?? DateTime.MinValue;

                var flag = _reservationModificationService.SendRequest(Reservation.Id, newStartDate, newEndDate);
                if (flag)
                {
                    MessageBox.Show("Request sent successfully.");
                }
                else
                {
                    MessageBox.Show("Error. Check fields again.");
                }
            }
            _guestMainWindow.MyReservationsOpener();
        }
    }
}
