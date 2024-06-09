using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using System;
using System.ComponentModel;

namespace BookingApp.DTO
{
    public class LocationAndDatesDTO : INotifyPropertyChanged
    {
        private int locationId;
        public int LocationId
        {
            get { return locationId; }
            set
            {
                if (locationId != value)
                {
                    locationId = value;
                    OnPropertyChanged("LocationId");
                    OnPropertyChanged("LocationName"); // Update location name when ID changes
                }
            }
        }

        public string LocationName => GetLocationNameFromId(LocationId);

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
                    OnPropertyChanged("AccommodationName"); // Update accommodation name when accommodation changes
                }
            }
        }

        public string AccommodationName => Accommodation?.Name;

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

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public LocationAndDatesDTO(int locationId, Accommodation accommodation, DateTime startDate, DateTime endDate)
        {
            LocationId = locationId;
            Accommodation = accommodation;
            StartDate = startDate;
            EndDate = endDate;
        }

        private static string GetLocationNameFromId(int locationId)
        {
            var locationService = new LocationService();
            var location = locationService.GetLocationById(locationId);
            if (location != null)
            {
                return $"{location.City}, {location.Country}";
            }
            else
            {
                return "Unknown";
            }
        }
    }
}
