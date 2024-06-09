using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using Syncfusion.Windows.Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using BookingApp.Commands;
namespace BookingApp.WPF.View.Guest
{
    public partial class GuestOverview : Page, INotifyPropertyChanged
    {
        private AccommodationReservationRepository _accommodationReservationRepository = new AccommodationReservationRepository();
        private ReservationModificationRequestRepository _reservationModificationRequestRepository = new ReservationModificationRequestRepository();
        public static ObservableCollection<Accommodation> Accommodations { get; set; }
        public List<Location> locations { get; set; }
        public string SelectedLocation { get; set; }
        public User LoggedInGuest { get; set; }
        public ICommand ToggleTypeCommand { get; set; }
        public List<string> selectedTypes { get; set; } = new List<string>();
        private readonly AccommodationRepository _accommodationRepository;
        private readonly LocationRepository _locationRepository;
        public GuestMainWindow _guestMainWindow;
        public ICommand ReserveCommand { get; set; }

        private string _nameText;
        public string NameText
        {
            get { return _nameText; }
            set
            {
                _nameText = value;
                OnPropertyChanged(nameof(NameText));
            }
        }

        private string _guestsText;
        public string GuestsText
        {
            get { return _guestsText; }
            set
            {
                _guestsText = value;
                OnPropertyChanged(nameof(GuestsText));
            }
        }

        private string _daysText;
        public string DaysText
        {
            get { return _daysText; }
            set
            {
                _daysText = value;
                OnPropertyChanged(nameof(DaysText));
            }
        }

        public GuestOverview(User guest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInGuest = guest;
            _accommodationRepository = new AccommodationRepository();
            Accommodations = new ObservableCollection<Accommodation>(_accommodationRepository.GetAll());
            _locationRepository = new LocationRepository();
            locations = _locationRepository.GetAll();
            ButtonSearch.Click += ButtonSearch_Click;
            ToggleTypeCommand = new DelegateCommand<string>(ToggleType);
            GuestsTextBox.Text = "0";
            DaysTextBox.Text = "0";
            ReserveCommand = new RelayCommand(param => ReserveAccommodation(param as Accommodation));
            CheckReservationModificationRequests();
            _guestMainWindow = guestMainWindow;
        }

        private void CheckReservationModificationRequests()
        {
            var userReservations = _accommodationReservationRepository.GetByUser(LoggedInGuest);

            foreach (var reservation in userReservations)
            {
                var modificationRequest = _reservationModificationRequestRepository.GetByReservationId(reservation.Id);

                if (modificationRequest != null && modificationRequest.Status != ReservationModificationRequest.RequestStatus.PENDING)
                {
                    string message = $"Status of your reservation has been changed!.";
                    MessageBox.Show(message, "Reservation Status Change", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void TypeToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (TypePopup.IsOpen)
            {
                TypePopup.IsOpen = false;
            }
            else
            {
                TypePopup.IsOpen = true;
            }
        }

        private void ToggleType(object parameter)
        {
            string type = parameter as string;
            if (selectedTypes.Contains(type))
                selectedTypes.Remove(type);
            else
                selectedTypes.Add(type);
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            string name = NameText;
            string locationString = SelectedLocation;
            int locationId = -1;
            int guests = string.IsNullOrEmpty(GuestsText) ? 0 : Convert.ToInt32(GuestsText);
            int days = string.IsNullOrEmpty(DaysText) ? 0 : Convert.ToInt32(DaysText);
            List<Accommodation> filteredAccommodations = new List<Accommodation>();

            foreach (var loc in locations)
            {
                if (loc.ToString().Equals(locationString))
                    locationId = loc.Id;
            }

            if (selectedTypes.Any())
            {
                foreach (var type in selectedTypes)
                {
                    var accommodationsOfType = Accommodations.Where(accommodation => FindAccommodation(accommodation, name, locationId, type, guests, days));
                    filteredAccommodations.AddRange(accommodationsOfType);
                }
            }
            else
            {
                var accommodations = Accommodations.Where(accommodation => FindAccommodation(accommodation, name, locationId, null, guests, days));
                filteredAccommodations.AddRange(accommodations);
            }

            ResultsPanel.ItemsSource = filteredAccommodations;
        }


        private bool FindAccommodation(Accommodation accommodation, string name, int locationId, string type, int guests, int days)
        {
            return (string.IsNullOrWhiteSpace(name) || accommodation.Name.ToLower().Contains(name.ToLower())) &&
                    (type == null || accommodation.Type.ToString().ToLower().Equals(type.ToLower())) &&
                    (guests <= 0 || accommodation.MaxGuests >= guests) &&
                    (days <= 0 || accommodation.MinReservations <= days) &&
                    (accommodation.LocationId == locationId || locationId == -1);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void CheckBox_LostFocus(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            string type = checkBox.Content.ToString();

            if (checkBox.IsChecked == true && !selectedTypes.Contains(type))
                selectedTypes.Add(type);
            else if (checkBox.IsChecked == false && selectedTypes.Contains(type))
                selectedTypes.Remove(type);
        }
        private void ReserveAccommodation(Accommodation selectedAccommodation)
        {
            if (selectedAccommodation != null)
            {
                _guestMainWindow.AccommodationReservationFormOpener(selectedAccommodation, LoggedInGuest);
            }
        }

    }
}
