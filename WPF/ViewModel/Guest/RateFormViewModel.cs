using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.WPF.View.Guest;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Commands;
using BookingApp.WPF.View.Guide;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class RateFormViewModel : INotifyPropertyChanged
    {
        public List<Image> Images { get; set; }

        private AccommodationAndOwnerRatingService _ratingService;
        private AccommodationReservationService _reservationService;
        private readonly AccommodationReservation _reservation;
        private readonly GuestMainWindow _guestMainWindow;
        private readonly RateForm _rateFormPage;

        private bool _isRenovationRecommended;
        private int _renovationId;

        public int AccommodationId { get; }

        public ICommand AddPicturesCommand { get; }
        public ICommand RenovationRecommendationCommand { get; }
        public ICommand RateCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public RateFormViewModel(AccommodationReservation reservation, GuestMainWindow guestMainWindow, RateForm rateFormPage)
        {
            Images = new List<Image>();
            _reservation = reservation;
            AccommodationId = reservation.AccommodationId;
            _guestMainWindow = guestMainWindow;
            _rateFormPage = rateFormPage;
            InitializeServices();

            AddPicturesCommand = new RelayCommand(AddPictures);
            RenovationRecommendationCommand = new RelayCommand(RenovationRecommendation);
            RateCommand = new RelayCommand(Rate);
        }

        private void InitializeServices()
        {
            var _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _reservationService = new AccommodationReservationService(_accommodationService, Injector.CreateInstance<IAccommodationReservationRepository>());
            _ratingService = new AccommodationAndOwnerRatingService(_reservationService, Injector.CreateInstance<IAccommodationAndOwnerRatingRepository>());
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void AddPictures(object parameter)
        {
            AddImage addImageWindow = new AddImage(Images, AccommodationId, ImageResourceType.ACCOMMODATION, -1);
            addImageWindow.Owner = _guestMainWindow;
            addImageWindow.ShowDialog();
        }

        private void RenovationRecommendation(object parameter)
        {
            _guestMainWindow.RenovationReccommendationOpener(_rateFormPage, _reservation.Id);
        }

        public void SetRenovationRecommendation(bool isRecommended, int renovationId)
        {
            _isRenovationRecommended = isRecommended;
            _renovationId = renovationId;
        }

        private void Rate(object parameter)
        {
            int cleanliness = (int)_rateFormPage.CleanlinessSlider.Value;
            int ownersCorrectness = (int)_rateFormPage.OwnersCorrectnessSlider.Value;
            string comment = _rateFormPage.CommentsTextBox.Text;

            var newRating = new AccommodationAndOwnerRating(_reservation.Id, cleanliness, ownersCorrectness, comment, _isRenovationRecommended, _renovationId);
            _ratingService.Save(newRating);
            _reservation.IsAccommodationAndOwnerRated = true;
            _reservationService.Update(_reservation);

            MessageBox.Show("Accommodation and owner successfully rated.");
            _rateFormPage.NavigationService.GoBack();
        }
    }
}
