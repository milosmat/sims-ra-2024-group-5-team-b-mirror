using BookingApp.Application.UseCases;
using BookingApp.Application;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class ShowRatings : Page
    {
        private readonly ShowRatingsViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;
        private User _guest;

        public ShowRatings(User loggedInGuest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _guestMainWindow = guestMainWindow;
            _guest = loggedInGuest;
            _viewModel = new ShowRatingsViewModel(loggedInGuest);
            DataContext = _viewModel;
        }

        private void RatingsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RatingsListBox.SelectedItem != null)
            {
                var selectedRating = RatingsListBox.SelectedItem as GuestRatingsOverviewDTO;
                if (selectedRating != null)
                {
                    _guestMainWindow.AccommodationReservationFormOpener(selectedRating.Accommodation, _guest);
                }
            }
        }
    }
}
