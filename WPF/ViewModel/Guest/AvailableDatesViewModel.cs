using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Application.UseCases;
using BookingApp.WPF.View.Guest;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class AvailableDatesViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public Accommodation Accommodation { get; private set; }
        public User Guest { get; private set; }
        private DateTime StartDate { get; }
        private DateTime EndDate { get; }
        private int Days { get; }
        private GuestMainWindow GuestMainWindow { get; }
        private AccommodationReservationService ReservationService { get; }

        public ObservableCollection<DateRangeViewModel> AvailableDates { get; }

        public ICommand ReserveCommand { get; }

        private string _selectedDateRange;
        public string SelectedDateRange
        {
            get => _selectedDateRange;
            set
            {
                if (_selectedDateRange != value)
                {
                    _selectedDateRange = value;
                    OnPropertyChanged(nameof(SelectedDateRange));
                }
            }
        }

        public AvailableDatesViewModel(Accommodation accommodation, User guest, DateTime startDate, DateTime endDate, int days, GuestMainWindow guestMainWindow)
        {
            Accommodation = accommodation;
            Guest = guest;
            StartDate = startDate;
            EndDate = endDate;
            Days = days;
            GuestMainWindow = guestMainWindow;

            var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            ReservationService = new AccommodationReservationService(accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());

            AvailableDates = new ObservableCollection<DateRangeViewModel>();
            GenerateDateRanges();

            ReserveCommand = new RelayCommand(ReserveAccommodation, CanReserve);
        }

        private void GenerateDateRanges()
        {
            var accommodationsReserved = ReservationService.GetByAccommodationId(Accommodation.AccommodationId);
            var dateRanges = ReservationService.GenerateDateRanges(StartDate, EndDate, Days, accommodationsReserved);
            if (dateRanges.Count == 0)
            {
                DateTime yearBeginning = new DateTime(DateTime.Today.Year, 1, 1);
                DateTime yearEnding = new DateTime(DateTime.Today.Year, 12, 31);
                dateRanges = ReservationService.GenerateDateRanges(yearBeginning, yearEnding, Days, accommodationsReserved);
            }

            foreach (var dateRange in dateRanges)
            {
                AvailableDates.Add(new DateRangeViewModel($"{dateRange.Item1:dd.MM.yyyy} - {dateRange.Item2:dd.MM.yyyy}"));
            }
        }

        public void SelectDate(string selectedDateRange)
        {
            foreach (var dateRange in AvailableDates)
            {
                dateRange.IsSelected = dateRange.DateRange == selectedDateRange;
            }
            SelectedDateRange = selectedDateRange;
        }

        private bool CanReserve(object parameter)
        {
            return !string.IsNullOrEmpty(SelectedDateRange);
        }

        private void ReserveAccommodation(object parameter)
        {
            if (!string.IsNullOrEmpty(SelectedDateRange))
            {
                MessageBox.Show($"You have selected dates: {SelectedDateRange}. Proceeding with reservation.");
                GuestMainWindow.ReservationConfirmationOpener(Accommodation, Guest.Id, SelectedDateRange, Days, Accommodation.MaxGuests);
            }
        }
    }
}
