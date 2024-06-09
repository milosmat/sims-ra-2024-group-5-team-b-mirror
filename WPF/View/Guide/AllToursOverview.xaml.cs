using System.Windows;
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.ViewModel.Guide;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.WPF.View.Guide
{
    public partial class AllToursOverview : Page
    {
        private readonly AllToursOverviewViewModel _viewModel;

        public static readonly DependencyProperty PageTitleProperty = DependencyProperty.Register(
           "PageTitle", typeof(string), typeof(AllToursOverview), new PropertyMetadata(default(string)));

        public string PageTitle
        {
            get { return (string)GetValue(PageTitleProperty); }
            set { SetValue(PageTitleProperty, value); }
        }

        public static readonly DependencyProperty PageIconProperty = DependencyProperty.Register(
            "PageIcon", typeof(string), typeof(AllToursOverview), new PropertyMetadata(default(string)));

        public string PageIcon
        {
            get { return (string)GetValue(PageIconProperty); }
            set { SetValue(PageIconProperty, value); }
        }
        public AllToursOverview(User user)
        {
            InitializeComponent();
            _viewModel = new AllToursOverviewViewModel(this, user.Id);
            DataContext = _viewModel;
            this.PageTitle = "ALL TOURS";
            this.PageIcon = "../../../Resources/Images/Guide/planet-earth.png";
            Loaded += Page_Loaded;
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            FocusManager.SetFocusedElement(this, AllToursDataGrid);
        }
    }
}
