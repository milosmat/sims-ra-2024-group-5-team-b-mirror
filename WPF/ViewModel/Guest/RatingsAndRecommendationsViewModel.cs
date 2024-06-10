using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.Commands;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class RatingsAndRecommendationsViewModel : INotifyPropertyChanged
    {
        private AccommodationReservationService _reservationService;
        private AccommodationService _accommodationService;
        private ReservationModificationRequestService _modificationRequestService;
        private User _guest;
        private GuestMainWindow _guestMainWindow;
        public SingleImagePathConverter SingleImagePathConverter;
        public List<ReservationDisplayDTO> ReservationInfos { get; set; }

        public ICommand RateCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public RatingsAndRecommendationsViewModel(User guest, GuestMainWindow guestMainWindow)
        {
            _guest = guest;
            _guestMainWindow = guestMainWindow;
            InitializeServices();
            LoadReservations();
            SingleImagePathConverter = new SingleImagePathConverter();
            RateCommand = new RelayCommand(param => Rate(param as ReservationDisplayDTO));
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
            OnPropertyChanged(nameof(ReservationInfos));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Rate(ReservationDisplayDTO reservationDto)
        {
            if (!CanRate(reservationDto))
            {
                return;
            }
            _guestMainWindow.RateFormOpener(reservationDto.Reservation);
        }

        private bool CanRate(ReservationDisplayDTO reservationDto)
        {
            if ((DateTime.Now - reservationDto.Reservation.EndDate).TotalDays > 5)
            {
                return false;
            }
            if (reservationDto.Reservation.EndDate > DateTime.Now)
            {
                return false;
            }
            if (reservationDto.Reservation.IsAccommodationAndOwnerRated)
            {
                return false;
            }
            return true;
        }
    }
}
