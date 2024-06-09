using BookingApp.Application.UseCases;
using BookingApp.DTO;
using System;
using System.Collections.Generic;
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
    internal class AllToursOverviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TourDTO> AllTours { get; set; }
        public ObservableCollection<Checkpoint> SelectedTourCheckpoints { get; set; }

        private TourService _tourService;
        private CheckpointService _checkpointService;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedTour))
            {
                ((RelayCommand)CancelTourCommand).RaiseCanExecuteChanged();
                ((RelayCommand)AdvancedStatisticsCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ShowReviewsCommand).RaiseCanExecuteChanged();
            }
        }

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

        public ICommand CancelTourCommand { get; }
        public ICommand AdvancedStatisticsCommand { get; }
        public ICommand ShowReviewsCommand { get; }
        public ICommand FocusCommand { get; }

        private readonly AllToursOverview page;

        private int userId { get; set; }

        public AllToursOverviewViewModel(AllToursOverview page, int userId)
        {
            InitializeServices();
            this.page = page;
            this.userId = userId;

            AllTours = new ObservableCollection<TourDTO>();
            SelectedTourCheckpoints = new ObservableCollection<Checkpoint>();

            CancelTourCommand = new RelayCommand(_ => CancelTour(), _ => CanExecuteCommand());
            AdvancedStatisticsCommand = new RelayCommand(_ => AdvancedStatistics(), _ => CanExecuteCommand());
            ShowReviewsCommand = new RelayCommand(_ => ShowReviews(), _ => CanExecuteCommand());
            FocusCommand = new RelayCommand(FocusElement);

            LoadTours();
        }

        private bool CanExecuteCommand()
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

        private void CancelTour()
        {
            CancelTour cancelTourWindow = new CancelTour(SelectedTour.Id);
            cancelTourWindow.Show();
        }

        private void AdvancedStatistics()
        {
            AdvancedStatistics advancedStatisticsWindow = new AdvancedStatistics(SelectedTour);
            advancedStatisticsWindow.Show();
        }

        private void ShowReviews()
        {
            ShowReviews showReviewsWindow = new ShowReviews(SelectedTour);
            showReviewsWindow.Show();
        }

        private void LoadTours()
        {
            var tours = _tourService.GetAll();

            foreach (var tour in tours)
            {
                if (tour.GuideId == userId)
                {
                    TourDTO tourDTO = new TourDTO(tour);
                    AllTours.Add(tourDTO);
                }
            }
        }

        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            var _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _checkpointService = new CheckpointService(Injector.CreateInstance<ICheckpointRepository>(), _tourInstanceService);
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _tourInstanceService);
        }
    }
}
