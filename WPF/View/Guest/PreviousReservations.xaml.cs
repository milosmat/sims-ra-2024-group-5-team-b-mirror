using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class PreviousReservations : Page
    {
        private PreviousReservationsViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;

        public PreviousReservations(User guest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _viewModel = new PreviousReservationsViewModel(guest, guestMainWindow);
            DataContext = _viewModel;
            ReservationsListBox.ItemsSource = _viewModel.ReservationInfos;
            _guestMainWindow = guestMainWindow;
        }
    }
}
