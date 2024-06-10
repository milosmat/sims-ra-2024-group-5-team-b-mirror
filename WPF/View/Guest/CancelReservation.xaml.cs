using BookingApp.Domain.Model;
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
    /// <summary>
    /// Interaction logic for CancelReservation.xaml
    /// </summary>
    public partial class CancelReservation : Page
    {
        private CancelReservationViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;

        public CancelReservation(AccommodationReservation reservation, Accommodation accommodation, GuestMainWindow guestMainWindow, User guest, SnackbarMessageQueue messageQueue)
        {
            InitializeComponent();
            _guestMainWindow = guestMainWindow;
            _viewModel = new CancelReservationViewModel(reservation, accommodation, _guestMainWindow, guest, messageQueue);
            DataContext = _viewModel;
        }
    }
}
