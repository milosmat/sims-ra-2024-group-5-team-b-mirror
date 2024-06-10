using BookingApp.Application;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.WPF.View.Guest;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class AnytimeAnywhereViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _numberOfPeopleString;
        public string NumberOfPeopleString
        {
            get { return _numberOfPeopleString; }
            set
            {
                if (_numberOfPeopleString != value)
                {
                    _numberOfPeopleString = value;
                    ValidateNumberOfPeople();
                    OnPropertyChanged(nameof(NumberOfPeopleString));
                }
            }
        }

        private string _durationString;
        public string DurationString
        {
            get { return _durationString; }
            set
            {
                if (_durationString != value)
                {
                    _durationString = value;
                    ValidateDuration();
                    OnPropertyChanged(nameof(DurationString));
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
                    ValidateDates();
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
                    ValidateDates();
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        private string _numberOfPeopleError;
        public string NumberOfPeopleError
        {
            get { return _numberOfPeopleError; }
            set
            {
                _numberOfPeopleError = value;
                OnPropertyChanged(nameof(NumberOfPeopleError));
            }
        }

        private string _durationError;
        public string DurationError
        {
            get { return _durationError; }
            set
            {
                _durationError = value;
                OnPropertyChanged(nameof(DurationError));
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

        private readonly User _loggedGuest;
        private readonly GuestMainWindow _guestMainWindow;

        public AnytimeAnywhereViewModel(User guest, GuestMainWindow guestMainWindow)
        {
            _loggedGuest = guest;
            _guestMainWindow = guestMainWindow;

            SearchCommand = new RelayCommand(_ => Search(), _ => CanSearch());
        }

        public ICommand SearchCommand { get; }

        private void ValidateNumberOfPeople()
        {
            if (string.IsNullOrWhiteSpace(NumberOfPeopleString))
            {
                NumberOfPeopleError = "Broj ljudi je obavezan.";
            }
            else if (!int.TryParse(NumberOfPeopleString, out int result))
            {
                NumberOfPeopleError = "Broj ljudi mora biti broj.";
            }
            else if (result <= 0)
            {
                NumberOfPeopleError = "Broj ljudi mora biti pozitivan broj.";
            }
            else
            {
                NumberOfPeopleError = null;
            }
        }

        private void ValidateDuration()
        {
            if (string.IsNullOrWhiteSpace(DurationString))
            {
                DurationError = "Trajanje je obavezno.";
            }
            else if (!int.TryParse(DurationString, out int result))
            {
                DurationError = "Trajanje mora biti broj.";
            }
            else if (result <= 0)
            {
                DurationError = "Trajanje mora biti pozitivan broj.";
            }
            else
            {
                DurationError = null;
            }
        }

        private void ValidateDates()
        {
            if (StartDate.HasValue && EndDate.HasValue)
            {
                if (StartDate.Value >= EndDate.Value)
                {
                    EndDateError = "Datum završetka mora biti posle datuma početka.";
                }
                else
                {
                    EndDateError = null;
                }
            }
            else
            {
                EndDateError = null;
            }

            if (StartDate.HasValue && EndDate.HasValue && StartDate.Value == EndDate.Value)
            {
                EndDateError = "Datum početka ne može biti isti kao datum završetka.";
            }
        }

        private bool CanSearch()
        {
            ValidateNumberOfPeople();
            ValidateDuration();
            ValidateDates();

            return string.IsNullOrWhiteSpace(NumberOfPeopleError) && string.IsNullOrWhiteSpace(DurationError) && string.IsNullOrWhiteSpace(StartDateError) && string.IsNullOrWhiteSpace(EndDateError);
        }

        public void Search()
        {
            if (!CanSearch())
            {
                return;
            }

            DateTime yearStart = new DateTime(DateTime.Today.Year, 1, 1);
            DateTime yearEnd = new DateTime(DateTime.Today.Year, 12, 31);

            _guestMainWindow.AvailableAccommodationsOpener(int.Parse(NumberOfPeopleString), _startDate ?? yearStart, _endDate ?? yearEnd, int.Parse(DurationString), _loggedGuest, _guestMainWindow);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
