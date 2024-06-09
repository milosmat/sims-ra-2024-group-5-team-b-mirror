using BookingApp.Domain.Model;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class RateForm : Page
    {
        private RateFormViewModel _viewModel;
        private bool isRenovationRecommended = false;
        private int renovationId = -1;
        private int reservationId = -1;
        private GuestMainWindow _guestMainWindow;

        public RateForm(AccommodationReservation reservation, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _viewModel = new RateFormViewModel(reservation, guestMainWindow, this);
            DataContext = _viewModel;
            reservationId = reservation.Id;
            _guestMainWindow = guestMainWindow;
        }

        public void SetRenovationRecommendation(bool isRecommended, int renovationId)
        {
            isRenovationRecommended = isRecommended;
            this.renovationId = renovationId;
        }
    }
}
