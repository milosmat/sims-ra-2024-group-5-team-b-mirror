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
    public class AddImageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Domain.Model.Image> Images { get; set; }
        private List<Domain.Model.Image> _images;
        private int _entityId;
        private int _userId;
        private ImageResourceType _imageResourceType;
        private ImageService _imageService;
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


        public AddImageViewModel(List<Domain.Model.Image> images, int entityId, ImageResourceType imageResourceType, int userId, BookingApp.WPF.View.Guide.AddImage window)
        {
            Images = new ObservableCollection<Domain.Model.Image>(images);
            _images = images;
            _entityId = entityId;
            _imageResourceType = imageResourceType;
            _userId = userId;
            _imageService = new ImageService(Injector.CreateInstance<IImageRepository>());
            _window = window;

            ConfirmCommand = new RelayCommand(_ => Close());
            AddCommand = new RelayCommand(_ => AddImage());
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

        public void AddImage()
        {
            if (!string.IsNullOrEmpty(Source))
            {
                Domain.Model.Image newImage = new Domain.Model.Image(_source, _entityId, _imageResourceType, _userId);
                Images.Add(newImage);
                _images.Add(newImage);
                if (_imageService.GetAll().Find(i => i.Path == newImage.Path)==null)
                {
                    _imageService.Save(newImage);
                }
            }
        }
    }
}
