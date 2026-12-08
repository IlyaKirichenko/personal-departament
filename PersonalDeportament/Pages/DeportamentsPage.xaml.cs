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
    /// Логика взаимодействия для DeportamentsPage.xaml
    /// </summary>
    public partial class DeportamentsPage : Page
    {
        public DeportamentsPage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            try
            {
                using var db = new PersonalDeportamentContext();

                DeportamentsListView.ItemsSource = db.Departaments.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ощибка закгрузки отделов: {ex.Message}");
            }
        }

        private void Refresh_Button(object sender, RoutedEventArgs e)
        {
            LoadPage();
        }
    }
}
