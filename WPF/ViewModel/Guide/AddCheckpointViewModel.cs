using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Commands;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class AddCheckpointViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(CheckpointName) || propertyName == nameof(SelectedCheckpoint))
            {
                ((RelayCommand)AddCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RemoveCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Domain.Model.Checkpoint> Checkpoints { get; set; }
        private Domain.Model.Checkpoint _selectedCheckpoint;
        public Domain.Model.Checkpoint SelectedCheckpoint
        {
            get => _selectedCheckpoint;
            set
            {
                if (_selectedCheckpoint != value)
                {
                    _selectedCheckpoint = value;
                    OnPropertyChanged();
                }
            }
        }

        private List<Domain.Model.Checkpoint> _checkpoints;
        private int _tourId;
        private readonly BookingApp.WPF.View.Guide.AddCheckpoint _window;

        private string _checkpointName;
        public string CheckpointName
        {
            get => _checkpointName;
            set
            {
                if (value != _checkpointName)
                {
                    _checkpointName = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ConfirmCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand FocusElementCommand { get; }
        public ICommand CloseCommand { get; }

        public ICommand RemoveCommand { get; }
        public ICommand FocusCommand { get; }

        public AddCheckpointViewModel(List<Domain.Model.Checkpoint> checkpoints, int tourId, BookingApp.WPF.View.Guide.AddCheckpoint window)
        {
            Checkpoints = new ObservableCollection<Domain.Model.Checkpoint>(checkpoints);
            _checkpoints = checkpoints;
            _tourId = tourId;
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => AddCheckpoint(), _ => CanAddCheckpoint());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => Close());
            RemoveCommand = new RelayCommand(_ => Remove(), _ => CanRemove());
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

        private bool CanRemove()
        {
            return SelectedCheckpoint != null;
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

        public void AddCheckpoint()
        {
            if (!string.IsNullOrEmpty(CheckpointName))
            {
                Domain.Model.Checkpoint newCheckpoint = new Domain.Model.Checkpoint(_checkpointName, _tourId);
                Checkpoints.Add(newCheckpoint);
                _checkpoints.Add(newCheckpoint);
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
