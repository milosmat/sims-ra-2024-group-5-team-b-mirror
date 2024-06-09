using BookingApp.Application.UseCases;
using BookingApp.Application;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BookingApp.DTO;
using BookingApp.Commands;

namespace BookingApp.WPF.ViewModel.Guest
{
    public class ShowCommentViewModel : INotifyPropertyChanged
    {
        private ForumCommentService _forumCommentService;
        private UserService _userService;
        private ForumService _forumService;
        private User _loggedInUser;
        private AccommodationService _accommodationService;
        private AccommodationReservationService _accommodationReservationService;
        private Forum _forum;
        public List<ForumCommentsDTO> Comments { get; set; }

        private bool _isUserCreator;
        public bool IsUserCreator
        {
            get { return _isUserCreator; }
            set
            {
                if (_isUserCreator != value)
                {
                    _isUserCreator = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _newCommentText;
        public string NewCommentText
        {
            get { return _newCommentText; }
            set
            {
                if (_newCommentText != value)
                {
                    _newCommentText = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isCancelled;
        public bool IsCancelled
        {
            get { return _isCancelled; }
            set
            {
                if (_isCancelled != value)
                {
                    _isCancelled = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _negateCancelled;
        public bool NegateCancelled
        {
            get { return _negateCancelled; }
            set
            {
                if (_negateCancelled != value)
                {
                    _negateCancelled = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SubmitCommentCommand { get; private set; }
        public ICommand CancelForumCommand { get; private set; }

        public ShowCommentViewModel(int forumId, User user)
        {
            _loggedInUser = user;
            InitializeServices();
            LoadComments(forumId);

            SubmitCommentCommand = new RelayCommand(SubmitComment);
            CancelForumCommand = new RelayCommand(CancelForum);
        }

        public void InitializeServices()
        {
            _userService = new UserService(Injector.CreateInstance<IUserRepository>());
            _forumService = new ForumService(Injector.CreateInstance<IForumRepository>());
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>());
            _accommodationReservationService = new AccommodationReservationService(Injector.CreateInstance<IAccommodationReservationRepository>());
            _forumCommentService = new ForumCommentService(Injector.CreateInstance<IForumCommentRepository>(), _forumService, _accommodationReservationService, _userService, _accommodationService);
        }

        private void LoadComments(int forumId)
        {
            _forum = _forumService.GetById(forumId);
            IsUserCreator = _forum.UserId == _loggedInUser.Id;
            IsCancelled = _forum.IsCancelled;
            NegateCancelled = !IsCancelled;
            var forumComments = _forumCommentService.GetByForumId(forumId);
            Comments = forumComments.Select(c =>
            {
                var user = _userService.GetById(c.UserId);
                var username = user?.Username ?? "Unknown";
                return new ForumCommentsDTO
                {
                    ForumCommentId = c.Id,
                    Username = username,
                    Comment = c.Comment,
                    WasPresent = c.WasPresent
                };
            }).ToList();
            OnPropertyChanged(nameof(Comments));
        }

        public void CancelForum(object parameter)
        {
            if (IsUserCreator)
            {
                _forum.IsCancelled = true;
                _forumService.Update(_forum);
                IsCancelled = true;
                NegateCancelled = false;
                MessageBox.Show("Forum has been cancelled.");
                OnPropertyChanged(nameof(IsUserCreator));
                OnPropertyChanged(nameof(IsCancelled));
            }
        }

        public void SubmitComment(object parameter)
        {
            if (!IsCancelled && !string.IsNullOrEmpty(NewCommentText))
            {
                bool wasPresent = _forumCommentService.WasGuestPresent(_forum, _accommodationService, _accommodationReservationService);
                var newComment = new ForumComment
                {
                    ForumId = _forum.Id,
                    UserId = _loggedInUser.Id,
                    Comment = NewCommentText,
                    WasPresent = wasPresent,
                    ReportNumber = 0
                };
                _forumCommentService.Save(newComment);
                LoadComments(_forum.Id); // Refresh comments
                NewCommentText = string.Empty;
                MessageBox.Show("Comment has been submitted.");
                _forumCommentService.IsForumUseful(_forum.Id);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
