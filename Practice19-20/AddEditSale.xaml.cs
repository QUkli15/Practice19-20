using Models;
using System;
using System.Linq;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditSale : Window
    {
        private Продажи _editingSale;
        private bool _isEditMode;

        public AddEditSale()
        {
            InitializeComponent();
            _isEditMode = false;
            LoadData();
            // Устанавливаем сегодняшнюю дату по умолчанию
            DateBox.SelectedDate = DateTime.Now;
        }

        public AddEditSale(Продажи sale) : this()
        {
            _isEditMode = true;
            _editingSale = sale;
            LoadSaleData();
            Title = "Редактирование продажи";
        }

        private void LoadData()
        {
            using (var db = new ShopContext())
            {
                GoodBox.ItemsSource = db.Ценник.ToList();
            }
        }

        private void LoadSaleData()
        {
            if (_editingSale != null)
            {
                foreach (Ценник good in GoodBox.Items)
                {
                    if (good.КодТовара == _editingSale.КодТовара)
                    { GoodBox.SelectedItem = good; break; }
                }
                CountBox.Text = _editingSale.КоличествоПродано.ToString();
                DateBox.SelectedDate = _editingSale.ДатаПродажи;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (GoodBox.SelectedItem == null || !int.TryParse(CountBox.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Заполните все поля корректно!");
                return;
            }

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    var sale = db.Продажи.Find(_editingSale.НомерЧека);
                    if (sale != null)
                    {
                        sale.КодТовара = (GoodBox.SelectedItem as Ценник).КодТовара;
                        sale.КоличествоПродано = count;
                        sale.ДатаПродажи = DateBox.SelectedDate ?? DateTime.Now;
                    }
                }
                else
                {
                    var sale = new Продажи
                    {
                        КодТовара = (GoodBox.SelectedItem as Ценник).КодТовара,
                        КоличествоПродано = count,
                        ДатаПродажи = DateBox.SelectedDate ?? DateTime.Now
                    };
                    db.Продажи.Add(sale);
                }
                db.SaveChanges();
            }
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}