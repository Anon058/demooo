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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        DBEntities db = new DBEntities();
        public ProductPage()
        {
            InitializeComponent();
            productListView.ItemsSource = db.Products.ToList();
        }
        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
        private void HistoryClick(object sender, EventArgs e)
        {

        }
    }
}
