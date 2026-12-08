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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            try
            {
                using var db = new PersonalDeportamentContext();
                OrdersListView.ItemsSource = db.HrOrders.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки приказов: {ex.Message}");
            }
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadPage();
        }
    }
}
