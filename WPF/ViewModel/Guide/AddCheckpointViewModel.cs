using BookingApp.Domain.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Commands;
using System.Windows.Input;
using BookingApp.WPF.View.Guide;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class AddCheckpointViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private List<Checkpoint> _checkpoints;
        public ObservableCollection<Checkpoint> Checkpoints { get; set; }
        private int _tourId;
        private readonly AddCheckpoint _window;
        public ICommand ConfirmCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand FocusElementCommand { get; }
        public ICommand CloseCommand { get; }

        public AddCheckpointViewModel(List<Checkpoint> checkpoints, int tourId, AddCheckpoint window)
        {
            _checkpoints = checkpoints;
            Checkpoints = new ObservableCollection<Checkpoint>(checkpoints);
            _tourId = tourId;
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => AddCheckpoint());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => CloseWindow());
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
        private void CloseWindow()
        {
            _window.Close();
        }

        private void Close()
        {
            _window.Close();
        }

        private string _name;
        public string CheckpointName
        {
            get => _name;
            set
            {
                if (value != _name)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }
       
        public void AddCheckpoint()
        {
            if (!string.IsNullOrEmpty(CheckpointName))
            {
                Checkpoint newCheckpoint = new Checkpoint(_name, _tourId);
                _checkpoints.Add(newCheckpoint);
                Checkpoints.Add(newCheckpoint);
            }
            
        }
    }
}
