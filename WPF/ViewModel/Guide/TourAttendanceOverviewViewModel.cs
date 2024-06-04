using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Commands;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class TourAttendanceOverviewViewModel
    {
        public ObservableCollection<TourGuest> NotPresentTourists { get; set; }
        public TourGuest SelectedTourist { get; set; }

        private readonly TourGuestService _tourGuestService;
        private int _checkpointId;

        public ICommand MarkAsPresentCommand { get; }

        public TourAttendanceOverviewViewModel(int checkpointId, ObservableCollection<TourGuest> notPresentTourists)
        {
            _checkpointId = checkpointId;
            _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            NotPresentTourists = notPresentTourists;
            MarkAsPresentCommand = new RelayCommand(_ => MarkAsPresent());
        }

        public void MarkAsPresent()
        {
            if (SelectedTourist == null)
            {
                MessageBox.Show("Select tourist!");
            }
            else
            {
                SelectedTourist.CheckpointId = _checkpointId;
                _tourGuestService.Update(SelectedTourist);
                NotPresentTourists.Remove(SelectedTourist);
            }
        }
    }
}
