using System.Collections.Generic;
using System.ComponentModel;
using BookingApp.Domain.Model;

namespace BookingApp.DTO
{
    public class GuestRatingsOverviewDTO : INotifyPropertyChanged
    {
        private int cleanliness;
        public int Cleanliness
        {
            get { return cleanliness; }
            set
            {
                if (cleanliness != value)
                {
                    cleanliness = value;
                    OnPropertyChanged("Cleanliness");
                }
            }
        }

        private int rulesRespect;
        public int RulesRespect
        {
            get { return rulesRespect; }
            set
            {
                if (rulesRespect != value)
                {
                    rulesRespect = value;
                    OnPropertyChanged("RulesRespect");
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

        private Accommodation accommodation;
        public Accommodation Accommodation
        {
            get { return accommodation; }
            set
            {
                if (accommodation != value)
                {
                    accommodation = value;
                    OnPropertyChanged("Accommodation");
                }
            }
        }

        public string AccommodationName => Accommodation?.Name;
        public int LocationId => Accommodation?.LocationId ?? 0;
        public string Type => Accommodation?.Type.ToString();
        public List<int> ImageIds => Accommodation?.ImageIds;
        public double Rating => (Cleanliness + RulesRespect) / 2.0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public GuestRatingsOverviewDTO(int cleanliness, int rulesRespect, string comment, Accommodation accommodation)
        {
            Cleanliness = cleanliness;
            RulesRespect = rulesRespect;
            Comment = comment;
            Accommodation = accommodation;
        }
    }
}
