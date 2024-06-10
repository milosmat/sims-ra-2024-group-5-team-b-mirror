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
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class ForumFormViewModel : INotifyPropertyChanged
    {
        private User _loggedInUser;
        private ForumService _forumService;
        private LocationService _locationService;
        private GuestMainWindow _guestMainWindow;

        private List<ForumDTO> _forums;
        private List<LocationDTO> _locations;
        private ForumDTO _selectedForum;

        public List<ForumDTO> Forums
        {
            get { return _forums; }
            set
            {
                _forums = value;
                OnPropertyChanged();
            }
        }

        public List<LocationDTO> Locations
        {
            get { return _locations; }
            set
            {
                _locations = value;
                OnPropertyChanged();
            }
        }

        public ForumDTO SelectedForum
        {
            get { return _selectedForum; }
            set
            {
                _selectedForum = value;
                OnPropertyChanged();
            }
        }

        public ICommand CreateForumCommand { get; }
        public ICommand ShowCommentCommand { get; }

        public ForumFormViewModel(User loggedInGuest, GuestMainWindow guestMainWindow)
        {
            InitializeServices();
            _loggedInUser = loggedInGuest;
            _guestMainWindow = guestMainWindow;

            CreateForumCommand = new RelayCommand(_ => OpenCreateForumWindow());
            ShowCommentCommand = new RelayCommand(param => ShowComment((ForumDTO)param));

            LoadForums();
            LoadLocations();
        }

        private void InitializeServices()
        {
            _forumService = new ForumService(Injector.CreateInstance<IForumRepository>());
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());
        }

        private void LoadForums()
        {
            Forums = _forumService.GetAll().Select(forum => new ForumDTO(forum)).ToList();
            foreach(var forum in Forums)
            {
                GetCommentNumber(forum);
            }
        }

        private void LoadLocations()
        {
            Locations = _locationService.GetAll().Select(loc => new LocationDTO(loc)).ToList();
        }

        public string GetLocationNameById(int locationId)
        {
            var location = Locations.FirstOrDefault(loc => loc.Id == locationId);
            return location != null ? $"{location.City}, {location.Country}" : "Unknown Location";
        }

        public void OpenCreateForumWindow()
        {
            _guestMainWindow.CreateForumOpener(_loggedInUser);
            LoadForums();
        }

        public void ShowComment(ForumDTO selectedForum)
        {
            if (selectedForum != null)
            {
                _guestMainWindow.ShowCommentOpener(selectedForum.Id, _loggedInUser);
                // Reset selected forum to allow re-selection of the same item
                SelectedForum = null;
            }
        }

        public void GetCommentNumber(ForumDTO forum)
        {
            var forumCommentService = new ForumCommentService(Injector.CreateInstance<IForumCommentRepository>());
            var forumComments = forumCommentService.GetAll().Where(f => f.ForumId == forum.Id);
            int number = 0;
            foreach(var comment in forumComments)
            {
                number++;
            }
            forum.CommentCount = number; // Placeholder for actual logic
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
