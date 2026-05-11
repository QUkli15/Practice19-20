using Models;
using System.Linq;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditStock : Window
    {
        private Остаток _editingStock;
        private bool _isEditMode;

        public AddEditStock()
        {
            InitializeComponent();
            _isEditMode = false;
            LoadData();
        }

        public AddEditStock(Остаток stock) : this()
        {
            _isEditMode = true;
            _editingStock = stock;
            LoadStockData();
            Title = "Редактирование остатка";
        }

        private void LoadData()
        {
            using (var db = new ShopContext())
            {
                GoodBox.ItemsSource = db.Ценник.ToList();
            }
        }

        private void LoadStockData()
        {
            if (_editingStock != null)
            {
                foreach (Ценник good in GoodBox.Items)
                {
                    if (good.КодТовара == _editingStock.КодТовара)
                    { GoodBox.SelectedItem = good; break; }
                }
                CountBox.Text = _editingStock.ОстатокНаКонецНедели.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (GoodBox.SelectedItem == null || !int.TryParse(CountBox.Text, out int count) || count < 0)
            {
                MessageBox.Show("Заполните все поля корректно!");
                return;
            }

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    var stock = db.Остаток.Find(_editingStock.КодТовара);
                    if (stock != null)
                        stock.ОстатокНаКонецНедели = count;
                }
                else
                {
                    var stock = new Остаток
                    {
                        КодТовара = (GoodBox.SelectedItem as Ценник).КодТовара,
                        ОстатокНаКонецНедели = count
                    };
                    db.Остаток.Add(stock);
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