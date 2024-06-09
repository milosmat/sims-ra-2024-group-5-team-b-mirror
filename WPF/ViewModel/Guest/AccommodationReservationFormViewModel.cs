using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guest;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class AccommodationReservationFormViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public Accommodation Accommodation { get; private set; }
        public User Guest { get; private set; }

        private GuestMainWindow _guestMainWindow;
        public ICommand CheckAvailabilityCommand { get; }

        public AccommodationReservationFormViewModel(Accommodation accommodation, User guest, GuestMainWindow guestMainWindow)
        {
            Accommodation = accommodation;
            Guest = guest;
            _guestMainWindow = guestMainWindow;
            CheckAvailabilityCommand = new RelayCommand(_ => CheckAvailability());
        }

        public void CheckAvailability()
        {
            // Validate input
            if (Days < Accommodation.MinReservations)
            {
                MessageBox.Show($"Number of days should be at least {Accommodation.MinReservations}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Navigate to AvailableDates page
            _guestMainWindow.AvailableDatesOpener(Accommodation, Guest, StartDate, EndDate, Days, _guestMainWindow);
        }

        private int _days;
        public int Days
        {
            get => _days;
            set
            {
                if (_days != value)
                {
                    _days = value;
                    OnPropertyChanged(nameof(Days));
                }
            }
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
