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
    /// Логика взаимодействия для TimeSheetPage.xaml
    /// </summary>
    public partial class TimeSheetPage : Page
    {
        public TimeSheetPage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            try
            {
                using var db = new PersonalDeportamentContext();
                TimeSheetListView.ItemsSource = db.TimeSheets
                    .Include(t => t.Employee)
                    .Include(t => t.Department)
                    .ToList();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки табеля: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadPage();
        }
    }
}
