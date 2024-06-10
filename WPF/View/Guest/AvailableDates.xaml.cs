using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.WPF.View.Guest
{
    /// <summary>
    /// Interaction logic for AvailableDates.xaml
    /// </summary>
    public partial class AvailableDates : Page
    {
        private AvailableDatesViewModel viewModel;

        public AvailableDates(Accommodation accommodation, User guest, DateTime startDate, DateTime endDate, int days, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            viewModel = new AvailableDatesViewModel(accommodation, guest, startDate, endDate, days, guestMainWindow);
            DataContext = viewModel;
        }

        private void DateCard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBlock textBlock)
            {
                var dateRange = textBlock.Text;
                viewModel.SelectDate(dateRange);
            }
        }

    }
}
