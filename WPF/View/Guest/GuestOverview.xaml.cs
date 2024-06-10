using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using MaterialDesignThemes.Wpf;
using Syncfusion.Windows.Shared;

namespace BookingApp.WPF.View.Guest
{
    public partial class GuestOverview : Page, INotifyPropertyChanged
    {
        private AccommodationReservationRepository _accommodationReservationRepository = new AccommodationReservationRepository();
        private ReservationModificationRequestRepository _reservationModificationRequestRepository = new ReservationModificationRequestRepository();
        public static ObservableCollection<Accommodation> Accommodations { get; set; }
        public List<Location> Locations { get; set; }

        private Location _selectedLocation;
        public Location SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                if (_selectedLocation != value)
                {
                    _selectedLocation = value;
                    OnPropertyChanged(nameof(SelectedLocation));
                    OnPropertyChanged(nameof(SelectedLocationDisplayName));
                    Debug.WriteLine($"SelectedLocation changed to: {_selectedLocation?.DisplayName}");
                }
            }
        }

        // Novo svojstvo koje vraća DisplayName odabrane lokacije
        public string SelectedLocationDisplayName => _selectedLocation?.DisplayName;
        public User LoggedInGuest { get; set; }
        public ICommand ToggleTypeCommand { get; set; }
        public List<string> selectedTypes { get; set; } = new List<string>();
        private readonly AccommodationRepository _accommodationRepository;
        private readonly LocationRepository _locationRepository;
        public GuestMainWindow _guestMainWindow;
        public ICommand ReserveCommand { get; set; }

        private SingleImagePathConverter _imagePathConverter;
        private ISnackbarMessageQueue _messageQueue;
        private string _nameText;
        public string NameText
        {
            get { return _nameText; }
            set
            {
                _nameText = value;
                ValidateNameText();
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
                ValidateGuestsText();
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
                ValidateDaysText();
                OnPropertyChanged(nameof(DaysText));
            }
        }

        private string _nameTextError;
        public string NameTextError
        {
            get { return _nameTextError; }
            set
            {
                _nameTextError = value;
                OnPropertyChanged(nameof(NameTextError));
            }
        }

        private string _guestsTextError;
        public string GuestsTextError
        {
            get { return _guestsTextError; }
            set
            {
                _guestsTextError = value;
                OnPropertyChanged(nameof(GuestsTextError));
            }
        }

        private string _daysTextError;
        public string DaysTextError
        {
            get { return _daysTextError; }
            set
            {
                _daysTextError = value;
                OnPropertyChanged(nameof(DaysTextError));
            }
        }

        public GuestOverview(User guest, GuestMainWindow guestMainWindow, ISnackbarMessageQueue messageQueue)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInGuest = guest;
            _accommodationRepository = new AccommodationRepository();
            Accommodations = new ObservableCollection<Accommodation>(_accommodationRepository.GetAll());
            _locationRepository = new LocationRepository();
            Locations = _locationRepository.GetAll();
            ButtonSearch.Click += ButtonSearch_Click;
            ToggleTypeCommand = new DelegateCommand<string>(ToggleType);
            GuestsTextBox.Text = "0";
            DaysTextBox.Text = "0";
            ReserveCommand = new RelayCommand(param => ReserveAccommodation(param as Accommodation));
            _messageQueue = messageQueue;
            CheckReservationModificationRequests();
            _guestMainWindow = guestMainWindow;

            _imagePathConverter = new SingleImagePathConverter(); // Inicijalizacija konvertera
            
        }

        private void CheckReservationModificationRequests()
        {
            var userReservations = _accommodationReservationRepository.GetByUser(LoggedInGuest);
            var flag = false;
            foreach (var reservation in userReservations)
            {
                var modificationRequest = _reservationModificationRequestRepository.GetByReservationId(reservation.Id);

                if (modificationRequest != null && modificationRequest.Status != ReservationModificationRequest.RequestStatus.PENDING)
                {
                    flag = true;
                }
            }
            if (flag)
            {
                _messageQueue.Enqueue("Status of your reservation has been changed!");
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
            if (!ValidateFields())
            {
                return;
            }

            string name = NameText.Trim();
            int locationId = -15;
            foreach (var loc in Locations)
            {
                if (loc.ToString().Equals(SelectedLocationDisplayName))
                {
                    locationId = loc.Id;
                }
            }
            int guests = string.IsNullOrEmpty(GuestsText) ? 0 : Convert.ToInt32(GuestsText);
            int days = string.IsNullOrEmpty(DaysText) ? 0 : Convert.ToInt32(DaysText);
            List<Accommodation> filteredAccommodations = new List<Accommodation>();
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

        private void ValidateNameText()
        {
            if (!string.IsNullOrWhiteSpace(NameText) && Regex.IsMatch(NameText, @"^\d+$"))
            {
                NameTextError = "Naziv ne sme sadržati brojeve.";
            }
            else
            {
                NameTextError = null;
            }
        }

        private void ValidateGuestsText()
        {
            if (!string.IsNullOrWhiteSpace(GuestsText) && !int.TryParse(GuestsText, out _))
            {
                GuestsTextError = "Broj gostiju mora biti broj.";
            }
            else
            {
                GuestsTextError = null;
            }
        }

        private void ValidateDaysText()
        {
            if (!string.IsNullOrWhiteSpace(DaysText) && !int.TryParse(DaysText, out _))
            {
                DaysTextError = "Broj dana mora biti broj.";
            }
            else
            {
                DaysTextError = null;
            }
        }

        private bool ValidateFields()
        {
            ValidateNameText();
            ValidateGuestsText();
            ValidateDaysText();

            return string.IsNullOrWhiteSpace(NameTextError) && string.IsNullOrWhiteSpace(GuestsTextError) && string.IsNullOrWhiteSpace(DaysTextError);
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
