using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BookingApp.DTO
{
    public class GuestRatingReportDTO : INotifyPropertyChanged
    {
        private string guestName;
        public string GuestName
        {
            get { return guestName; }
            set
            {
                if (guestName != value)
                {
                    guestName = value;
                    OnPropertyChanged("GuestName");
                }
            }
        }

        private double cleanlinessRating;
        public double CleanlinessRating
        {
            get { return cleanlinessRating; }
            set
            {
                if (cleanlinessRating != value)
                {
                    cleanlinessRating = value;
                    OnPropertyChanged("CleanlinessRating");
                }
            }
        }

        private double rulesRespectRating;
        public double RulesRespectRating
        {
            get { return rulesRespectRating; }
            set
            {
                if (rulesRespectRating != value)
                {
                    rulesRespectRating = value;
                    OnPropertyChanged("RulesRespectRating");
                }
            }
        }

        private string comment;
        public string Comment
        {
            get { return comment; }
            set
            {
                if (comment != value)
                {
                    comment = value;
                    OnPropertyChanged("Comment");
                }
            }
        }

        private string accommodationName;
        public string AccommodationName
        {
            get { return accommodationName; }
            set
            {
                if (accommodationName != value)
                {
                    accommodationName = value;
                    OnPropertyChanged("AccommodationName");
                }
            }
        }

        private string accommodationLocation;
        public string AccommodationLocation
        {
            get { return accommodationLocation; }
            set
            {
                if (accommodationLocation != value)
                {
                    accommodationLocation = value;
                    OnPropertyChanged("AccommodationLocation");
                }
            }
        }

        private string accommodationType;
        public string AccommodationType
        {
            get { return accommodationType; }
            set
            {
                if (accommodationType != value)
                {
                    accommodationType = value;
                    OnPropertyChanged("AccommodationType");
                }
            }
        }

        private string ownerName;
        public string OwnerName
        {
            get { return ownerName; }
            set
            {
                if (ownerName != value)
                {
                    ownerName = value;
                    OnPropertyChanged("OwnerName");
                }
            }
        }

        private DateTime startDate;
        public DateTime StartDate
        {
            get { return startDate; }
            set
            {
                if (startDate != value)
                {
                    startDate = value;
                    OnPropertyChanged("StartDate");
                }
            }
        }

        private DateTime endDate;
        public DateTime EndDate
        {
            get { return endDate; }
            set
            {
                if (endDate != value)
                {
                    endDate = value;
                    OnPropertyChanged("EndDate");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public GuestRatingReportDTO(string guestName, double cleanlinessRating, double rulesRespectRating, string comment, string accommodationName, string accommodationLocation, string accommodationType, string ownerName, DateTime startDate, DateTime endDate)
        {
            GuestName = guestName;
            CleanlinessRating = cleanlinessRating;
            RulesRespectRating = rulesRespectRating;
            Comment = comment;
            AccommodationName = accommodationName;
            AccommodationLocation = accommodationLocation;
            AccommodationType = accommodationType;
            OwnerName = ownerName;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
