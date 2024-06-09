using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.WPF.View.Guest;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Commands;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class MyReservationsViewModel : INotifyPropertyChanged
    {
        private AccommodationReservationService _reservationService;
        private AccommodationService _accommodationService;
        private ReservationModificationRequestService _modificationRequestService;
        private User _guest;
        private GuestMainWindow _guestMainWindow;

        public List<ReservationDisplayDTO> ReservationInfos { get; set; }

        public ICommand RequestModificationCommand { get; }
        public ICommand CancelReservationCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public MyReservationsViewModel(User guest, GuestMainWindow guestMainWindow)
        {
            _guest = guest;
            _guestMainWindow = guestMainWindow;
            InitializeServices();
            LoadReservations();

            RequestModificationCommand = new RelayCommand(param => RequestModification(param as ReservationDisplayDTO));
            CancelReservationCommand = new RelayCommand(param => CancelReservation(param as ReservationDisplayDTO));
        }

        private void InitializeServices()
        {
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _modificationRequestService = new ReservationModificationRequestService(Injector.CreateInstance<IReservationModificationRequestRepository>());
            _reservationService = new AccommodationReservationService(_modificationRequestService, _accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
        }

        private void LoadReservations()
        {
            var reservations = _reservationService.GetByUser(_guest);
            ReservationInfos = _reservationService.FindReservationInfos(reservations);

            foreach (var reservation in ReservationInfos)
            {
                var modificationRequest = _modificationRequestService.GetByReservationId(reservation.Reservation.Id);
                reservation.HasModificationRequest = modificationRequest != null;
            }

            OnPropertyChanged(nameof(ReservationInfos));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void RequestModification(ReservationDisplayDTO reservationDto)
        {
            if (reservationDto.StartDate < DateTime.Now)
            {
                MessageBox.Show("Reservation has already started.");
            }
            else
            {
                _guestMainWindow.RequestModificationOpener(reservationDto.Reservation);
            }
        }

        public void CancelReservation(ReservationDisplayDTO reservationDto)
        {
            _guestMainWindow.CancelReservationOpener(reservationDto.Reservation, _accommodationService.GetById(reservationDto.Reservation.AccommodationId));
        }

    }
}
