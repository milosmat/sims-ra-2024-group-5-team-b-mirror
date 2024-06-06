using BookingApp.Application;
using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Commands;

namespace BookingApp.WPF.ViewModel.Guide
{
    internal class ReviewsViewModel : INotifyPropertyChanged
    {
        private readonly TourReviewService _tourReviewService;
        public ObservableCollection<TourReviewDTO> Reviews { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private TourReviewDTO _selectedReview;
        public TourReviewDTO SelectedReview
        {
            get => _selectedReview;
            set
            {
                if(_selectedReview != value)
                {
                    _selectedReview = value;
                    OnPropertyChanged(nameof(SelectedReview));
                }
            }
        }

        public ICommand ReportReviewCommand { get; }
        public ICommand CloseCommand { get; }
        BookingApp.WPF.View.Guide.Reviews _window;

        public ReviewsViewModel(TourInstance instance, BookingApp.WPF.View.Guide.Reviews window)
        {
            _tourReviewService = new TourReviewService(Injector.CreateInstance<ITourReviewRepository>());
            var reviewsList = _tourReviewService.GetAllByTourInstanceId(instance.Id);
            Reviews = new ObservableCollection<TourReviewDTO>();
            _window = window;

            ReportReviewCommand = new RelayCommand(_ => ReportReview());
            CloseCommand = new RelayCommand(_ => CloseWindow());

            foreach (var review in reviewsList)
            {
                Reviews.Add(new TourReviewDTO(review));
            }
        }
        private void CloseWindow()
        {
            _window.Close();
        }
        public void ReportReview()
        {
            if(SelectedReview != null)
            {
                _tourReviewService.ReportReview(SelectedReview.Id);
                MessageBox.Show("Succesfully reported!");
            }
        }
    }
}
