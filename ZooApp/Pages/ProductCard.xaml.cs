using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using ZooApp.Models;

namespace ZooApp.Pages
{
    public partial class ProductCard : UserControl
    {
        MyDbContext _db = new MyDbContext();
        Product? _product;
        string _currentUserRole;
        public ProductCard(MyDbContext myDbContext, string currentUserRole = "Гость")
        {
            InitializeComponent();
            _db = myDbContext;
            _currentUserRole = currentUserRole;
            if (_currentUserRole == "Администратор")
            {
                adminStackPanel.Visibility = Visibility.Visible;
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _product = (Product)DataContext;

            if (_product.CurrentDiscount > 4)
            {
                currentDiscountBox.Background = new SolidColorBrush(Colors.Yellow);
                this.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
            } else { this.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7FFF00")); }

            if (_product.CurrentDiscount != null && _product.CurrentDiscount > 0)
            {
                float newPrice = (_product.Price * (100 - Convert.ToInt32(_product.CurrentDiscount)) / 100);
                priceText.Text = $"Цена со скидкой: {newPrice} руб.";
            }

        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            EditProductAddPage page = new(_db, $"Редактирование продукта №{_product.Id}", _product, _currentUserRole);
            NavigationService.GetNavigationService(this).Navigate(page);
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            var product = _db.Products.Find(_product.Id);
            if (product != null)
            _db.Products.Remove(product);
            _db.SaveChanges();
            NavigationService.GetNavigationService(this).Refresh();
            ProductPage page = new(_db, _currentUserRole);
            NavigationService.GetNavigationService(this).Navigate(page);
        }
    }
}
