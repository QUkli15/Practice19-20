using Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Practice19_20
{
    public partial class GoodsWindow : Window
    {
        public GoodsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new ShopContext())
            {
                GridGoods.ItemsSource = db.Ценник
                    .Include(x => x.Группа)
                    .OrderBy(x => x.НаименованиеТовара)
                    .ToList();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditGood();
            if (addWindow.ShowDialog() == true)
                LoadData();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GridGoods.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для редактирования!", "Внимание");
                return;
            }

            var good = GridGoods.SelectedItem as Ценник;
            var editWindow = new AddEditGood(good);
            if (editWindow.ShowDialog() == true)
                LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GridGoods.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание");
                return;
            }

            var good = GridGoods.SelectedItem as Ценник;

            var result = MessageBox.Show($"Удалить товар \"{good.НаименованиеТовара}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new ShopContext())
                {
                    // Удаляем связанные записи
                    var receipts = db.Поступления.Where(r => r.КодТовара == good.КодТовара);
                    db.Поступления.RemoveRange(receipts);

                    var sales = db.Продажи.Where(s => s.КодТовара == good.КодТовара);
                    db.Продажи.RemoveRange(sales);

                    var stock = db.Остаток.FirstOrDefault(s => s.КодТовара == good.КодТовара);
                    if (stock != null)
                        db.Остаток.Remove(stock);

                    db.Ценник.Remove(good);
                    db.SaveChanges();
                }
                LoadData();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void GridGoods_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Edit_Click(sender, e);
        }
    }
}