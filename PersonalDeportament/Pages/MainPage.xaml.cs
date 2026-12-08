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

namespace PersonalDeportament.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            ContentPage.Navigate(new EmployeesPage());
        }

        private void Employee_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new EmployeesPage());
        }

        private void Deportaments_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new DeportamentsPage());
        }

        private void Staffing_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new StaffingPage());
        }

        private void Placements_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new PlacementsPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new OrdersPage());
        }

        private void TimeSheet_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new TimeSheetPage());
        }

        private void Vacations_Click(object sender, RoutedEventArgs e)
        {
            ContentPage.Navigate(new VacationsPage());
        }
    }
}
