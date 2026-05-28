using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZooApp.Models;

namespace ZooApp.Pages
{
    public partial class EditProductAddPage : Page
    {
        private MyDbContext _db;
        Product _product;
        string _currentUserRole;
        public EditProductAddPage(MyDbContext myDbContext, string pageTitle, Product? product, string currentUserRole)
        {
            InitializeComponent();
            titleBlock.Text = pageTitle;
            _db = myDbContext;
            _currentUserRole = currentUserRole;
            new BitmapImage(new Uri("Images/default.png", UriKind.Relative));

            categoryBox.ItemsSource = _db.Categories.ToList();
            manufactureBox.ItemsSource = _db.Manufactures.ToList();
            supplierBox.ItemsSource = _db.Suppliers.ToList();
            unitBox.ItemsSource = _db.Units.ToList();

            _product = product;

            if (_product != null)
            {
                categoryBox.SelectedValue = product.CategoryId;
                supplierBox.SelectedValue = product.SupplierId;
                manufactureBox.SelectedValue = product.ManufactureId;
                unitBox.SelectedValue = product.UnitId;

                descriptionBox.Text = product.Description.ToString();
                nameBox.Text = product.Title.ToString();
                articleBox.Text = product.Article.ToString();
                amountBox.Text = product.Amount.ToString();
                priceBox.Text = product.Price.ToString();
                discountBox.Text = product.CurrentDiscount.ToString();
                maxDiscountBox.Text = product.MaxDiscount.ToString();
            }
        }

        private void saveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (categoryBox.SelectedValue == null ||
               supplierBox.SelectedValue == null ||
               manufactureBox.SelectedValue == null ||
               unitBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все справочники", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(amountBox.Text, out int amount))
            {
                MessageBox.Show("Неверное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!float.TryParse(priceBox.Text, out float price))
            {
                MessageBox.Show("Неверная цена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(discountBox.Text, out int currentDiscount))
            {
                MessageBox.Show("Неверная скидка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(maxDiscountBox.Text, out int maxDiscount))
            {
                MessageBox.Show("Неверная макс. скидка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var product = new Product
            {
                CategoryId = (int)categoryBox.SelectedValue,
                ManufactureId = (int)manufactureBox.SelectedValue,
                SupplierId = (int)supplierBox.SelectedValue,
                UnitId = (int)unitBox.SelectedValue,
                Title = nameBox.Text,
                Description = descriptionBox.Text,
                Article = articleBox.Text,
                Amount = amount,
                Price = price,
                CurrentDiscount = currentDiscount,
                MaxDiscount = maxDiscount
            };


            if (_product != null)
            {
                _product?.CategoryId = (int)categoryBox.SelectedValue;
                _product?.ManufactureId = (int)manufactureBox.SelectedValue;
                _product?.SupplierId = (int)supplierBox.SelectedValue;
                _product?.UnitId = (int)unitBox.SelectedValue;
                _product?.Title = nameBox.Text;
                _product?.Description = descriptionBox.Text;
                _product?.Article = articleBox.Text;
                _product?.Amount = amount;
                _product?.Price = price;
                _product?.CurrentDiscount = currentDiscount;
                _product?.MaxDiscount = maxDiscount;

                _db.SaveChanges();

            }
            else
            {
                _db.Products.Add(product);
                _db.SaveChanges();
            }
            ProductPage page = new(_db, _currentUserRole);
            NavigationService.Navigate(page);
        }

        private void goBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
