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
    public class AddImageViewModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(Source) || propertyName == nameof(SelectedImage))
            {
                ((RelayCommand)AddCommand).RaiseCanExecuteChanged();
                ((RelayCommand)RemoveCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Domain.Model.Image> Images { get; set; }
        private Domain.Model.Image _selectedImage;
        public Domain.Model.Image SelectedImage
        {
            get => _selectedImage;
            set
            {
                if (_selectedImage != value)
                {
                    _selectedImage = value;
                    OnPropertyChanged();
                }
            }
        }

        private List<Domain.Model.Image> _images;
        private int _entityId;
        private int _userId;
        private ImageResourceType _imageResourceType;
        private readonly BookingApp.WPF.View.Guide.AddImage _window;

        private string _source;
        public string Source
        {
            get => _source;
            set
            {
                if (value != _source)
                {
                    _source = value;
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

        public AddImageViewModel(List<Domain.Model.Image> images, int entityId, ImageResourceType imageResourceType, int userId, BookingApp.WPF.View.Guide.AddImage window)
        {
            Images = new ObservableCollection<Domain.Model.Image>(images);
            _images = images;
            _entityId = entityId;
            _imageResourceType = imageResourceType;
            _userId = userId;
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => AddImage(), _ => CanAddImage());
            FocusElementCommand = new RelayCommand(FocusElement);
            CloseCommand = new RelayCommand(_ => Close());
            RemoveCommand = new RelayCommand(_ => Remove(), _ => CanRemove());
            FocusCommand = new RelayCommand(FocusElement);

        }

        private void Remove()
        {
            if (SelectedImage != null)
            {
                Images.Remove(SelectedImage);
                _images.Clear();
                foreach (var im in Images)
                {
                    _images.Add(im);
                }
            }
        }

        private bool CanRemove()
        {
            return SelectedImage != null;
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

        public void AddImage()
        {
            if (!string.IsNullOrEmpty(Source))
            {
                Domain.Model.Image newImage = new Domain.Model.Image(_source, _entityId, _imageResourceType, _userId);
                Images.Add(newImage);
                _images.Add(newImage);
                Source = string.Empty; // Reset the input field
            }
        }

        private bool CanAddImage()
        {
            return !string.IsNullOrEmpty(Source);
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string result = null;
                switch (columnName)
                {
                    case nameof(Source):
                        if (string.IsNullOrWhiteSpace(Source))
                            result = "Image path is required.";
                        break;
                }
                return result;
            }
        }
    }
}
