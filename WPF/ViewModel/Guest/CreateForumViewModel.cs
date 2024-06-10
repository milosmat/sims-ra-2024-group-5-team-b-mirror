using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Commands;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.WPF.View.Guest;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class CreateForumViewModel : INotifyPropertyChanged
    {
        private ForumService _forumService;
        private LocationService _locationService;
        private ForumCommentService _forumCommentService;
        private AccommodationService _accommodationService;
        private AccommodationReservationService _accommodationReservationService;
        private User _loggedInUser;

        private List<LocationDTO> _locations;
        public List<LocationDTO> Locations
        {
            get => _locations;
            set
            {
                _locations = value;
                OnPropertyChanged(nameof(Locations));
            }
        }

        private LocationDTO _selectedLocation;
        public LocationDTO SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                _selectedLocation = value;
                OnPropertyChanged(nameof(SelectedLocation));
                Validate();
            }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged(nameof(Comment));
                Validate();
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        public ICommand CreateForumCommand { get; }

        private GuestMainWindow _guestMainWindow;

        public CreateForumViewModel(User loggedInUser, GuestMainWindow guestMainWindow)
        {
            _loggedInUser = loggedInUser;
            _guestMainWindow = guestMainWindow;
            InitializeServices();
            LoadLocations();
            CreateForumCommand = new RelayCommand(_ => CreateForum(), _ => CanCreateForum);
        }

        private void InitializeServices()
        {
            _forumService = new ForumService(Injector.CreateInstance<IForumRepository>());
            _forumCommentService = new ForumCommentService(Injector.CreateInstance<IForumCommentRepository>());
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _accommodationReservationService = new AccommodationReservationService(Injector.CreateInstance<IAccommodationReservationRepository>());
        }

        private void LoadLocations()
        {
            Locations = _locationService.GetAll().Select(loc => new LocationDTO(loc)).ToList();
        }

        private void CreateForum()
        {
            var forum = _forumService.SaveForum(SelectedLocation, _loggedInUser.Id);
            _forumCommentService.SaveComment(forum, Comment, _accommodationService, _accommodationReservationService);
            _guestMainWindow.ForumFormOpener();
        }

        private void Validate()
        {
            ErrorMessage = string.Empty;
            if (SelectedLocation == null)
            {
                ErrorMessage += "Morate izabrati lokaciju.\n";
            }
            if (string.IsNullOrWhiteSpace(Comment))
            {
                ErrorMessage += "Morate ostaviti komentar.";
            }
            CanCreateForum = string.IsNullOrEmpty(ErrorMessage);
        }

        private bool _canCreateForum;
        public bool CanCreateForum
        {
            get => _canCreateForum;
            set
            {
                _canCreateForum = value;
                OnPropertyChanged(nameof(CanCreateForum));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
