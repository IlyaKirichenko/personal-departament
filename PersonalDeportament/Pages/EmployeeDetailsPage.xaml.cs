using Microsoft.EntityFrameworkCore;
using PersonalDeportament.Models;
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
    /// Логика взаимодействия для EmployeeDetailsPage.xaml
    /// </summary>
    public partial class EmployeeDetailsPage : Page
    {

        private readonly int _employeeId;
        public EmployeeDetailsPage(int employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
            LoadDetails();
        }
        private void LoadDetails()
        {
            try
            {
                using var db = new PersonalDeportamentContext();

                var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == _employeeId);
                if (employee == null)
                {
                    MessageBox.Show("Сотрудник не найден");
                    return;
                }

                DataContext = employee;

                PlacementsListView.ItemsSource = db.EmployeePlacements
                    .Include(p => p.Position)
                        .ThenInclude(pos => pos.Departament)
                    .Include(p => p.Order)
                    .Where(p => p.EmployeeId == _employeeId)
                    .OrderByDescending(p => p.StartDate)
                    .ToList();

                VacationsListView.ItemsSource = db.VacationSchedules
                    .Where(v => v.EmployeeId == _employeeId)
                    .OrderByDescending(v => v.StartDate)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки карточки сотрудника: {ex.Message}");
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
                NavigationService.GoBack();
        }

        private void ReadOnlyList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListView listView && listView.SelectedItem != null)
            {
                listView.SelectedItem = null;
            }
        }
    }
}
