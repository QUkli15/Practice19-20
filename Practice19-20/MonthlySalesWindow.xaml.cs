using Models;
using System;
using System.Windows;

namespace Practice19_20
{
    public partial class MonthlySalesWindow : Window
    {
        public MonthlySalesWindow()
        {
            InitializeComponent();

            // Заполняем месяцы
            for (int i = 1; i <= 12; i++)
                MonthBox.Items.Add($"{i:00} - {new DateTime(2000, i, 1):MMMM}");

            YearBox.Text = DateTime.Now.Year.ToString();
            MonthBox.SelectedIndex = DateTime.Now.Month - 1;

            LoadData();
        }

        void LoadData()
        {
            if (!int.TryParse(YearBox.Text, out int year)) return;
            int month = MonthBox.SelectedIndex + 1;

            using (var db = new ShopContext())
            {
                SalesGrid.ItemsSource = db.GetMonthlySales(year, month);
            }
        }

        private void Show_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}