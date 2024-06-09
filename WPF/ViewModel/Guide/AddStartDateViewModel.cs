using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using BookingApp.Commands;
using System.Windows.Input;
using Syncfusion.Windows.Shared;
using BookingApp.WPF.View.Guide;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class AddStartDateViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private DateTime _selectedTime;
        public DateTime SelectedTime
        {
            get { return _selectedTime; }
            set
            {
                if (_selectedTime != value)
                {
                    _selectedTime = value;
                    OnPropertyChanged(nameof(SelectedTime));
                }
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(SelectedDate) || propertyName == nameof(SelectedTime))
            {
                ((RelayCommand)AddCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RemoveCommand).RaiseCanExecuteChanged();
            }
        }

        private List<TourInstance> _startDates;
        public ObservableCollection<TourInstance> StartDates { get; set; }
        private TourInstance _selectedStartDate;
        public TourInstance SelectedStartDate
        {
            get => _selectedStartDate;
            set
            {
                if (_selectedStartDate != value)
                {
                    _selectedStartDate = value;
                    OnPropertyChanged(nameof(SelectedStartDate));
                    ((RelayCommand)RemoveCommand).RaiseCanExecuteChanged();
                }
            }
        }
        private int _tourId;
        private int _capacity;
        private int _guideId;
        public DateTime? SelectedDate { get; set; }

        public ICommand ConfirmCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand FocusElementCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand FocusCommand { get; }

        private readonly AddStartDate _window;

        public AddStartDateViewModel(List<TourInstance> startDates, int tourId, int capacity, int guideId, AddStartDate window)
        {
            _startDates = startDates;
            _tourId = tourId;
            _guideId = guideId;
            _capacity = capacity;
            StartDates = new ObservableCollection<TourInstance>(startDates);
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => Add(), _ => CanAdd());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => Close());
            RemoveCommand = new RelayCommand(_ => Remove(), _ => CanRemove());
            FocusCommand = new RelayCommand(FocusElement);
        }

        private void Remove()
        {
            if (SelectedStartDate != null)
            {
                StartDates.Remove(SelectedStartDate);
                _startDates.Clear();
                foreach (var d in StartDates)
                {
                    _startDates.Add(d);
                }
            }
        }

        private bool CanRemove()
        {
            return SelectedStartDate != null;
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = _window.FindName(elementName) as UIElement;
                if (element != null)
                {
                    if (element is System.Windows.Controls.DataGrid dataGrid)
                    {
                        if (dataGrid.Items.Count > 0)
                        {
                            dataGrid.SelectedIndex = 0;
                            dataGrid.ScrollIntoView(dataGrid.SelectedItem);

                            System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                var firstRow = dataGrid.ItemContainerGenerator.ContainerFromIndex(0) as System.Windows.Controls.DataGridRow;
                                if (firstRow != null)
                                {
                                    var firstCell = dataGrid.Columns[0].GetCellContent(firstRow)?.Parent as System.Windows.Controls.DataGridCell;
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
                        FocusManager.SetFocusedElement(_window, element);
                        Keyboard.Focus(element);
                    }
                }
            }
        }

        private void Close()
        {
            _window.Close();
        }

        public void Add()
        {
            if (SelectedDate.HasValue && SelectedTime != null)
            {
                DateTime combinedDateTime = SelectedDate.Value.Date + SelectedTime.TimeOfDay;
                TourInstance newStartDate = new TourInstance(_tourId, _capacity, combinedDateTime, _guideId);

                _startDates.Add(newStartDate);
                StartDates.Add(newStartDate);
                SelectedDate = null; // Reset fields
                SelectedTime = DateTime.Now; // Reset fields
            }
        }

        private bool CanAdd()
        {
            return SelectedDate.HasValue && SelectedTime != null;
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string result = null;
                switch (columnName)
                {
                    case nameof(SelectedDate):
                        if (!SelectedDate.HasValue)
                            result = "Date is required.";
                        break;
                    case nameof(SelectedTime):
                        if (SelectedTime == default(DateTime))
                            result = "Time is required.";
                        break;
                }
                return result;
            }
        }
    }
}
