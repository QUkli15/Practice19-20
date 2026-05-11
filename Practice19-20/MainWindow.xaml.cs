using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Practice19_20
{
    public partial class MainWindow : Window
    {
        enum Mode { Goods, Receipts, Sales, Stock }
        Mode currentMode;

        public MainWindow()
        {
            InitializeComponent();
            LoadFilters();
            currentMode = Mode.Goods;
            LoadGoods();
        }

        // Открытие окна групп
        private void ShowGroups_Click(object sender, RoutedEventArgs e)
        {
            var groupsWindow = new GroupsWindow();
            groupsWindow.Owner = this;
            groupsWindow.ShowDialog();
            LoadFilters();
            RefreshMode();
        }

        // Переключение на товары
        private void ShowGoods_Click(object sender, RoutedEventArgs e)
        {
            currentMode = Mode.Goods;
            LoadGoods();
        }

        private void ShowReceipts_Click(object sender, RoutedEventArgs e)
        {
            currentMode = Mode.Receipts;
            LoadReceipts();
        }

        private void ShowSales_Click(object sender, RoutedEventArgs e)
        {
            currentMode = Mode.Sales;
            LoadSales();
        }

        private void ShowStock_Click(object sender, RoutedEventArgs e)
        {
            currentMode = Mode.Stock;
            LoadStock();
        }

        // Загрузка данных
        void LoadGoods()
        {
            using (var db = new ShopContext())
            {
                SetupGoodsColumns();
                var data = db.Ценник.Include(x => x.Группа).ToList();
                GridMain.ItemsSource = data;
            }
        }

        void LoadReceipts()
        {
            using (var db = new ShopContext())
            {
                SetupReceiptsColumns();
                var data = db.Поступления.Include(x => x.Товар).Include(x => x.Поставщик).ToList();
                GridMain.ItemsSource = data;
            }
        }

        void LoadSales()
        {
            using (var db = new ShopContext())
            {
                SetupSalesColumns();
                var data = db.Продажи.Include(x => x.Товар).ToList();
                GridMain.ItemsSource = data;
            }
        }

        void LoadStock()
        {
            using (var db = new ShopContext())
            {
                SetupStockColumns();
                var data = db.Остаток.Include(x => x.Товар).ToList();
                GridMain.ItemsSource = data;
            }
        }

        void SetupGoodsColumns()
        {
            GridMain.Columns.Clear();
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new Binding("КодТовара"), Width = 80 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new Binding("НаименованиеТовара"), Width = 250 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Группа", Binding = new Binding("Группа.НаименованиеГруппы"), Width = 150 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Ед. изм.", Binding = new Binding("ЕдИзмерения"), Width = 100 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new Binding("Цена"), Width = 120 });
        }

        void SetupReceiptsColumns()
        {
            GridMain.Columns.Clear();
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Товар", Binding = new Binding("Товар.НаименованиеТовара"), Width = 250 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Поставщик", Binding = new Binding("Поставщик.НаименованиеПоставщика"), Width = 200 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new Binding("ДатаПоступления"), Width = 120 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new Binding("КоличествоПоступило"), Width = 100 });
        }

        void SetupSalesColumns()
        {
            GridMain.Columns.Clear();
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Товар", Binding = new Binding("Товар.НаименованиеТовара"), Width = 300 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new Binding("ДатаПродажи"), Width = 120 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new Binding("КоличествоПродано"), Width = 100 });
        }

        void SetupStockColumns()
        {
            GridMain.Columns.Clear();
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Товар", Binding = new Binding("Товар.НаименованиеТовара"), Width = 350 });
            GridMain.Columns.Add(new DataGridTextColumn { Header = "Остаток", Binding = new Binding("ОстатокНаКонецНедели"), Width = 150 });
        }

        void LoadFilters()
        {
            using (var db = new ShopContext())
            {
                var groups = db.Группы.ToList();
                groups.Insert(0, new Группы { КодГруппы = 0, НаименованиеГруппы = "Все группы" });
                GroupFilter.ItemsSource = groups;
                GroupFilter.SelectedIndex = 0;
                GroupFilter.DisplayMemberPath = "НаименованиеГруппы";

                var suppliers = db.Поставщик.ToList();
                suppliers.Insert(0, new Поставщик { КодПоставщика = 0, НаименованиеПоставщика = "Все поставщики" });
                SupplierFilter.ItemsSource = suppliers;
                SupplierFilter.SelectedIndex = 0;
                SupplierFilter.DisplayMemberPath = "НаименованиеПоставщика";
            }
        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            GroupFilter.SelectedIndex = 0;
            SupplierFilter.SelectedIndex = 0;
            DateFrom.SelectedDate = null;
            DateTo.SelectedDate = null;
            RefreshMode();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => RefreshMode();
        private void FilterChanged(object sender, EventArgs e) => RefreshMode();

        void RefreshMode()
        {
            switch (currentMode)
            {
                case Mode.Goods: LoadGoods(); break;
                case Mode.Receipts: LoadReceipts(); break;
                case Mode.Sales: LoadSales(); break;
                case Mode.Stock: LoadStock(); break;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            switch (currentMode)
            {
                case Mode.Goods: new AddEditGood().ShowDialog(); LoadGoods(); break;
                case Mode.Receipts: new AddEditReceipt().ShowDialog(); LoadReceipts(); break;
                case Mode.Sales: new AddEditSale().ShowDialog(); LoadSales(); break;
                case Mode.Stock: new AddEditStock().ShowDialog(); LoadStock(); break;
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GridMain.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для редактирования!");
                return;
            }
            switch (currentMode)
            {
                case Mode.Goods:
                    new AddEditGood(GridMain.SelectedItem as Ценник).ShowDialog();
                    LoadGoods(); break;
                case Mode.Receipts:
                    new AddEditReceipt(GridMain.SelectedItem as Поступления).ShowDialog();
                    LoadReceipts(); break;
                case Mode.Sales:
                    new AddEditSale(GridMain.SelectedItem as Продажи).ShowDialog();
                    LoadSales(); break;
                case Mode.Stock:
                    new AddEditStock(GridMain.SelectedItem as Остаток).ShowDialog();
                    LoadStock(); break;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GridMain.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления!");
                return;
            }
            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;
            using (var db = new ShopContext())
            {
                switch (currentMode)
                {
                    case Mode.Goods:
                        var good = GridMain.SelectedItem as Ценник;
                        if (good != null)
                        {
                            db.Поступления.RemoveRange(db.Поступления.Where(r => r.КодТовара == good.КодТовара));
                            db.Продажи.RemoveRange(db.Продажи.Where(s => s.КодТовара == good.КодТовара));
                            var stock = db.Остаток.FirstOrDefault(s => s.КодТовара == good.КодТовара);
                            if (stock != null) db.Остаток.Remove(stock);
                            db.Ценник.Remove(good);
                        }
                        break;
                    case Mode.Receipts: db.Поступления.Remove(GridMain.SelectedItem as Поступления); break;
                    case Mode.Sales: db.Продажи.Remove(GridMain.SelectedItem as Продажи); break;
                    case Mode.Stock: db.Остаток.Remove(GridMain.SelectedItem as Остаток); break;
                }
                db.SaveChanges();
            }
            RefreshMode();
        }

        private void GridMain_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Edit_Click(sender, e);

        // Отчеты
        private void ShowSupplyReport_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShopContext())
            {
                var query = from receipt in db.Поступления
                            join supplier in db.Поставщик on receipt.КодПоставщика equals supplier.КодПоставщика
                            join good in db.Ценник on receipt.КодТовара equals good.КодТовара
                            orderby receipt.ДатаПоступления descending
                            select new { Поставщик = supplier.НаименованиеПоставщика, Товар = good.НаименованиеТовара, Дата = receipt.ДатаПоступления, Количество = receipt.КоличествоПоступило };
                ShowReportWindow(query.ToList(), "Отчет по поставкам");
            }
        }

        private void ShowMonthlySalesReport_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShopContext())
            {
                var query = from sale in db.Продажи
                            join good in db.Ценник on sale.КодТовара equals good.КодТовара
                            where sale.ДатаПродажи.Year == DateTime.Now.Year && sale.ДатаПродажи.Month == DateTime.Now.Month
                            group sale by good.НаименованиеТовара into g
                            select new { Товар = g.Key, ВсегоПродано = g.Sum(s => s.КоличествоПродано) };
                ShowReportWindow(query.OrderByDescending(x => x.ВсегоПродано).ToList(), $"Продажи за {DateTime.Now:MMMM yyyy}");
            }
        }

        private void ShowTopProducts_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ShopContext())
            {
                var query = db.Продажи
                    .GroupBy(s => s.Товар.НаименованиеТовара)
                    .Select(g => new { Товар = g.Key, ВсегоПродано = g.Sum(s => s.КоличествоПродано) })
                    .OrderByDescending(x => x.ВсегоПродано)
                    .Take(5);
                ShowReportWindow(query.ToList(), "Топ-5 товаров");
            }
        }

        private void ShowReportWindow(object data, string title)
        {
            var reportWindow = new Window
            {
                Title = title,
                Width = 800,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this
            };

            var grid = new DataGrid
            {
                AutoGenerateColumns = true,
                Margin = new Thickness(10),
                AlternatingRowBackground = System.Windows.Media.Brushes.LightGray,
                RowHeight = 35
            };

            // Проверяем, можно ли преобразовать data в IEnumerable
            if (data is System.Collections.IEnumerable enumerable)
            {
                grid.ItemsSource = enumerable;
            }

            reportWindow.Content = grid;
            reportWindow.ShowDialog();
        }
    }
}