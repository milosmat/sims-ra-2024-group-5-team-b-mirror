using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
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
    public partial class RatingsAndRecommendations : Page
    {
        private RatingsAndRecommendationsViewModel _viewModel;
        private GuestMainWindow _guestMainWindow;
        private User guest;
        public RatingsAndRecommendations(User guest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            this.guest = guest;
            _viewModel = new RatingsAndRecommendationsViewModel(guest, guestMainWindow);
            DataContext = _viewModel;
            RatingsListBox.ItemsSource = _viewModel.ReservationInfos;
            _guestMainWindow = guestMainWindow;
        }
        private void RatingsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RatingsListBox.SelectedItem != null)
            {
                var selectedReservation = RatingsListBox.SelectedItem as ReservationDisplayDTO;
                if (selectedReservation != null)
                {
                    var accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
                    var accommodation = accommodationService.GetById(selectedReservation.Reservation.AccommodationId);
                    _guestMainWindow.AccommodationReservationFormOpener(accommodation, guest);
                }
            }
        }
    }
}