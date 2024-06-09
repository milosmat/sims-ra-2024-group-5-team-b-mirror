using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Application.UseCases;
using GalaSoft.MvvmLight.Messaging;
using System.Windows;
using System.Linq;
using BookingApp.DTO.Factories;
using System.Windows.Input;
using BookingApp.Commands;
using System.Windows.Controls;
using System.Reflection;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class TourRequestsViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public ObservableCollection<TourRequestDTO> TourRequests { get; set; }

        private TourRequestDTO _selectedRequest;
        public string DateRange { get; set; }

        public ICommand FilterCommand { get; }
        public ICommand AcceptCommand { get; }
        public ICommand FocusCommand { get; }

        public TourRequestDTO SelectedRequest
        {
            get { return _selectedRequest; }
            set
            {
                if (_selectedRequest != value)
                {
                    _selectedRequest = value;
                    OnPropertyChanged(nameof(SelectedRequest));
                    UpdateDateRange();
                }
            }
        }

        private int _capacity;
        public int Capacity
        {
            get { return _capacity; }
            set
            {
                if (_capacity != value)
                {
                    _capacity = value;
                    OnPropertyChanged(nameof(Capacity));
                }
            }
        }

        private void UpdateDateRange()
        {
            if (_selectedRequest != null)
            {
                DateRange = $"From {_selectedRequest.FromDate.ToString("dd.MM.yyyy")} to {_selectedRequest.ToDate.ToString("dd.MM.yyyy")}";
                OnPropertyChanged(nameof(DateRange));
                SelectedDate = SelectedRequest.FromDate;
            }
        }

        private DateTime _selectedFirstDate;
        private DateTime _selectedSecondDate;

        public DateTime SelectedFirstDate
        {
            get { return _selectedFirstDate; }
            set
            {
                if (_selectedFirstDate != value)
                {
                    _selectedFirstDate = value;
                    OnPropertyChanged(nameof(SelectedFirstDate));
                }
            }
        }

        public DateTime SelectedSecondDate
        {
            get { return _selectedSecondDate; }
            set
            {
                if (_selectedSecondDate != value)
                {
                    _selectedSecondDate = value;
                    OnPropertyChanged(nameof(SelectedSecondDate));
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

        private DateTime _selectedDate;
        public DateTime SelectedDate
        {
            get { return _selectedDate; }
            set
            {
                if (_selectedDate != value)
                {
                    _selectedDate = value;
                    OnPropertyChanged(nameof(SelectedDate));
                }
            }
        }

        public List<Location> Locations { get; set; }
        public List<Language> Languages { get; set; }

        private TourRequestService _tourRequestService;
        private TourRequestSegmentService _segmentService;
        private LocationService _locationService;
        private LanguageService _languageService;
        private TourRequestDTOFactory dtoFactory;
        private NotificationService _notificationService;

        private User user { get; set; }
        private readonly BookingApp.WPF.View.Guide.TourRequests page;

        public TourRequestsViewModel(User user, BookingApp.WPF.View.Guide.TourRequests page)
        {
            InitializeServices();
            this.user = user;
            Languages = _languageService.GetAll();
            Locations = _locationService.GetAll();
            TourRequests = new ObservableCollection<TourRequestDTO>();
            var _guestService = new PrivateTourGuestService(Injector.CreateInstance<IPrivateTourGuestRepository>());
            dtoFactory = new TourRequestDTOFactory(_locationService, _languageService, _guestService, _segmentService);
            this.page = page;

            SelectedFirstDate = DateTime.Now.Date;
            SelectedSecondDate = DateTime.Now.Date;

            FilterCommand = new RelayCommand(_ => Filter(), _ => CanFilter());
            AcceptCommand = new RelayCommand(_ => Accept(), _ => CanAccept());
            FocusCommand = new RelayCommand(FocusElement);

            LoadRequests();
        }

        private bool CanAccept()
        {
            return SelectedDate != default && SelectedRequest != null;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (FilterCommand != null && AcceptCommand != null)
            {
                if (propertyName == nameof(SelectedLocation) || propertyName == nameof(SelectedLanguage) || propertyName == nameof(SelectedFirstDate) || propertyName == nameof(SelectedSecondDate) || propertyName == nameof(Capacity) || propertyName == nameof(SelectedDate))
                {
                    ((RelayCommand)FilterCommand).RaiseCanExecuteChanged();
                    ((RelayCommand)AcceptCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = page.FindName(elementName) as UIElement;
                if (element != null)
                {
                    if (element is DataGrid dataGrid)
                    {
                        if (dataGrid.Items.Count > 0)
                        {
                            dataGrid.SelectedIndex = 0;
                            dataGrid.ScrollIntoView(dataGrid.SelectedItem);

                            System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                var firstRow = dataGrid.ItemContainerGenerator.ContainerFromIndex(0) as DataGridRow;
                                if (firstRow != null)
                                {
                                    var firstCell = dataGrid.Columns[0].GetCellContent(firstRow)?.Parent as DataGridCell;
                                    if (firstCell != null)
                                    {
                                        firstCell.Focus();
                                    }
                                }
                            }, System.Windows.Threading.DispatcherPriority.Input);
                        }
                    }
                    else
                    {
                        FocusManager.SetFocusedElement(page, element);
                        Keyboard.Focus(element);

                        if (element is ComboBox comboBox)
                        {
                            comboBox.IsDropDownOpen = true;
                        }
                        else if (element is DatePicker datePicker)
                        {
                            datePicker.IsDropDownOpen = true;
                            datePicker.LostFocus += DatePicker_LostFocus;
                        }
                    }
                }
            }
        }

        private void DatePicker_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is DatePicker datePicker)
            {
                datePicker.IsDropDownOpen = false;
                datePicker.LostFocus -= DatePicker_LostFocus;
            }
        }

        public void LoadRequests()
        {
            List<TourRequestSegment> tourRequestSegments = _segmentService.GetAvailableRequestsForGuide(user);
            TourRequests = new ObservableCollection<TourRequestDTO>(dtoFactory.GetRequestDTOs(tourRequestSegments));
        }

        public void InitializeServices()
        {
            _languageService = new LanguageService(Injector.CreateInstance<ILanguageRepository>());
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());
            _tourRequestService = new TourRequestService(Injector.CreateInstance<ITourRequestRepository>());
            _segmentService = new TourRequestSegmentService(Injector.CreateInstance<ITourRequestSegmentRepository>());
            _notificationService = new NotificationService(Injector.CreateInstance<INotificationRepository>());
        }

        public void Filter()
        {
            List<TourRequest> requests = _tourRequestService.GetAll();
            List<TourRequestDTO> tourRequestDTOs = dtoFactory.CreateSimpleTourDTOs(requests);

            var filteredRequests = tourRequestDTOs
                .Where(req =>
                    (SelectedLanguage == null || req.LanguageId == SelectedLanguage.Id) &&
                    (SelectedLocation == null || req.LocationId == SelectedLocation.Id) &&
                    (req.FromDate.Date >= SelectedFirstDate.Date && req.ToDate.Date <= SelectedSecondDate.Date) &&
                    req.Capacity <= Capacity
                ).ToList();
            TourRequests.Clear();
            foreach (var request in filteredRequests)
            {
                TourRequests.Add(request);
            }
        }

        public void Accept()
        {
            if (SelectedDate != null && SelectedRequest != null)
            {
                TourRequestSegment request = SelectedRequest.ToRequest();
                request.Id = SelectedRequest.Id;
                request.AcceptedDate = SelectedDate;
                _segmentService.MarkAsAccepted(request, user.Id);

                TourRequest tourRequest = _tourRequestService.GetById(request.TourRequestId);
                string text = "Prihvacen zahtev za turu na lokaciji " + SelectedRequest.Location + " datuma : " + SelectedDate.ToString();

                Notification notification = new Notification("Prihvacen zahtev", text, DateTime.Now, tourRequest.TouristId);
                _notificationService.Save(notification);

                var itemsToRemove = TourRequests.Where(r => request.TourRequestId == r.TourRequestId).ToList();
                foreach (var item in itemsToRemove)
                {
                    TourRequests.Remove(item);
                }

                MessageBox.Show("Successfuly accepted", "Notification");
            }
        }

        private bool CanFilter()
        {
            return SelectedLocation != null && SelectedLanguage != null && SelectedFirstDate != default && SelectedSecondDate != default && Capacity > 0;
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string result = null;
                switch (columnName)
                {
                    case nameof(SelectedLocation):
                        if (SelectedLocation == null)
                            result = "Location is required.";
                        break;
                    case nameof(SelectedLanguage):
                        if (SelectedLanguage == null)
                            result = "Language is required.";
                        break;
                    case nameof(SelectedFirstDate):
                        if (SelectedFirstDate == default)
                            result = "Start date is required.";
                        break;
                    case nameof(SelectedSecondDate):
                        if (SelectedSecondDate == default)
                            result = "End date is required.";
                        break;
                    case nameof(Capacity):
                        if (Capacity <= 0)
                            result = "Capacity must be a positive number.";
                        break;
                    case nameof(SelectedDate):
                        if (SelectedDate == default)
                            result = "Accepted date is required.";
                        break;
                }
                return result;
            }
        }
    }
}
