using System.Windows;
using BookingApp.WPF.ViewModel.Guide;
using System.Windows.Controls;
using BookingApp.Domain.Model;
using System.Windows.Input;

namespace BookingApp.WPF.View.Guide
{
    public partial class TourForm : Page
    {
        private readonly TourFormViewModel _viewModel;
        private User user { get; set; }

        public static readonly DependencyProperty PageTitleProperty = DependencyProperty.Register(
           "PageTitle", typeof(string), typeof(TourForm), new PropertyMetadata(default(string)));

        public string PageTitle
        {
            get { return (string)GetValue(PageTitleProperty); }
            set { SetValue(PageTitleProperty, value); }
        }

        public static readonly DependencyProperty PageIconProperty = DependencyProperty.Register(
            "PageIcon", typeof(string), typeof(TourForm), new PropertyMetadata(default(string)));

        public string PageIcon
        {
            get { return (string)GetValue(PageIconProperty); }
            set { SetValue(PageIconProperty, value); }
        }

        public TourForm(User user, GuideMainWindow _mainWindow)
        {
            this.user = user;

            InitializeComponent();
            _viewModel = new TourFormViewModel(user, this, _mainWindow);
            DataContext = _viewModel;
            this.PageTitle = "CREATE TOUR";
            this.PageIcon = "../../../Resources/Images/Guide/map.png";
            Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            FocusManager.SetFocusedElement(this, TourNameTextBox);
        }
     
    }
}
