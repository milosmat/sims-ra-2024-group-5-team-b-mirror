using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Commands;
using System.Windows;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class SuperGuestOverviewViewModel : INotifyPropertyChanged
    {
        private SuperGuestService _superGuestService;
        private UserService _userService;
        private AccommodationReservationService _reservationService;
        private GuestRatingService _ratingService;
        private User _loggedInGuest;

        public ObservableCollection<SuperGuest> SuperGuests { get; set; }
        public User LoggedInGuest
        {
            get { return _loggedInGuest; }
            set
            {
                _loggedInGuest = value;
                OnPropertyChanged();
            }
        }

        private int _remainingReservations;
        public int RemainingReservations
        {
            get { return _remainingReservations; }
            set
            {
                _remainingReservations = value;
                OnPropertyChanged();
            }
        }

        private int _bonusPoints;
        public int BonusPoints
        {
            get { return _bonusPoints; }
            set
            {
                _bonusPoints = value;
                OnPropertyChanged();
            }
        }

        private DateTime _expirationDate;
        public DateTime ExpirationDate
        {
            get { return _expirationDate; }
            set
            {
                _expirationDate = value;
                OnPropertyChanged();
            }
        }

        private double _averageRating;
        public double AverageRating
        {
            get { return _averageRating; }
            set
            {
                _averageRating = value;
                OnPropertyChanged();
            }
        }

        private int _totalReservations;
        public int TotalReservations
        {
            get { return _totalReservations; }
            set
            {
                _totalReservations = value;
                OnPropertyChanged();
            }
        }

        public ICommand DownloadReportCommand { get; }

        public SeriesCollection SuperGuestCountSeries { get; set; }
        public SeriesCollection YearlyReservationsSeries { get; set; }
        public SeriesCollection YearlyReservationsLineSeries { get; set; }
        public string[] MonthLabels { get; set; }
        public string[] YearLabels { get; set; }

        public SuperGuestOverviewViewModel(User loggedInGuest)
        {
            InitializeServices();
            LoggedInGuest = loggedInGuest;
            LoadSuperGuestData();
            DownloadReportCommand = new RelayCommand(DownloadReport);
        }

        private void InitializeServices()
        {
            var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _reservationService = new AccommodationReservationService(accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            _superGuestService = new SuperGuestService(Injector.CreateInstance<ISuperGuestRepository>(), _reservationService);
            _userService = new UserService(Injector.CreateInstance<IUserRepository>());
            _ratingService = new GuestRatingService(Injector.CreateInstance<IGuestRatingRepository>(), _reservationService, accommodationService);
        }

        private void LoadSuperGuestData()
        {
            SuperGuests = new ObservableCollection<SuperGuest>(_superGuestService.GetAll());
            var superGuest = _superGuestService.GetByGuestId(LoggedInGuest.Id);
            if (superGuest != null)
            {
                RemainingReservations = CalculateRemainingReservations(superGuest);
                BonusPoints = superGuest.BonusPoints;
                ExpirationDate = superGuest.EndDate;
                AverageRating = CalculateAverageRating(superGuest);
                TotalReservations = CalculateTotalReservations(superGuest);
                LoadChartData();
                LoadYearlyReservationsLineData();
            }
        }

        private int CalculateRemainingReservations(SuperGuest superGuest)
        {
            var reservationsSinceSuperGuest = _reservationService.GetByUser(LoggedInGuest)
                .Where(r => r.StartDate >= superGuest.StartDate).Count();
            int remaining = 10 - reservationsSinceSuperGuest;
            return remaining > 0 ? remaining : 0;
        }

        private double CalculateAverageRating(SuperGuest superGuest)
        {
            var ratings = _ratingService.LoadRatings(LoggedInGuest);
            if (ratings.Count == 0) return 0; // ili neki default vrednost

            double totalRating = 0;
            foreach (var rating in ratings)
            {
                totalRating += rating.Cleanliness + rating.RulesRespect;
            }

            // Prosečna ocena pre normalizacije (opseg može biti 2 do 10 jer sabiramo dva broja iz opsega 1-5)
            double rawAverageRating = totalRating / ratings.Count;

            // Normalizacija prosečne ocene tako da bude u opsegu od 1 do 5
            double normalizedAverageRating = ((rawAverageRating - 2) / 8) * 4 + 1;

            return normalizedAverageRating;
        }

        private int CalculateTotalReservations(SuperGuest superGuest)
        {
            DateTime yearStart = new DateTime(DateTime.Today.Year, 1, 1);
            DateTime yearEnd = new DateTime(DateTime.Today.Year, 12, 31);
            return _reservationService.GetByUser(LoggedInGuest)
                .Where(r => r.StartDate >= yearStart && r.StartDate <= yearEnd).Count();
        }

        private void LoadChartData()
        {
            var totalGuests = _userService.GetAll().Where(u => u.Role == Role.GUEST).Count();
            var superGuests = _superGuestService.GetAll().Count;

            SuperGuestCountSeries = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Super Guests",
                    Values = new ChartValues<int> { superGuests },
                    DataLabels = true
                },
                new PieSeries
                {
                    Title = "Regular Guests",
                    Values = new ChartValues<int> { totalGuests - superGuests },
                    DataLabels = true
                }
            };

            var monthlyReservations = _reservationService.GetByUser(LoggedInGuest)
                .Where(r => r.StartDate.Year == DateTime.Today.Year)
                .GroupBy(r => r.StartDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Month, x => x.Count);

            // Ensure that all months are represented
            MonthLabels = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Avg", "Sep", "Okt", "Nov", "Dec" };

            YearlyReservationsSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Reservations",
                    Values = new ChartValues<int>(
                        MonthLabels.Select((month, index) =>
                            monthlyReservations.ContainsKey(index + 1) ? monthlyReservations[index + 1] : 0)
                    ),
                    DataLabels = true
                }
            };
        }

        private void LoadYearlyReservationsLineData()
        {
            var yearlyReservations = _reservationService.GetByUser(LoggedInGuest)
                .GroupBy(r => r.StartDate.Year)
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Year, x => x.Count);

            YearLabels = yearlyReservations.Keys.Select(y => y.ToString()).ToArray();

            YearlyReservationsLineSeries = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Yearly Reservations",
                    Values = new ChartValues<int>(yearlyReservations.Values),
                    DataLabels = true,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 10
                }
            };
        }

        private void DownloadReport(object obj)
        {
            // Implementacija preuzimanja izveštaja
            MessageBox.Show("Izveštaj o ocenama je preuzet.");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
