using Models;
using System.Windows;

namespace Practice19_20
{
    public partial class SupplyReportWindow : Window
    {
        public SupplyReportWindow()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            using (var db = new ShopContext())
            {
                SupplyGrid.ItemsSource = db.GetSupplyInfo();
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}
