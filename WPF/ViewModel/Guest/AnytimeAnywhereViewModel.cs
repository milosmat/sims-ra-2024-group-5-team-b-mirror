using BookingApp.Application;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.WPF.View.Guest;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    internal class AnytimeAnywhereViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _numberOfPeople;
        public int NumberOfPeople
        {
            get { return _numberOfPeople; }
            set
            {
                if (_numberOfPeople != value)
                {
                    _numberOfPeople = value;
                    OnPropertyChanged(nameof(NumberOfPeople));
                }
            }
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
                    OnPropertyChanged(nameof(StartDate));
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
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        private int _duration;
        public int Duration
        {
            get { return _duration; }
            set
            {
                if (_duration != value)
                {
                    _duration = value;
                    OnPropertyChanged(nameof(Duration));
                }
            }
        }

        private readonly User _loggedGuest;
        private readonly GuestMainWindow _guestMainWindow;

        public AnytimeAnywhereViewModel(User guest, GuestMainWindow guestMainWindow)
        {
            _loggedGuest = guest;
            _guestMainWindow = guestMainWindow;

            SearchCommand = new RelayCommand(_ => Search());
        }

        public ICommand SearchCommand { get; }

        public void Search()
        {
            DateTime yearStart = new DateTime(DateTime.Today.Year, 1, 1);
            DateTime yearEnd = new DateTime(DateTime.Today.Year, 12, 31);

            if (!_startDate.HasValue || !_endDate.HasValue)
            {
                _guestMainWindow.AvailableAccommodationsOpener(_numberOfPeople, yearStart, yearEnd, _duration, _loggedGuest, _guestMainWindow);
            }
            else
            {
                _guestMainWindow.AvailableAccommodationsOpener(_numberOfPeople, _startDate.Value, _endDate.Value, _duration, _loggedGuest, _guestMainWindow);
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
