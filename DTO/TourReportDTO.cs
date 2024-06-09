using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.DTO
{
    public class TourReportDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        private int _locationId { get; set; }
        public string Location { get; set; }
        private int _languageId { get; set; }
        public string Language { get; set; }

        public int MaximumCapacity { get; set; }
        public float DurationHours { get; set; }

        public List<Checkpoint> Checkpoints { get; set; }
        public string Guide { get; set; }

        public int GuideId { get; set; }

        public List<TourGuest> Guests { get; set; }

        private readonly LocationService _locationService;
        private readonly LanguageService _languageService;
        private readonly CheckpointService _checkpointService;
        private readonly TourInstanceService _tourInstanceService;

        public TourReportDTO() { }

        public TourReportDTO(Tour tour, DateTime from, DateTime to)
        {
            _locationService = new LocationService();
            _languageService = new LanguageService(Injector.CreateInstance<ILanguageRepository>());
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _tourInstanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _checkpointService = new CheckpointService(Injector.CreateInstance<ICheckpointRepository>(), _tourInstanceService);

            Id = tour.Id;
            Name = tour.Name;
            Description = tour.Description;
            _locationId = tour.LocationId;
            _languageId = tour.LanguageId;
            MaximumCapacity = tour.MaximumCapacity;
            DurationHours = tour.DurationHours;
            GuideId = tour.GuideId;

            Language language = _languageService.GetById(_languageId);
            Location location = _locationService.GetLocationById(_locationId);

            Checkpoints = _checkpointService.GetAllByTourId(Id);

            Language = language.Name;
            Location = location.City + " " + location.Country;

            Guests = new List<TourGuest>();

            var instances = _tourInstanceService.GetAllByTourId(Id);
            var filteredInstances = instances.Where(i => i.StartTime > from && i.StartTime < to).ToList();
            foreach(var i in filteredInstances)
            {
                var tourists = _tourGuestService.GetAllByTourInstanceId(i.Id);
                foreach(var t in tourists)
                {
                    Guests.Add(t);
                }
            }
        }

    }
}
