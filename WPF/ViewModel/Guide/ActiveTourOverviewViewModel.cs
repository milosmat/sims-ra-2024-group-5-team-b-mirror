using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.WPF.View.Guide;
using BookingApp.Commands;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using System.ComponentModel;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class ActiveTourOverviewViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedCheckpoint))
            {
                ((RelayCommand)MarkAsVisitedCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Checkpoint> NotVisitedCheckpoints { get; set; }
        public ObservableCollection<Checkpoint> VisitedCheckpoints { get; set; }
        public ObservableCollection<TourGuest> NotPresentTourists { get; set; }

        private Checkpoint _selectedCheckpoint;
        public Checkpoint SelectedCheckpoint
        {
            get => _selectedCheckpoint;
            set
            {
                if (_selectedCheckpoint != value)
                {
                    _selectedCheckpoint = value;
                    OnPropertyChanged(nameof(SelectedCheckpoint));
                }
            }
        }

        private int _tourInstaceId;

        private TourInstanceService _tourInstanceService;
        private TourGuestService _tourGuestService;
        private CheckpointService _checkpointService;

        private readonly ActiveTourOverview _window;
        private readonly TabControl _tabControl;

        public ICommand EndCommand { get; }
        public ICommand MarkAsVisitedCommand { get; }
        public ICommand SwitchTabCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand FocusCurrentGridCommand { get; }


        public ActiveTourOverviewViewModel(int tourId, int tourInstanceId, ActiveTourOverview window)
        {
            _tourInstaceId = tourInstanceId;
            InitializeServices();
            LoadData(tourId);
            ShowTourAttendanceOverview();
            _window = window;
            _tabControl = ((ActiveTourOverview)window).MainTabControl;

            EndCommand = new RelayCommand(_ => EndTour());
            MarkAsVisitedCommand = new RelayCommand(_ => MarkAsVisited(), _ => CanMarkAsVisited());
            SwitchTabCommand = new RelayCommand(SwitchTab);
            CloseCommand = new RelayCommand(_ => CloseWindow());
            FocusCurrentGridCommand = new RelayCommand(FocusCurrentGrid);
        }

        private void FocusCurrentGrid(object obj)
        {
            var selectedTab = _tabControl.SelectedItem as TabItem;
            if (selectedTab != null)
            {
                DataGrid dataGrid = null;

                if (selectedTab.Header.ToString() == "Visited Checkpoints (Alt + V)")
                {
                    dataGrid = _window.FindName("VisitedCheckpointsDataGrid") as DataGrid;
                }
                else if (selectedTab.Header.ToString() == "Not Visited Checkpoints (Alt + N)")
                {
                    dataGrid = _window.FindName("NotVisitedCheckpointsDataGrid") as DataGrid;
                }

                if (dataGrid != null && dataGrid.Items.Count > 0)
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

        private void SwitchTab(object parameter)
        {
            if (parameter is string tabIndex && int.TryParse(tabIndex, out int index))
            {
                _tabControl.SelectedIndex = index;
            }
        }

        private void CloseWindow()
        {
            _window.Close();
        }

        private void LoadData(int tourId)
        {
            var checkpoints = _checkpointService.InitializeCheckpoints(tourId, _tourInstaceId);
            NotVisitedCheckpoints = checkpoints.NotVisited;
            VisitedCheckpoints = checkpoints.Visited;

            NotPresentTourists = _tourGuestService.InitializeTourGuests(_tourInstaceId);
        }

        private void ShowTourAttendanceOverview()
        {
            var firstCheckpointId = VisitedCheckpoints.First().Id;
            TourAttendanceOverview tourAttendanceOverview = new TourAttendanceOverview(firstCheckpointId, NotPresentTourists);
            tourAttendanceOverview.ShowDialog();
        }

        public void MarkAsVisited()
        {
            if (SelectedCheckpoint != null)
            {
                string currentCheckpointName = SelectedCheckpoint.Name;
                TourAttendanceOverview tourAttendanceOverview = new TourAttendanceOverview(SelectedCheckpoint.Id, NotPresentTourists);
                tourAttendanceOverview.ShowDialog();

                VisitedCheckpoints.Add(SelectedCheckpoint);
                NotVisitedCheckpoints.Remove(SelectedCheckpoint);

                if(SelectedCheckpoint != null)
                    _tourInstanceService.UpdateCheckpoint(_tourInstaceId, SelectedCheckpoint.ToString());

                if (NotVisitedCheckpoints.Count() == 0)
                {
                    _tourInstanceService.FinishTour(_tourInstaceId);
                }
            }
        }

        public void EndTour()
        {
            _tourInstanceService.FinishTour(_tourInstaceId);
            _window.Close();
        }

        private bool CanMarkAsVisited()
        {
            return SelectedCheckpoint != null;
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _checkpointService = new CheckpointService(Injector.CreateInstance<ICheckpointRepository>(), _tourInstanceService);
        }
    }
}
