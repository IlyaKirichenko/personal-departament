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
    /// Логика взаимодействия для VacationsPage.xaml
    /// </summary>
    public partial class VacationsPage : Page
    {
        public VacationsPage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            try
            {
                using var db = new PersonalDeportamentContext();
                VacationsListView.ItemsSource = db.VacationSchedules
                    .Include(v => v.Employee)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки графика отпусков: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadPage();
        }
    }
}
