using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Guide;
using BookingApp.Commands;
using System.Windows.Controls;


namespace BookingApp.WPF.ViewModel.Guide
{
    public class TodayToursOverviewViewModel
    {
        public ObservableCollection<Tour> TodayTours { get; set; }
        public Tour SelectedTour { get; set; }

        private  TourService _tourService;
        private TourInstanceService _tourInstanceService;

        private readonly TodayToursOverview page;

        public ICommand StartTourCommand { get; }
        public ICommand FocusCommand { get; }

        public TodayToursOverviewViewModel(TodayToursOverview page)
        {
            InitializeServices();
            LoadTodayTours();
            StartTourCommand = new RelayCommand(_ => StartTour());
            FocusCommand = new RelayCommand(FocusElement);
            this.page = page;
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
            TodayTours = new ObservableCollection<Tour>(_tourService.LoadTodayTours());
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
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _tourInstanceService);
        }
    }
}
