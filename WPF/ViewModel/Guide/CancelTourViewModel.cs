using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.Model.BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;
using System.Windows.Controls;
using System.ComponentModel;

namespace BookingApp.WPF.ViewModel.Guide
{
    internal class CancelTourViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedInstance))
            {
                ((RelayCommand)CancelTourCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<TourInstance> TourInstances { get; set; }

        private TourInstance _selectedInstance;
        public TourInstance SelectedInstance
        {
            get => _selectedInstance;
            set
            {
                if (_selectedInstance != value)
                {
                    _selectedInstance = value;
                    OnPropertyChanged(nameof(SelectedInstance));
                }
            }
        }

        private TourInstanceService _tourInstanceService;
        private TourReservationService _tourReservationService;
        private VoucherService _voucherService;

        public ICommand CancelTourCommand { get; }
        public ICommand FocusCommand { get; }
        public ICommand CloseCommand { get; }

        private readonly BookingApp.WPF.View.Guide.CancelTour _window;

        public CancelTourViewModel(int tourId, BookingApp.WPF.View.Guide.CancelTour window)
        {
            InitializeServices();
            TourInstances = new ObservableCollection<TourInstance>(_tourInstanceService.GetAllByTourId(tourId));
            CancelTourCommand = new RelayCommand(_ => CancelTour(), _ => CanCancelTour());
            CloseCommand = new RelayCommand(_ => CloseWindow());
            FocusCommand = new RelayCommand(FocusElement);
            _window = window;
        }

        private bool CanCancelTour()
        {
            return SelectedInstance != null && !SelectedInstance.IsCompleted;
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = _window.FindName(elementName) as UIElement;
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

        private void CloseWindow()
        {
            _window.Close();
        }

        public void CancelTour()
        {
            if (SelectedInstance == null || SelectedInstance.IsCompleted)
            {
                return;
            }

            if (IsCancellationAllowed())
            {
                _tourInstanceService.CancelTour(SelectedInstance, 1);
                MessageBox.Show("Successfully canceled!");
            }
            else
            {
                MessageBox.Show("You can cancel tour at least 48 hours before start time!");
            }
        }

        private bool IsCancellationAllowed()
        {
            return SelectedInstance.StartTime > DateTime.Now.AddHours(48);
        }

        private void InitializeServices()
        {
            _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
        }
    }
}
