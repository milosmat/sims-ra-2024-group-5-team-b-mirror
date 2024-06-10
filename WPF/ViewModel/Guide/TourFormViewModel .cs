using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Repository;
using BookingApp.Commands;
using BookingApp.WPF.View.Guide;
using System.Diagnostics;
using System.Windows.Controls;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class TourFormViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        private TourService _tourService;
        private CheckpointService _checkpointService;
        private ImageService _imageService;
        private LocationService _locationService;
        private LanguageService _languageService;
        private TourInstanceService _tourInstanceService;
        private TourRequestSegmentService _tourRequestSegmentService;

        public ICommand SaveTourCommand { get; }
        public ICommand AddCheckpointsCommand { get; }
        public ICommand AddStartDateCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand FindBestCommand { get; }
        public ICommand FocusCommand { get; }

        public ICommand AddCheckpointsWithoutFocusCommand { get; }
        public ICommand AddStartDateWithoutFocusCommand { get; }

        public List<Location> Locations { get; set; }
        public List<Language> Languages { get; set; }
        public List<Domain.Model.Image> Images { get; set; }
        public List<TourInstance> TourStartDates { get; set; }
        public List<Checkpoint> Checkpoints { get; set; }

        private int _tourId;
        private User user;
        private readonly TourForm page;
        GuideMainWindow _mainWindow { get; set; }
        public TourFormViewModel(User user, TourForm page, GuideMainWindow _mainWindow)
        {
            InitializeServices();

            this.user = user;
            this.page = page;
            this._mainWindow = _mainWindow;

            _tourId = _tourService.NextId();
            Languages = _languageService.GetAll();
            Locations = _locationService.GetAll();
            Images = new List<Domain.Model.Image>();
            Checkpoints = new List<Checkpoint>();
            TourStartDates = new List<TourInstance>();

            CheckpointsError = "At least one checkpoint is required.";
            StartDatesError = "At least one start date is required.";

            SaveTourCommand = new RelayCommand(_ => SaveTour(), _ => CanSaveTour());
            AddCheckpointsCommand = new RelayCommand(_ => AddCheckpoints(false)); // Normal command
            AddCheckpointsWithoutFocusCommand = new RelayCommand(_ => AddCheckpoints(true)); // Demo command
            AddStartDateCommand = new RelayCommand(_ => AddStartDate(false));
            AddStartDateWithoutFocusCommand = new RelayCommand(_ => AddStartDate(true));
            AddImageCommand = new RelayCommand(_ => AddImage());
            FindBestCommand = new RelayCommand(_ => FindBest());
            FocusCommand = new RelayCommand(FocusElement);
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = page.FindName(elementName) as UIElement;
                if (element != null)
                {
                    FocusManager.SetFocusedElement(page, element);
                    Keyboard.Focus(element);

                    if (element is ComboBox comboBox)
                    {
                        comboBox.IsDropDownOpen = true;
                    }
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(TourName) || propertyName == nameof(Capacity) || propertyName == nameof(DurationHours) || propertyName == nameof(SelectedLanguage) || propertyName == nameof(SelectedLocation) || propertyName == nameof(Description))
            {
                ((RelayCommand)SaveTourCommand).RaiseCanExecuteChanged();
            }
        }

        private string _tourName;
        public string TourName
        {
            get => _tourName;
            set
            {
                if (_tourName != value)
                {
                    _tourName = value;
                    OnPropertyChanged();
                }
            }
        }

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
                }
            }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        private Language _selectedLanguage;
        public Language SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;
                    OnPropertyChanged(nameof(SelectedLanguage));
                }
            }
        }

        public int TourId => _tourId;

        private int _capacity;
        public int Capacity
        {
            get => _capacity;
            set
            {
                if (_capacity != value)
                {
                    _capacity = value;
                    OnPropertyChanged();
                }
            }
        }

        private float _durationHours;
        public float DurationHours
        {
            get => _durationHours;
            set
            {
                if (_durationHours != value)
                {
                    _durationHours = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _checkpointsError;
        public string CheckpointsError
        {
            get => _checkpointsError;
            set
            {
                _checkpointsError = value;
                OnPropertyChanged();
            }
        }

        private string _startDatesError;
        public string StartDatesError
        {
            get => _startDatesError;
            set
            {
                _startDatesError = value;
                OnPropertyChanged();
            }
        }

        private bool CanSaveTour()
        {
            return ValidateFields();
        }

        public bool ValidateFields()
        {
            return _capacity > 0 && !string.IsNullOrEmpty(_tourName) && _durationHours > 0 && _selectedLanguage != null &&
                   _selectedLocation != null && TourStartDates.Count > 0 && Checkpoints.Count > 0;
        }

        public void SaveTour()
        {
            if (ValidateFields())
            {
                Tour newTour = new Tour(_tourName, _description, _selectedLocation.Id, _selectedLanguage.Id, _capacity, _durationHours, user.Id);
                _tourService.Save(newTour);

                SaveImages();
                SaveCheckpoints();
                SaveStartDates();

                MessageBox.Show("Successfully added.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Not added.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void AddImage()
        {
            AddImage addImageWindow = new AddImage(Images, TourId, ImageResourceType.TOUR, -1);
            addImageWindow.ShowDialog();
        }

        public void AddStartDate(bool isDemo = false)
        {
            if (Capacity > 0)
            {
                AddStartDate addStartDateWindow = new AddStartDate(TourStartDates, TourId, Capacity, user.Id, isDemo);
                if(isDemo)
                    addStartDateWindow.Show();
                else
                addStartDateWindow.ShowDialog();
                if (TourStartDates.Count() != 0)
                    StartDatesError = "";
            }
            else
            {
                MessageBox.Show("Enter capacity", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveImages()
        {
            foreach (var image in Images)
            {
                _imageService.Save(image);
            }
        }

        private void AddCheckpoints(bool isDemo = false)
        {
            AddCheckpoint addCheckpointWindow = new AddCheckpoint(Checkpoints, TourId, isDemo, _mainWindow);
            if(isDemo)
                addCheckpointWindow.Show();
            else
            addCheckpointWindow.ShowDialog();
            if (Checkpoints.Count() != 0)
                CheckpointsError = "";
        }

        private void SaveCheckpoints()
        {
            foreach (var checkpoint in Checkpoints)
            {
                _checkpointService.Save(checkpoint);
            }
        }

        private void SaveStartDates()
        {
            foreach (var startDate in TourStartDates)
            {
                _tourInstanceService.Save(startDate);
            }
        }

        public void FindBest()
        {
            var best = _tourRequestSegmentService.FindBest();
            int languageId = best.Item1;
            int locationId = best.Item2;

            SelectedLanguage = Languages.FirstOrDefault(l => l.Id == languageId);
            SelectedLocation = Locations.FirstOrDefault(l => l.Id == locationId);
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _checkpointService = new CheckpointService(Injector.CreateInstance<ICheckpointRepository>(), _tourInstanceService);
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _tourInstanceService);
            _languageService = new LanguageService(Injector.CreateInstance<ILanguageRepository>());
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());
            _imageService = new ImageService(Injector.CreateInstance<IImageRepository>());
            _tourRequestSegmentService = new TourRequestSegmentService(Injector.CreateInstance<ITourRequestSegmentRepository>());
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string result = null;
                switch (columnName)
                {
                    case nameof(TourName):
                        if (string.IsNullOrWhiteSpace(TourName))
                            result = "Tour name is required.";
                        break;
                    case nameof(Capacity):
                        if (Capacity <= 0)
                            result = "Capacity must be a positive number.";
                        break;
                    case nameof(DurationHours):
                        if (DurationHours <= 0)
                            result = "Duration hours must be a positive number.";
                        break;
                    case nameof(SelectedLanguage):
                        if (SelectedLanguage == null)
                            result = "Language is required.";
                        break;
                    case nameof(SelectedLocation):
                        if (SelectedLocation == null)
                            result = "Location is required.";
                        break;
                    case nameof(TourStartDates):
                        if (TourStartDates.Count() == 0)
                            StartDatesError = "At least one start date is required.";
                        else
                            StartDatesError = "";
                        break;
                    case nameof(Checkpoints):
                        if (Checkpoints.Count() == 0)
                            CheckpointsError = "At least one checkpoint is required.";
                        else
                            CheckpointsError = "";
                        break;
                }
                return result;
            }
        }
    }
}
