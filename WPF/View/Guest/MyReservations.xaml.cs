using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.WPF.View.Guest
{
    public partial class MyReservations : Page
    {
        private MyReservationsViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;

        public MyReservations(User guest, GuestMainWindow guestMainWindow, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();
            _viewModel = new MyReservationsViewModel(guest, guestMainWindow, messageQueue);
            DataContext = _viewModel;
            ReservationsListBox.ItemsSource = _viewModel.ReservationInfos;
            _guestMainWindow = guestMainWindow;
        }
        private void ReservationsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ReservationsListBox.SelectedItem != null)
            {
                _viewModel.NavigateToAccommodationReservationForm(ReservationsListBox.SelectedItem as ReservationDisplayDTO);
            }
        }
    }
}
