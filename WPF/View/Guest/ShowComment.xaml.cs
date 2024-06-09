using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.WPF.View.Guest
{
    /// <summary>
    /// Interaction logic for ShowComment.xaml
    /// </summary>
    public partial class ShowComment : Page
    {
        private readonly ShowCommentViewModel _viewModel;
        public ShowComment(int forumId, User user)
        {
            InitializeComponent();
            _viewModel = new ShowCommentViewModel(forumId, user);
            DataContext = _viewModel;
        }
    }
}
