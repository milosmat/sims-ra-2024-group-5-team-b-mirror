using System.Collections.ObjectModel;
using System.Windows;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.ViewModel.Guide;

namespace BookingApp.WPF.View.Guide
{
    public partial class ActiveTourOverview : Window
    {
        private ActiveTourOverviewViewModel viewModel;

        public ActiveTourOverview(int tourId, int tourInstanceId)
        {
            InitializeComponent();
            viewModel = new ActiveTourOverviewViewModel(tourId, tourInstanceId, this);
            DataContext = viewModel;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }
    }
}
