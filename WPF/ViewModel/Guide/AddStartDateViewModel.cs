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
    public class AddStartDateViewModel : INotifyPropertyChanged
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
        }

        private List<TourInstance> _startDates;
        public ObservableCollection<TourInstance> StartDates { get; set; }
        private int _tourId;
        private int _capacity;
        private int _guideId;
        public DateTime? SelectedDate { get; set; }

        public ICommand ConfirmCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand FocusElementCommand { get; }
        public ICommand CloseCommand { get; }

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
            AddCommand = new RelayCommand(_ => Add());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => Close());

        }
        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = _window.FindName(elementName) as UIElement;
                if (element != null)
                {
                    FocusManager.SetFocusedElement(_window, element);
                    Keyboard.Focus(element);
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
            }
           
        }
    }
}
