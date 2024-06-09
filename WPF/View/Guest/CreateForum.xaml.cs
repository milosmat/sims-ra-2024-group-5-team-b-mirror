using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class CreateForum : Page
    {
        private readonly CreateForumViewModel _viewModel;
        private readonly User _loggedInUser;
        private GuestMainWindow _guestMainWindow;

        public CreateForum(User loggedInUser, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _loggedInUser = loggedInUser;
            _viewModel = new CreateForumViewModel(_loggedInUser, guestMainWindow);
            DataContext = _viewModel;
            LoadLocations();
        }

        private void LoadLocations()
        {
            LocationComboBox.ItemsSource = _viewModel.Locations;
            LocationComboBox.DisplayMemberPath = "CityCountry";
            LocationComboBox.SelectedValuePath = "Id";
        }
    }
}
