using BookingApp.Application.UseCases;
using BookingApp.DTO;
using System.Collections.ObjectModel;
using BookingApp.Domain.Model;
using System.ComponentModel;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using System.Windows.Input;
using BookingApp.Commands;
using BookingApp.WPF.View.Guide;
using System.Windows.Controls;
using System.Windows;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class TodayToursOverviewViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedTour))
            {
                ((RelayCommand)StartTourCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<TourDTO> TodayTours { get; set; }

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set
            {
                if (_selectedTour != value)
                {
                    _selectedTour = value;
                    OnPropertyChanged(nameof(SelectedTour));
                    LoadSelectedTourCheckpoints();
                }
            }
        }

        private ObservableCollection<Checkpoint> _selectedTourCheckpoints;
        public ObservableCollection<Checkpoint> SelectedTourCheckpoints
        {
            get => _selectedTourCheckpoints;
            set
            {
                if (_selectedTourCheckpoints != value)
                {
                    _selectedTourCheckpoints = value;
                    OnPropertyChanged(nameof(SelectedTourCheckpoints));
                }
            }
        }

        private void LoadSelectedTourCheckpoints()
        {
            if (SelectedTour != null)
            {
                SelectedTourCheckpoints.Clear();
                var checkpoints = _checkpointService.GetAllByTourId(SelectedTour.Id);
                foreach (var checkpoint in checkpoints)
                {
                    SelectedTourCheckpoints.Add(checkpoint);
                }
            }
        }

        private TourService _tourService;
        private TourInstanceService _tourInstanceService;
        private CheckpointService _checkpointService;

        private readonly TodayToursOverview page;

        public ICommand StartTourCommand { get; }
        public ICommand FocusCommand { get; }

        private int userId { get; set; }

        public TodayToursOverviewViewModel(TodayToursOverview page, int userId)
        {
            InitializeServices();
            this.userId = userId;
            TodayTours = new ObservableCollection<TourDTO>();
            SelectedTourCheckpoints = new ObservableCollection<Checkpoint>();
            LoadTodayTours();
            StartTourCommand = new RelayCommand(_ => StartTour(), _ => CanStartTour());
            FocusCommand = new RelayCommand(FocusElement);
            this.page = page;
        }

        private bool CanStartTour()
        {
            return SelectedTour != null;
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = page.FindName(elementName) as UIElement;
                if (element != null && element is DataGrid dataGrid)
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
            }
        }

        private void LoadTodayTours()
        {
            var todayTours = _tourService.LoadTodayTours();
            foreach (var tour in todayTours)
            {
                if (tour.GuideId == userId)
                    TodayTours.Add(new TourDTO(tour));
            }
        }

        public void StartTour()
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("Select tour first.");
            }
            else
            {
                var tourInstance = _tourInstanceService.GetCurrentTourInstance(SelectedTour.Id);

                if (tourInstance != null)
                {
                    var activeTourOverview = new ActiveTourOverview(SelectedTour.Id, tourInstance.Id);
                    activeTourOverview.ShowDialog();
                    UpdateTodayTours();
                }
            }
        }

        private void UpdateTodayTours()
        {
            TodayTours.Clear();
            LoadTodayTours();
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _checkpointService = new CheckpointService(Injector.CreateInstance<ICheckpointRepository>(), _tourInstanceService);
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _tourInstanceService);
        }
    }
}
