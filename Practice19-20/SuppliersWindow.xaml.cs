using Models;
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
using System.Windows.Shapes;

namespace Practice19_20
{
    /// <summary>
    /// Логика взаимодействия для SuppliersWindow.xaml
    /// </summary>
    public partial class SuppliersWindow : Window
    {
        public SuppliersWindow()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            using (var db = new ShopContext())
            {
                GridSuppliers.ItemsSource = db.Поставщик.ToList();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            new AddEditSupplier().ShowDialog();
            LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GridSuppliers.SelectedItem is Поставщик s)
            {
                using (var db = new ShopContext())
                {
                    db.Поставщик.Remove(s);
                    db.SaveChanges();
                }
                LoadData();
            }
        }
    }

}
