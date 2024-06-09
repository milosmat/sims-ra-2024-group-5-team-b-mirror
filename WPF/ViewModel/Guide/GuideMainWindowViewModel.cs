using BookingApp.Domain.Model;
using BookingApp.WPF.View.Guide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Commands;
using SuperGuide = BookingApp.WPF.View.Guide.SuperGuide;
using BookingApp.Application;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class GuideMainWindowViewModel
    {
        public ICommand ShowStatisticsPageCommand { get; }
        public ICommand CreateTourPageCommand { get; }
        public ICommand AllToursPageCommand { get; }
        public ICommand TodayToursPageCommand { get; }
        public ICommand RequestsPageCommand { get; }
        public ICommand ShowSuperGuidePageCommand { get; }
        public ICommand HomeCommand { get; }

        public  User user { get; set; }
        private readonly Frame _contentFrame;
        private readonly GuideMainWindow _mainWindow;

        public GuideMainWindowViewModel(User user, Frame contentFrame, GuideMainWindow mainWindow)
        {
            this.user = user;
            _contentFrame = contentFrame;
            _mainWindow = mainWindow;

            ShowStatisticsPageCommand = new RelayCommand(_ => ShowStatisticsPage());
            CreateTourPageCommand = new RelayCommand(_ => CreateTourPage());
            AllToursPageCommand = new RelayCommand(_ => AllToursPage());
            TodayToursPageCommand = new RelayCommand(_ => TodayToursPage());
            RequestsPageCommand = new RelayCommand(_ => RequestsPage());
            ShowSuperGuidePageCommand = new RelayCommand(_ => ShowSuperGuidePage());
            HomeCommand = new RelayCommand(_ => Home());

            Home();
        }

        private void ShowStatisticsPage()
        {
            _contentFrame.Navigate(new Statistics());
        }

        private void CreateTourPage()
        {
            _contentFrame.Navigate(new TourForm(user));
        }

        private void AllToursPage()
        {
            _contentFrame.Navigate(new AllToursOverview(user));
        }

        private void TodayToursPage()
        {
            _contentFrame.Navigate(new TodayToursOverview(user));
        }

        private void RequestsPage()
        {
            _contentFrame.Navigate(new TourRequests(user));
        }

        private void ShowSuperGuidePage()
        {
            _contentFrame.Navigate(new SuperGuide(user));
        }

        private void Home()
        {
            _contentFrame.Navigate(new Home(user, _mainWindow));
        }
    }

}
