using BookingApp.Application.UseCases;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.DTO;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.WPF.View.Guest
{
    public partial class ForumForm : Page
    {
        private readonly ForumFormViewModel _viewModel;

        public ForumForm(User loggedInGuest, GuestMainWindow guestMainWindow)
        {
            InitializeComponent();
            _viewModel = new ForumFormViewModel(loggedInGuest, guestMainWindow);
            DataContext = _viewModel;
        }

        private void ForumsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ForumsListView.SelectedItem is ForumDTO selectedForum)
            {
                _viewModel.ShowCommentCommand.Execute(selectedForum);
                ForumsListView.SelectedItem = null; // Reset the selected item
            }
        }
    }
}
