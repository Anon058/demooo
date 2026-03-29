using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace demooo
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        DBEntities db = new DBEntities();
        public AdminPage()
        {
            InitializeComponent();
            adminListView.ItemsSource = db.Products.ToList();
            LoadCategories();
            LoadSuppliers();
        }

        private void HistoryClick(object sender, EventArgs e)
        {

        }
        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void Category_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = CategoryCb.SelectedItem as Categories;
            if(selectedItem != null)
            {
                var products = db.Products.Where(p => p.CategoryID == selectedItem.CategoryID).ToList();
                adminListView.ItemsSource = products;
            }

        }
        private void LoadCategories()
        {
            var categories = db.Categories.ToList();

            CategoryCb.ItemsSource = categories;
        }

        private void Supplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = SupplierCb.SelectedItem as Suppliers;
            if (selectedItem != null)
            {
                var products = db.Products.Where(p => p.SupplierID == selectedItem.SupplierID).ToList();

                adminListView.ItemsSource = products;

            }

        }
        private void LoadSuppliers()
        {
            var suppliers = db.Suppliers.ToList();

            SupplierCb.ItemsSource = suppliers;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            StaticObjects.desktopFrame.Navigate(new AddPage());
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = adminListView.SelectedItem as Products;

            if(selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления.");
                return;
            }

            db.Products.Remove(selectedProduct);
            db.SaveChanges();
            MessageBox.Show("Товар удален");
        }
    }
}
