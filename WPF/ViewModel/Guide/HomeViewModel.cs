using BookingApp.Application.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model;
using BookingApp.Application;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.WPF.View.Owner;
using BookingApp.WPF.View;
using BookingApp.WPF.View.Guide;
using System.Windows.Input;
using BookingApp.Commands;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using BookingApp.DTO;
using System.Threading;

namespace BookingApp.WPF.ViewModel.Guide
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private TourInstanceService _instanceService;
        private UserService _userService;
        private TourService _tourService;
        private User user { get; set; }
        private GuideMainWindow mainWindow { get; set; }
        private Home page { get; set; }
        private DateTime _selectedFirstDate;
        private DateTime _selectedSecondDate;

        public DateTime SelectedFirstDate
        {
            get { return _selectedFirstDate; }
            set
            {
                if (_selectedFirstDate != value)
                {
                    _selectedFirstDate = value;
                    OnPropertyChanged("SelectedFirstDate");
                }
            }
        }

        public DateTime SelectedSecondDate
        {
            get { return _selectedSecondDate; }
            set
            {
                if (_selectedSecondDate != value)
                {
                    _selectedSecondDate = value;
                    OnPropertyChanged("SelectedSecondDate");
                }
            }
        }

        public ICommand SignOutCommand { get; }
        public ICommand QuitJobCommand { get; }
        public ICommand GetReportCommand { get; }
        public ICommand FocusCommand { get; }

        public HomeViewModel(User user, GuideMainWindow mainWindow, Home page)
        {
            InitializeServices();
            this.page = page;
            this.user = user;
            this.mainWindow = mainWindow;

            SelectedFirstDate = DateTime.Now.Date;
            SelectedSecondDate = DateTime.Now.Date;

            QuitJobCommand = new RelayCommand(_ => QuitJob());
            SignOutCommand = new RelayCommand(_ => SignOut());
            GetReportCommand = new RelayCommand(_ => GetReport());
            FocusCommand = new RelayCommand(FocusElement);
        }

        private void FocusElement(object parameter)
        {
            if (parameter is string elementName)
            {
                var element = page.FindName(elementName) as UIElement;
                if (element != null)
                {
                    if (element is DataGrid dataGrid)
                    {
                        if (dataGrid.Items.Count > 0)
                        {
                            dataGrid.SelectedIndex = 0;
                            dataGrid.ScrollIntoView(dataGrid.SelectedItem);

                            System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                var firstRow = dataGrid.ItemContainerGenerator.ContainerFromIndex(0) as DataGridRow;
                                if (firstRow != null)
                                {
                                    var firstCell = dataGrid.Columns[0].GetCellContent(firstRow)?.Parent as DataGridCell;
                                    if (firstCell != null)
                                    {
                                        firstCell.Focus();
                                    }
                                }
                            }, System.Windows.Threading.DispatcherPriority.Input);
                        }
                    }
                    else
                    {
                        FocusManager.SetFocusedElement(page, element);
                        Keyboard.Focus(element);

                        if (element is ComboBox comboBox)
                        {
                            comboBox.IsDropDownOpen = true;
                        }
                        else if (element is DatePicker datePicker)
                        {
                            datePicker.IsDropDownOpen = true;
                            datePicker.LostFocus += DatePicker_LostFocus;
                        }
                    }
                }
            }
        }

        private void DatePicker_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is DatePicker datePicker)
            {
                datePicker.IsDropDownOpen = false;
                datePicker.LostFocus -= DatePicker_LostFocus;

            }
        }


        private void GetReport()
        {
            if (SelectedFirstDate != DateTime.Now)
            {
                List<TourReportDTO> tourReports = new List<TourReportDTO>();
                var tours = _tourService.GetAll().Where(t => t.GuideId == user.Id);
                foreach (var t in tours)
                {
                    TourReportDTO newReport = new TourReportDTO(t, SelectedFirstDate, SelectedSecondDate);
                    tourReports.Add(newReport);
                }

                string period = $"{SelectedFirstDate:dd.MM.yyyy} - {SelectedSecondDate:dd.MM.yyyy}";
                string logoPath = "C:\\Users\\Korisnik\\Desktop\\III_godina\\6. semestar\\SIMS\\project\\sims-ra-2024-group-5-team-b\\Resources\\Images\\Guide\\logo_pdf.jpg";

                var pdfGenerator = new PDFScheduledToursReportGenerator();
                pdfGenerator.GenerateAndSavePdf(tourReports, period, logoPath);
            }
        }


        private void InitializeServices()
        {
            var _voucherService = new VoucherService(Injector.CreateInstance<IVoucherRepository>());
            var _tourGuestService = new TourGuestService(Injector.CreateInstance<ITourGuestRepository>());
            var _tourReservationService = new TourReservationService(Injector.CreateInstance<ITourReservationRepository>());
            _instanceService = new TourInstanceService(Injector.CreateInstance<ITourInstanceRepository>(), _tourReservationService, _voucherService, _tourGuestService);
            _userService = new UserService(Injector.CreateInstance<IUserRepository>());
            _tourService = new TourService(Injector.CreateInstance<ITourRepository>(), _tourGuestService, _instanceService);
        }

        public void QuitJob()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to quit your job?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _instanceService.QuitJob(user);
                _userService.Delete(user);
                SignInForm signInForm = new SignInForm();
                signInForm.Show();
                mainWindow.Close();
            }
        }

        public void SignOut()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to sign out?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SignInForm signInForm = new SignInForm();
                signInForm.Show();
                mainWindow.Close();
            }
        }

    }
}
