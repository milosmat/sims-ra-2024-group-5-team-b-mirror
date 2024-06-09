using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    /// <summary>
    /// Interaction logic for ReservationConfirmation.xaml
    /// </summary>
    public partial class ReservationConfirmation : Page
    {
        private ReservationConfirmationViewModel _viewModel;
        public ReservationConfirmation(Accommodation accommodation, int guestId, string selectedDateRange, int days, int maxCapacity, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _viewModel = new ReservationConfirmationViewModel(accommodation, guestId, selectedDateRange, days, maxCapacity, guestMainWindow);
            DataContext = _viewModel;
        }
    }
}
