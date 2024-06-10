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
using System.ComponentModel;
using System.Threading;
using System.Runtime.InteropServices;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class GuideMainWindowViewModel
    {
        private bool _isDemoModeActive;
        private CancellationTokenSource _demoCancellationTokenSource;

        public ICommand ShowStatisticsPageCommand { get; }
        public ICommand CreateTourPageCommand { get; }
        public ICommand AllToursPageCommand { get; }
        public ICommand TodayToursPageCommand { get; }
        public ICommand RequestsPageCommand { get; }
        public ICommand ShowSuperGuidePageCommand { get; }
        public ICommand HomeCommand { get; }
        public ICommand StartDemoCommand { get; }
        public ICommand StopDemoCommand { get; }

        public User user { get; set; }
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
            StartDemoCommand = new RelayCommand(_ => StartDemoMode());
            StopDemoCommand = new RelayCommand(_ => StopDemoMode());

            Home();
        }

        public void StartDemoMode()
        {
            if (_isDemoModeActive)
                return;

            _isDemoModeActive = true;
            _demoCancellationTokenSource = new CancellationTokenSource();
            RunDemoAsync(_demoCancellationTokenSource.Token);
        }

        private async Task RunDemoAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    Console.WriteLine("Starting demo mode.");

                    // PRVA FUNKCIONALNOST -> SUPER GUIDE
                    Console.WriteLine("Switching to Super Guide Page.");
                    ShowSuperGuidePageCommand.Execute(null);
                    await Task.Delay(3000, token); // Čeka 3 sekunde

                    // Simulacija pritiska dugmeta ShowProgress
                    var superGuidePage = _contentFrame.Content as SuperGuide;
                    if (superGuidePage != null)
                    {
                        var viewModel = superGuidePage.DataContext as SuperGuideViewModel;
                        if (viewModel != null)
                        {
                            Console.WriteLine("Executing ShowProgressCommand.");
                            viewModel.ShowProgressCommand.Execute(null);
                            await Task.Delay(3000, token); // Čeka 3 sekunde

                            // Simulacija promene selekcije jezika
                            if (viewModel.Languages.Count > 1)
                            {
                                Console.WriteLine("Changing language selection.");
                                viewModel.SelectedLanguage = viewModel.Languages[1]; // Selektuje drugi jezik
                                await Task.Delay(1000, token); // Čeka 1 sekundu

                                // Simulacija ponovnog pritiska dugmeta ShowProgress
                                Console.WriteLine("Executing ShowProgressCommand again.");
                                viewModel.ShowProgressCommand.Execute(null);
                                await Task.Delay(3000, token); // Čeka 3 sekunde
                            }
                        }
                    }

                    // DRUGA FUNKCIONALNOST -> ALL TOURS ADVANCED STATISTICS
                    Console.WriteLine("Switching to All Tours Page.");
                    AllToursPageCommand.Execute(null);
                    await Task.Delay(3000, token); // Čeka 3 sekunde

                    // Selektovanje ture iz DataGrid-a
                    var allToursPage = _contentFrame.Content as AllToursOverview;
                    if (allToursPage != null)
                    {
                        var viewModel = allToursPage.DataContext as AllToursOverviewViewModel;
                        if (viewModel != null && viewModel.AllTours.Any())
                        {
                            Console.WriteLine("Selecting first tour.");
                            viewModel.SelectedTour = viewModel.AllTours.First(); // Selektuje prvu turu
                            await Task.Delay(1000, token); // Čeka 1 sekundu

                            // Simulacija pritiska dugmeta Advanced Statistics
                            Console.WriteLine("Executing AdvancedStatisticsCommand.");
                            viewModel.AdvancedStatisticsCommand.Execute(null);
                            await Task.Delay(3000, token); // Čeka 3 sekunde

                            // Simulacija pritiska tastera Escape za zatvaranje prozora
                            var advancedStatisticsWindow = System.Windows.Application.Current.Windows.OfType<AdvancedStatistics>().FirstOrDefault();
                            if (advancedStatisticsWindow != null)
                            {
                                Console.WriteLine("Closing Advanced Statistics window.");
                                advancedStatisticsWindow.Close();
                            }
                        }
                    }

                    // TREĆA FUNKCIONALNOST -> CREATE TOUR
                    Console.WriteLine("Switching to Create Tour Page.");
                    CreateTourPageCommand.Execute(null);
                    await Task.Delay(3000, token); // Čeka 3 sekunde

                    // Unos detalja ture
                    var tourFormPage = _contentFrame.Content as TourForm;
                    if (tourFormPage != null)
                    {
                        var viewModel = tourFormPage.DataContext as TourFormViewModel;
                        if (viewModel != null)
                        {
                            // Unos podataka
                            Console.WriteLine("Filling tour details.");
                            viewModel.TourName = "Example Tour";
                            await Task.Delay(1000, token); // Čeka 1 sekundu
                            viewModel.SelectedLocation = viewModel.Locations.FirstOrDefault();
                            await Task.Delay(1000, token); // Čeka 1 sekundu
                            viewModel.SelectedLanguage = viewModel.Languages.FirstOrDefault();
                            await Task.Delay(1000, token); // Čeka 1 sekundu
                            viewModel.Description = "This is an example description for the tour.";
                            await Task.Delay(1000, token); // Čeka 1 sekundu
                            viewModel.Capacity = 20;
                            await Task.Delay(1000, token); // Čeka 1 sekundu
                            viewModel.DurationHours = 5;
                            await Task.Delay(1000, token); // Čeka 1 sekundu

                            // Dodavanje checkpoint-a
                            viewModel.AddCheckpointsWithoutFocusCommand.Execute(null);
                            await Task.Delay(1000, token); // Čeka 1 sekundu

                            var addCheckpointWindow = System.Windows.Application.Current.Windows.OfType<AddCheckpoint>().FirstOrDefault();
                            if (addCheckpointWindow != null)
                            {
                                var checkpointViewModel = addCheckpointWindow.DataContext as AddCheckpointViewModel;
                                if (checkpointViewModel != null)
                                {
                                    checkpointViewModel.CheckpointName = "Checkpoint 1";
                                    await Task.Delay(1000, token); // Čeka 1 sekundu
                                    checkpointViewModel.AddCommand.Execute(null);
                                    await Task.Delay(1000, token); // Čeka 1 sekundu
                                    checkpointViewModel.CloseCommand.Execute(null);
                                }
                            }

                            // Dodavanje start date-a
                            Console.WriteLine("Adding start date.");
                            viewModel.AddStartDateWithoutFocusCommand.Execute(null);
                            await Task.Delay(1000, token); // Čeka 1 sekundu

                            var addStartDateWindow = System.Windows.Application.Current.Windows.OfType<AddStartDate>().FirstOrDefault();
                            if (addStartDateWindow != null)
                            {
                                var startDateViewModel = addStartDateWindow.DataContext as AddStartDateViewModel;
                                if (startDateViewModel != null)
                                {
                                    Console.WriteLine("Entering start date details.");
                                    startDateViewModel.SelectedDate = DateTime.Now.AddDays(1);
                                    startDateViewModel.SelectedTime = DateTime.Now;
                                    await Task.Delay(1000, token); // Čeka 1 sekundu
                                    startDateViewModel.AddCommand.Execute(null);
                                    await Task.Delay(1000, token); // Čeka 1 sekundu
                                    startDateViewModel.CloseCommand.Execute(null);
                                    Console.WriteLine("Start date added and window closed.");
                                }
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Ignorišemo ovu iznimku jer se očekuje kada se demo zaustavi
            }
            finally
            {
                Console.WriteLine("Ensuring all keys are released.");
                // Osiguramo da su svi tasteri oslobođeni
                KeyboardSimulator.ReleaseKey(0x11); // Release Ctrl
                KeyboardSimulator.ReleaseKey(0x53); // Release S
                KeyboardSimulator.ReleaseKey(0x1B); // Release Escape
            }
        
        }

        public static class KeyboardSimulator
        {
            [DllImport("user32.dll")]
            public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

            public const int KEYEVENTF_EXTENDEDKEY = 0x1;
            public const int KEYEVENTF_KEYUP = 0x2;

            public static void PressKey(byte key)
            {
                keybd_event(key, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
                Console.WriteLine($"Pressed key: {key}");
            }
            public static void ReleaseKey(byte key)
            {
                keybd_event(key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
                Console.WriteLine($"Released key: {key}");
            }
        }

        public void StopDemoMode()
        {
            if (!_isDemoModeActive)
                return;

            _isDemoModeActive = false;
            _demoCancellationTokenSource.Cancel();

            Console.WriteLine("Stopping demo mode.");
            // Osiguramo da su svi tasteri oslobođeni
            KeyboardSimulator.ReleaseKey(0x11); // Release Ctrl
            KeyboardSimulator.ReleaseKey(0x53); // Release S
            KeyboardSimulator.ReleaseKey(0x1B); // Release Escape

            Home();
        }

        private void ShowStatisticsPage()
        {
            _contentFrame.Navigate(new Statistics());
        }

        private void CreateTourPage()
        {
            _contentFrame.Navigate(new TourForm(user, _mainWindow));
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
