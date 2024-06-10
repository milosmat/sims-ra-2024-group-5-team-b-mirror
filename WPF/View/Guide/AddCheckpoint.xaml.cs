using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.Model;
using BookingApp.WPF.View.Driver;
using BookingApp.WPF.ViewModel.Guide;

namespace BookingApp.WPF.View.Guide
{
    public partial class AddCheckpoint : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private AddCheckpointViewModel viewModel;

        private bool isDemo { get; set; }
        GuideMainWindow _mainWindow { get; set; }

        public AddCheckpoint(List<Checkpoint> checkpoints, int tourId, bool isDemo, GuideMainWindow mainWindow)
        {
            InitializeComponent();
            viewModel = new AddCheckpointViewModel(checkpoints, tourId, this);
            DataContext = viewModel;
            this.isDemo = isDemo;
            _mainWindow = mainWindow;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!isDemo)
            {
                this.Focus();
                FocusManager.SetFocusedElement(this, txtName);
            }
            else
            {
                Dispatcher.InvokeAsync(() =>
                {
                    _mainWindow.Focus();
                }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            }
        }
    }
}
