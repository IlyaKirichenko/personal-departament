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
    /// Логика взаимодействия для StaffingPage.xaml
    /// </summary>
    public partial class StaffingPage : Page
    {
        public StaffingPage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            try
            {
                using var db = new PersonalDeportamentContext();
                StaffingListView.ItemsSource = db.StaffingTables
                    .Include(s => s.Departament)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки штатного расписания: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadPage();
        }
    }
}
