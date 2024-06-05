using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.Commands;
using System.Windows.Controls;
using BookingApp.WPF.View.Guide;

namespace BookingApp.WPF.ViewModel.Guide
{
    internal class StatisticsViewModel : INotifyPropertyChanged
    {
        private TourService _tourService;
        private LanguageService _languageService;
        private LocationService _locationService;
        private TourInstanceService _tourInstanceService;
        private TourRequestSegmentService _tourRequestSegmentService;

        public ICommand SearchToursCommand { get; }
        public ICommand SearchRequestsCommand { get; }
        public ICommand FocusCommand { get; }
        public List<Location> Locations { get; set; }
        public List<Language> Languages { get; set; }

        private Dictionary<string, int> _yearlyOrMonthlyVisits;
        public Dictionary<string, int> YearlyOrMonthlyVisits
        {
            get => _yearlyOrMonthlyVisits;
            set
            {
                _yearlyOrMonthlyVisits = value;
                OnPropertyChanged("YearlyOrMonthlyVisits");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private TourDTO _mostVisitedTour;
        public TourDTO MostVisitedTour
        {
            get { return _mostVisitedTour; }
            set
            {
                if (_mostVisitedTour != value)
                {
                    _mostVisitedTour = value;
                    OnPropertyChanged(nameof(MostVisitedTour));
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
                    OnPropertyChanged("SelectedLocation");
                }
            }
        }

        private int _numberOfRequestsInSelectedYear;
        public int NumberOfRequestsInSelectedYear
        {
            get => _numberOfRequestsInSelectedYear;
            set
            {
                if(_numberOfRequestsInSelectedYear != value)
                {
                    _numberOfRequestsInSelectedYear = value;
                    OnPropertyChanged(nameof(NumberOfRequestsInSelectedYear));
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
                    OnPropertyChanged("SelectedLanguage");
                }
            }
        }
        public List<object> TourYears { get; set; }
        public object SelectedTourYear { get; set; }

        public List<object> RequestYears { get; set; }
        public object SelectedRequestYear { get; set; }

        private readonly Statistics page;

        public StatisticsViewModel(Statistics page)
        {
            InitializeServices();
            InitializeYears();

            this.page = page;

            SearchToursCommand = new RelayCommand(_ => SearchTours());
            SearchRequestsCommand = new RelayCommand(_ => SearchRequests());
            FocusCommand = new RelayCommand(FocusElement);

            Languages = _languageService.GetAll();
            Locations = _locationService.GetAll();
            SelectedTourYear = TourYears.FirstOrDefault(yr => yr.Equals("All time"));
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

        public void SearchTours()
        {
            Tour mostVisitedTour = _tourService.FindMostVisited(SelectedTourYear);
            MostVisitedTour = new TourDTO(mostVisitedTour);
        }

        public void SearchRequests()
        {
            if(SelectedRequestYear == null || SelectedRequestYear.Equals("AllTime"))
            {   
                var requestsPerYear = _tourRequestSegmentService.GetTotalRequestsPerYear(RequestYears, SelectedLanguage, SelectedLocation);
                YearlyOrMonthlyVisits = requestsPerYear;
            }
            else
            {
                var requestsPerYear = _tourRequestSegmentService.GetTotalRequestsPerMonth(int.Parse(SelectedRequestYear.ToString()), SelectedLanguage, SelectedLocation);
                YearlyOrMonthlyVisits = requestsPerYear.Item1;
                NumberOfRequestsInSelectedYear = requestsPerYear.Item2;
            }
        }

        public void InitializeYears()
        {
            TourYears = new List<object>();
            TourYears.Add("All time");
            for (int i = DateTime.Now.Year; i >= _tourInstanceService.GetEarliestYear(); i--)
            {
                TourYears.Add((i).ToString());
            }

            RequestYears = new List<object>();
            RequestYears.Add("AllTime");
            for (int i = DateTime.Now.Year; i >= _tourRequestSegmentService.GetEarliestYear(); i--)
            {
                RequestYears.Add((i).ToString());
            }
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _tourInstanceService);
            _languageService = new LanguageService(Injector.CreateInstance<ILanguageRepository>());
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());
            _tourRequestSegmentService = new TourRequestSegmentService(Injector.CreateInstance<ITourRequestSegmentRepository>());
        }
    }
}