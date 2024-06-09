using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.WPF.View.Guide;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingApp.Commands;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;

namespace BookingApp.WPF.ViewModel.Guide
{
    internal class ShowReviewsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedInstance))
            {
                ((RelayCommand)ShowReviewsCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<TourInstance> TourInstances { get; set; }
        private List<TourInstance> allTourInstances;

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
        ShowReviews _window;
        public ICommand ShowReviewsCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand FocusCommand { get; }

        public ShowReviewsViewModel(TourDTO tourDTO, ShowReviews window)
        {
            InitializeServices();
            allTourInstances = _tourInstanceService.GetAllByTourId(tourDTO.Id);
            TourInstances = new ObservableCollection<TourInstance>();

            foreach (var instance in allTourInstances)
            {
                if (instance.IsCompleted)
                    TourInstances.Add(instance);
            }
            ShowReviewsCommand = new RelayCommand(_ => ShowReviews(), _ => CanShowReviews());
            CloseCommand = new RelayCommand(_ => CloseWindow());
            FocusCommand = new RelayCommand(FocusElement);
            _window = window;
        }

        private bool CanShowReviews()
        {
            return SelectedInstance != null;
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

        public void ShowReviews()
        {
            Reviews reviewsWindow = new Reviews(SelectedInstance);
            reviewsWindow.Show();
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
        }
    }
}
