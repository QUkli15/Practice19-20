using Models;
using System.Linq;
using System.Windows;

namespace Practice19_20
{
    public partial class AddEditGroup : Window
    {
        private Группы _editingGroup;
        private bool _isEditMode;

        // Конструктор для добавления новой группы
        public AddEditGroup()
        {
            InitializeComponent();
            _isEditMode = false;
            SaveBtn.Content = "Сохранить";
            Title = "Добавление группы";
        }

        // Конструктор для редактирования существующей группы
        public AddEditGroup(Группы group) : this()
        {
            _isEditMode = true;
            _editingGroup = group;
            LoadGroupData();
            SaveBtn.Content = "Обновить";
            Title = "Редактирование группы";
        }

        // Загрузка данных группы для редактирования
        private void LoadGroupData()
        {
            if (_editingGroup != null)
            {
                NameBox.Text = _editingGroup.НаименованиеГруппы;
            }
        }

        // Проверка ввода
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите наименование группы!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            if (NameBox.Text.Length > 50)
            {
                MessageBox.Show("Наименование группы не должно превышать 50 символов!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return false;
            }

            return true;
        }

        // Проверка на дубликат
        private bool IsDuplicate(string name, int? excludeId = null)
        {
            using (var db = new ShopContext())
            {
                var query = db.Группы.Where(g => g.НаименованиеГруппы.ToLower() == name.ToLower());
                if (excludeId.HasValue)
                    query = query.Where(g => g.КодГруппы != excludeId.Value);
                return query.Any();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            string groupName = NameBox.Text.Trim();

            // Проверка на дубликат
            if (IsDuplicate(groupName, _editingGroup?.КодГруппы))
            {
                MessageBox.Show("Группа с таким названием уже существует!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return;
            }

            using (var db = new ShopContext())
            {
                if (_isEditMode)
                {
                    // Редактирование существующей группы
                    var group = db.Группы.Find(_editingGroup.КодГруппы);
                    if (group != null)
                    {
                        group.НаименованиеГруппы = groupName;
                    }
                }
                else
                {
                    // Добавление новой группы
                    var group = new Группы
                    {
                        НаименованиеГруппы = groupName
                    };
                    db.Группы.Add(group);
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