using Models;
using System;
using System.Linq;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditReceipt : Window
    {
        private Поступления _editingReceipt;
        private bool _isEditMode;

        public AddEditReceipt()
        {
            InitializeComponent();
            _isEditMode = false;
            LoadData();
            // Устанавливаем сегодняшнюю дату по умолчанию
            DateBox.SelectedDate = DateTime.Now;
        }

        public AddEditReceipt(Поступления receipt) : this()
        {
            _isEditMode = true;
            _editingReceipt = receipt;
            LoadReceiptData();
            Title = "Редактирование поступления";
        }

        private void LoadData()
        {
            using (var db = new ShopContext())
            {
                GoodBox.ItemsSource = db.Ценник.ToList();
                SupplierBox.ItemsSource = db.Поставщик.ToList();
            }
        }

        private void LoadReceiptData()
        {
            if (_editingReceipt != null)
            {
                foreach (Ценник good in GoodBox.Items)
                {
                    if (good.КодТовара == _editingReceipt.КодТовара)
                    { GoodBox.SelectedItem = good; break; }
                }
                foreach (Поставщик supplier in SupplierBox.Items)
                {
                    if (supplier.КодПоставщика == _editingReceipt.КодПоставщика)
                    { SupplierBox.SelectedItem = supplier; break; }
                }
                CountBox.Text = _editingReceipt.КоличествоПоступило.ToString();
                DateBox.SelectedDate = _editingReceipt.ДатаПоступления;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (GoodBox.SelectedItem == null || SupplierBox.SelectedItem == null ||
                !int.TryParse(CountBox.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Заполните все поля корректно!");
                return;
            }

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    var receipt = db.Поступления.Find(_editingReceipt.НомерНакладной);
                    if (receipt != null)
                    {
                        receipt.КодТовара = (GoodBox.SelectedItem as Ценник).КодТовара;
                        receipt.КодПоставщика = (SupplierBox.SelectedItem as Поставщик).КодПоставщика;
                        receipt.КоличествоПоступило = count;
                        receipt.ДатаПоступления = DateBox.SelectedDate ?? DateTime.Now;
                    }
                }
                else
                {
                    var receipt = new Поступления
                    {
                        КодТовара = (GoodBox.SelectedItem as Ценник).КодТовара,
                        КодПоставщика = (SupplierBox.SelectedItem as Поставщик).КодПоставщика,
                        КоличествоПоступило = count,
                        ДатаПоступления = DateBox.SelectedDate ?? DateTime.Now
                    };
                    db.Поступления.Add(receipt);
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