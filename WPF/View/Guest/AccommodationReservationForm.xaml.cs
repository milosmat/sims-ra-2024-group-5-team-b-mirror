using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.ViewModel.Guest;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class AccommodationReservationForm : Page
    {
        private readonly AccommodationReservationFormViewModel _viewModel;
        public GuestMainWindow _guestMainWindow;
        public AccommodationReservationForm(Accommodation accommodation, User guest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _viewModel = new AccommodationReservationFormViewModel(accommodation, guest, guestMainWindow);
            DataContext = _viewModel;
            _guestMainWindow = guestMainWindow;
        }

    }
}