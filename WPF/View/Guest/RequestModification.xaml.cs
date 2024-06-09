using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class RequestModification : Page
    {
        private RequestModificationViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;
        public RequestModification(AccommodationReservation reservation, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _guestMainWindow = guestMainWindow;
            _viewModel = new RequestModificationViewModel(reservation, _guestMainWindow);
            DataContext = _viewModel;
        }
    }
}
