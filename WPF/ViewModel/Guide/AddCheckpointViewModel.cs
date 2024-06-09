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
using System.Linq;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class AddCheckpointViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(CheckpointName))
            {
                ((RelayCommand)AddCommand).RaiseCanExecuteChanged();
            }
        }

        private List<Checkpoint> _checkpoints;
        public ObservableCollection<Checkpoint> Checkpoints { get; set; }
        private int _tourId;
        private readonly AddCheckpoint _window;

        public Checkpoint SelectedCheckpoint { get; set; }
        public ICommand ConfirmCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand FocusElementCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand FocusCommand { get; }

        public AddCheckpointViewModel(List<Checkpoint> checkpoints, int tourId, AddCheckpoint window)
        {
            _checkpoints = checkpoints;
            Checkpoints = new ObservableCollection<Checkpoint>(checkpoints);
            _tourId = tourId;
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => AddCheckpoint(), _ => CanAddCheckpoint());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => CloseWindow());
            RemoveCommand = new RelayCommand(_ => Remove());
            FocusCommand = new RelayCommand(FocusElement);
        }

        private void Remove()
        {
            if (SelectedCheckpoint != null)
            {
                Checkpoints.Remove(SelectedCheckpoint);
                _checkpoints.Clear();
                foreach (var cp in Checkpoints)
                {
                    _checkpoints.Add(cp);
                }
            }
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
                CheckpointName = string.Empty; // Reset the input field
            }
        }

        private bool CanAddCheckpoint()
        {
            return !string.IsNullOrEmpty(CheckpointName);
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string result = null;
                switch (columnName)
                {
                    case nameof(CheckpointName):
                        if (string.IsNullOrWhiteSpace(CheckpointName))
                            result = "Checkpoint name is required.";
                        break;
                }
                return result;
            }
        }
    }
}
