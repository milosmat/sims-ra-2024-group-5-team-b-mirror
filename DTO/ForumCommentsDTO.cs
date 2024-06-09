using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO
{
    public class ForumCommentsDTO : INotifyPropertyChanged
    {
        private string _username;
        private string _comment;
        private bool _wasPresent;

        public int ForumCommentId { get; set; }

        public string Username
        {
            get { return _username; }
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));
                }
            }
        }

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

        public bool WasPresent
        {
            get { return _wasPresent; }
            set
            {
                if (_wasPresent != value)
                {
                    _wasPresent = value;
                    OnPropertyChanged(nameof(WasPresent));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ForumCommentsDTO()
        {
        }
    }
}
