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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        DBEntities db = new DBEntities();
        public AddPage()
        {
            InitializeComponent();
            UnitOfMeasurementsCb.ItemsSource = db.UnitOfMeasurements.ToList();
            SupplierCb.ItemsSource = db.Suppliers.ToList();
            ManufacturerCb.ItemsSource = db.Manufacturers.ToList();
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            try
            {
                Products products = new Products()
                {
                    ProductName = ProductNameTb.Text,
                    Articul = ArticulTb.Text,
                    UnitOfMeasurementID = ((UnitOfMeasurements)UnitOfMeasurementsCb.SelectedItem).UnitOfMeasurementID,
                    Price = int.Parse(PriceTb.Text),
                    SupplierID = ((Suppliers)SupplierCb.SelectedItem).SupplierID,
                    ManufacturerID = ((Manufacturers)ManufacturerCb.SelectedItem).ManufacturerID,
                    Discount = int.Parse(DiscountTb.Text),
                    QuantityInStock = int.Parse(QuantityInStockTb.Text),
                    Description = DescriptionTb.Text
                };

                db.Products.Add(products);
                db.SaveChanges();

                MessageBox.Show("Товар добавлен");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
