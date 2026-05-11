using Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Practice19_20
{
    public partial class GroupsWindow : Window
    {
        public GroupsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка данных
        void LoadData()
        {
            using (var db = new ShopContext())
            {
                GridGroups.ItemsSource = db.Группы.OrderBy(g => g.НаименованиеГруппы).ToList();
            }
        }

        // Добавление новой группы
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditGroup();
            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        // Редактирование выбранной группы
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GridGroups.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var group = GridGroups.SelectedItem as Группы;
            var editWindow = new AddEditGroup(group);
            if (editWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        // Удаление группы
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GridGroups.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var group = GridGroups.SelectedItem as Группы;

            // Проверяем, есть ли товары в этой группе
            using (var db = new ShopContext())
            {
                bool hasGoods = db.Ценник.Any(g => g.КодГруппы == group.КодГруппы);
                if (hasGoods)
                {
                    MessageBox.Show("Невозможно удалить группу, так как в ней есть товары!\n" +
                        "Сначала удалите или переместите товары из этой группы.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить группу \"{group.НаименованиеГруппы}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    db.Группы.Remove(group);
                    db.SaveChanges();
                    LoadData();

                    MessageBox.Show("Группа успешно удалена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // Двойной клик для редактирования
        private void GridGroups_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Edit_Click(sender, e);
        }
    }
}