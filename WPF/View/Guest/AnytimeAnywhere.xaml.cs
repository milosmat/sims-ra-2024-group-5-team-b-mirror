using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    public partial class AnytimeAnywhere : Page
    {
        private AnytimeAnywhereViewModel viewModel;

        public AnytimeAnywhere(User guest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            viewModel = new AnytimeAnywhereViewModel(guest, guestMainWindow);
            DataContext = viewModel;
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            var datePicker = sender as DatePicker;
            if (datePicker != null && datePicker.SelectedDate == null)
            {
                // Clear the date in the view model if the user removes the date
                if (datePicker == StartDatePicker)
                {
                    viewModel.StartDate = null;
                }
                else if (datePicker == EndDatePicker)
                {
                    viewModel.EndDate = null;
                }
            }
        }
    }
}
