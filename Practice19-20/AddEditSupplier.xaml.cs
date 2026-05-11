using Models;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditSupplier : Window
    {
        private Поставщик _editingSupplier;
        private bool _isEditMode;

        public AddEditSupplier()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        public AddEditSupplier(Поставщик supplier) : this()
        {
            _isEditMode = true;
            _editingSupplier = supplier;
            LoadSupplierData();
            Title = "Редактирование поставщика";
        }

        private void LoadSupplierData()
        {
            if (_editingSupplier != null)
            {
                NameBox.Text = _editingSupplier.НаименованиеПоставщика;
                AddressBox.Text = _editingSupplier.Адрес;
                PhoneBox.Text = _editingSupplier.Телефон;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    var supplier = db.Поставщик.Find(_editingSupplier.КодПоставщика);
                    if (supplier != null)
                    {
                        supplier.НаименованиеПоставщика = NameBox.Text;
                        supplier.Адрес = AddressBox.Text;
                        supplier.Телефон = PhoneBox.Text;
                    }
                }
                else
                {
                    var supplier = new Поставщик
                    {
                        НаименованиеПоставщика = NameBox.Text,
                        Адрес = AddressBox.Text,
                        Телефон = PhoneBox.Text
                    };
                    db.Поставщик.Add(supplier);
                }
                db.SaveChanges();
            }

            DialogResult = true;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название поставщика!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
