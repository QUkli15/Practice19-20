using Models;
using System.Linq;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditGood : Window
    {
        private Ценник _editingGood;
        private bool _isEditMode;

        public AddEditGood()
        {
            InitializeComponent();
            _isEditMode = false;
            LoadGroups();
        }

        public AddEditGood(Ценник good) : this()
        {
            _isEditMode = true;
            _editingGood = good;
            LoadGoodData();
            SaveBtn.Content = "Обновить";
            Title = "Редактирование товара";
        }

        private void LoadGroups()
        {
            using (var db = new ShopContext())
            {
                GroupBox.ItemsSource = db.Группы.ToList();
                if (GroupBox.Items.Count > 0) GroupBox.SelectedIndex = 0;
            }
        }

        private void LoadGoodData()
        {
            if (_editingGood != null)
            {
                NameBox.Text = _editingGood.НаименованиеТовара;
                PriceBox.Text = _editingGood.Цена.ToString();
                UnitBox.Text = _editingGood.ЕдИзмерения;

                foreach (Группы group in GroupBox.Items)
                {
                    if (group.КодГруппы == _editingGood.КодГруппы)
                    { GroupBox.SelectedItem = group; break; }
                }

                using (var db = new ShopContext())
                {
                    var stock = db.Остаток.FirstOrDefault(s => s.КодТовара == _editingGood.КодТовара);
                    if (stock != null) StockBox.Text = stock.ОстатокНаКонецНедели.ToString();
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || GroupBox.SelectedItem == null ||
                !decimal.TryParse(PriceBox.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Заполните все поля корректно!");
                return;
            }

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    var good = db.Ценник.Find(_editingGood.КодТовара);
                    if (good != null)
                    {
                        good.НаименованиеТовара = NameBox.Text;
                        good.КодГруппы = (GroupBox.SelectedItem as Группы).КодГруппы;
                        good.ЕдИзмерения = UnitBox.Text;
                        good.Цена = price;

                        if (!string.IsNullOrWhiteSpace(StockBox.Text) && int.TryParse(StockBox.Text, out int stockQty))
                        {
                            var stock = db.Остаток.FirstOrDefault(s => s.КодТовара == good.КодТовара);
                            if (stock != null) stock.ОстатокНаКонецНедели = stockQty;
                            else db.Остаток.Add(new Остаток { КодТовара = good.КодТовара, ОстатокНаКонецНедели = stockQty });
                        }
                    }
                }
                else
                {
                    var good = new Ценник
                    {
                        НаименованиеТовара = NameBox.Text,
                        КодГруппы = (GroupBox.SelectedItem as Группы).КодГруппы,
                        ЕдИзмерения = UnitBox.Text,
                        Цена = price
                    };
                    db.Ценник.Add(good);
                    db.SaveChanges();

                    if (!string.IsNullOrWhiteSpace(StockBox.Text) && int.TryParse(StockBox.Text, out int stockQty))
                    {
                        db.Остаток.Add(new Остаток { КодТовара = good.КодТовара, ОстатокНаКонецНедели = stockQty });
                    }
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