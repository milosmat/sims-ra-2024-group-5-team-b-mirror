using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BookingApp.DTO
{
    public class ForumDTO : INotifyPropertyChanged
    {
        private readonly LocationService _locationService;

        public int Id { get; set; }

        private int _locationId;
        public int LocationId
        {
            get { return _locationId; }
            set
            {
                if (_locationId != value)
                {
                    _locationId = value;
                    OnPropertyChanged(nameof(LocationId));
                    Location = GetLocationNameById(_locationId);
                }
            }
        }

        private bool _isUsefull;
        public bool IsUsefull
        {
            get { return _isUsefull; }
            set
            {
                if (_isUsefull != value)
                {
                    _isUsefull = value;
                    OnPropertyChanged(nameof(IsUsefull));
                }
            }
        }

        private string _location;
        public string Location
        {
            get { return _location; }
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged(nameof(Location));
                }
            }
        }

        private string _comment;
        public string Comment
        {
            get { return _comment; }
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }

        private int _commentCount;
        public int CommentCount
        {
            get { return _commentCount; }
            set
            {
                if (_commentCount != value)
                {
                    _commentCount = value;
                    OnPropertyChanged(nameof(CommentCount));
                }
            }
        }

        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged(nameof(UserName));
                }
            }
        }

        private string _userRole;
        public string UserRole
        {
            get { return _userRole; }
            set
            {
                if (_userRole != value)
                {
                    _userRole = value;
                    OnPropertyChanged(nameof(UserRole));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public ForumDTO()
        {
            Location = "not set";
        }

        public ForumDTO(Forum forum)
        {
            _locationService = new LocationService(Injector.CreateInstance<ILocationRepository>());

            Id = forum.Id;
            LocationId = forum.LocationId;
            IsUsefull = forum.IsUsefull;
            CommentCount = 0;
            var userService = new UserService(Injector.CreateInstance<IUserRepository>());
            UserName = userService.GetById(forum.UserId).Username.ToString();
            UserRole = userService.GetById(forum.UserId).Role.ToString();

            Location = GetLocationNameById(LocationId);
        }

        private string GetLocationNameById(int locationId)
        {
            var location = _locationService.GetLocationById(locationId);
            return location != null ? $"{location.City}, {location.Country}" : "Unknown Location";
        }
    }
}
