using BookingApp.Domain.Model;
using MaterialDesignThemes.Wpf; // Dodaj ovaj using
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
using System.Windows.Shapes;

namespace BookingApp.WPF.View.Guest
{
    /// <summary>
    /// Interaction logic for GuestMainWindow.xaml
    /// </summary>
    public partial class GuestMainWindow : Window
    {
        private User Guest { get; set; }
        public GuestMainWindow _guestMainWindow;
        private readonly SnackbarMessageQueue _messageQueue;

        public GuestMainWindow(User guest)
        {
            InitializeComponent();
            Guest = guest;
            _guestMainWindow = this;

            _messageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(3)); // Inicijalizacija SnackbarMessageQueue
            MainSnackbar.MessageQueue = _messageQueue; // Povezivanje Snackbar-a sa _messageQueue

            ContentFrame.Navigate(new GuestOverview(Guest, _guestMainWindow, _messageQueue)); // Prosleđivanje _messageQueue
        }

        public void ShowAccommodations(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new GuestOverview(Guest, _guestMainWindow, _messageQueue)); // Prosleđivanje _messageQueue
        }

        private void ShowMyReservations(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new MyReservations(Guest, _guestMainWindow, _messageQueue));
        }

        private void ShowRatingsAndReccommendations(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new RatingsAndRecommendations(Guest, _guestMainWindow));
        }

        private void ShowRatings(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ShowRatings(Guest, _guestMainWindow));
        }

        private void ShowLocations(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new AnytimeAnywhere(Guest, _guestMainWindow));
        }

        private void ShowForum(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ForumForm(Guest, _guestMainWindow));
        }

        private void ShowSuperGuestPage(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new SuperGuestOverview(Guest));
        }

        private void ShowContextMenu(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Button button = (Button)sender;
                ContextMenu contextMenu = button.ContextMenu;
                contextMenu.PlacementTarget = button;
                contextMenu.IsOpen = true;
            }
        }

        public void AccommodationReservationFormOpener(Accommodation accommodation, User guest)
        {
            ContentFrame.Navigate(new AccommodationReservationForm(accommodation, guest, _guestMainWindow));
        }

        public void ReservationConfirmationOpener(Accommodation accommodation, int guestId, string dateRange, int days, int maxCapacity)
        {
            ContentFrame.Navigate(new ReservationConfirmation(accommodation, guestId, dateRange, days, maxCapacity, _guestMainWindow, Guest, _messageQueue));
        }

        public void PreviousReservationsOpener()
        {
            ContentFrame.Navigate(new PreviousReservations(Guest, _guestMainWindow));
        }

        public void RequestModificationOpener(AccommodationReservation reservation)
        {
            ContentFrame.Navigate(new RequestModification(reservation, _guestMainWindow));
        }

        public void RateFormOpener(AccommodationReservation reservation)
        {
            ContentFrame.Navigate(new RateForm(reservation, _guestMainWindow));
        }

        public void RenovationReccommendationOpener(RateForm rateForm, int reservationId)
        {
            ContentFrame.Navigate(new RenovationRecommendationForm(rateForm, reservationId));
        }

        internal void CreateForumOpener(User loggedInUser)
        {
            ContentFrame.Navigate(new CreateForum(loggedInUser, _guestMainWindow));
        }

        public void ForumFormOpener()
        {
            ContentFrame.Navigate(new ForumForm(Guest, _guestMainWindow));
        }

        public void ShowCommentOpener(int id, User guest)
        {
            ContentFrame.Navigate(new ShowComment(id, guest));
        }

        public void AccommodationsOpener()
        {
            ContentFrame.Navigate(new GuestOverview(Guest, _guestMainWindow, _messageQueue)); // Prosleđivanje _messageQueue
        }

        public void AvailableDatesOpener(Accommodation accommodation, User guest, DateTime startDate, DateTime endDate, int days, GuestMainWindow guestMainWindow)
        {
            ContentFrame.Navigate(new AvailableDates(accommodation, guest, startDate, endDate, days, guestMainWindow));
        }

        internal void MyReservationsOpener()
        {
            ContentFrame.Navigate(new MyReservations(Guest, _guestMainWindow, _messageQueue));
        }

        public void CancelReservationOpener(AccommodationReservation reservation, Accommodation accommodation)
        {
            ContentFrame.Navigate(new CancelReservation(reservation, accommodation, _guestMainWindow, Guest, _messageQueue));
        }

        public void AvailableAccommodationsOpener(int numberOfpeople, DateTime startDate, DateTime endDate, int duration, User guest, GuestMainWindow guestMainWindow)
        {
            ContentFrame.Navigate(new AvailableAccommodations(numberOfpeople, startDate, endDate, duration, guest, guestMainWindow));
        }
    }
}
