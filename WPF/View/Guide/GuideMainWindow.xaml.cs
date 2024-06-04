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
using BookingApp.Domain.Model;
using BookingApp.WPF.ViewModel.Guide;

namespace BookingApp.WPF.View.Guide
{
    public partial class GuideMainWindow : Window
    {
        public User user { get; set; }

        public GuideMainWindow(User user)
        {
            InitializeComponent();
            this.user = user;
            DataContext = new GuideMainWindowViewModel(user, ContentFrame, this);
        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
        }
    }
}
