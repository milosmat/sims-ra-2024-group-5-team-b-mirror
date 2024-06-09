using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Commands;
using System.Windows.Controls;
using System.ComponentModel;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class TourAttendanceOverviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TourGuest> NotPresentTourists { get; set; }
        private TourGuest _selectedTourist;
        public TourGuest SelectedTourist
        {
            get => _selectedTourist;
            set
            {
                if (_selectedTourist != value)
                {
                    _selectedTourist = value;
                    OnPropertyChanged(nameof(SelectedTourist));
                    ((RelayCommand)MarkAsPresentCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private readonly TourGuestService _tourGuestService;
        private int _checkpointId;

        BookingApp.WPF.View.Guide.TourAttendanceOverview _window;
        public ICommand MarkAsPresentCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand FocusCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TourAttendanceOverviewViewModel(int checkpointId, ObservableCollection<TourGuest> notPresentTourists, BookingApp.WPF.View.Guide.TourAttendanceOverview window)
        {
            _checkpointId = checkpointId;
            _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            NotPresentTourists = notPresentTourists;
            MarkAsPresentCommand = new RelayCommand(_ => MarkAsPresent(), _ => CanMarkAsPresent());
            CloseCommand = new RelayCommand(_ => CloseWindow());
            FocusCommand = new RelayCommand(FocusElement);
            _window = window;
        }

        private bool CanMarkAsPresent()
        {
            return SelectedTourist != null;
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

        public void MarkAsPresent()
        {
            if (SelectedTourist != null)
            {
                SelectedTourist.CheckpointId = _checkpointId;
                _tourGuestService.Update(SelectedTourist);
                NotPresentTourists.Remove(SelectedTourist);
            }
        }
    }
}
