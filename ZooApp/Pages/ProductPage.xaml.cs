using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

    public partial class ProductPage : Page
    {
        private MyDbContext _db = new MyDbContext();
        private string _defaultImg = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "default.png");
        private string _currentUserRole;
        public ProductPage(MyDbContext myDbContext, string currentUserRole)
        {
            InitializeComponent();
            _currentUserRole = currentUserRole;
            if (currentUserRole == "Администратор")
            { 
                addButton.Visibility = Visibility.Visible;
                sortPanel.Visibility = Visibility.Visible;
            }
            if (currentUserRole == "Менеджер") sortPanel.Visibility = Visibility.Visible;
            LoadData();
            LoadFilterData();
            
        }

        public void LoadFilterData()
        {
            var suppliers = _db.Suppliers.ToList();
            suppliers.Insert(0, new Supplier { Id = 0, Name = "Все поставщики" });
            supplierSortBox.ItemsSource = suppliers;
            supplierSortBox.SelectedIndex = 0;

            sortBox.ItemsSource = new List<string>{ "По возврастанию", "По убыванию"};


        }

        public void LoadData()
        {
            var query = _db.Products
                .Include(p => p.Manufacture)
                .Include(p => p.Supplier)
                .ToList();
            ProductList.Children.Clear();
            var allProducts = _db.Products
                .Include(p => p.Manufacture)
                .Include(p => p.Supplier)
                .ToList();

            if (allProducts != null)
            {
                foreach (var product in allProducts)
                {
                    ProductCard card = new ProductCard(_db, _currentUserRole);
                    if (product.ImagePath != null && product.ImagePath != "")
                    {
                        var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);
                        if (File.Exists(imagePath))
                        {
                            product.ImagePath = imagePath;
                        } else {
                            product.ImagePath = _defaultImg;
                        }
                    } else {
                        product.ImagePath = _defaultImg;
                    }

                    card.DataContext = product;
                    ProductList.Children.Add(card);
                }
            }
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            EditProductAddPage page = new EditProductAddPage(_db, "Добавить продукт", null, _currentUserRole);
            NavigationService.Navigate(page);
        }


        private void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ProductList.Children.Clear();
            var allProducts = _db.Products
                .Include(p => p.Manufacture)
                .Include(p => p.Supplier)
                .Where(p => p.Article.Contains(searchBox.SelectedText));
            foreach (var product in allProducts)
            {
                ProductCard card = new ProductCard(_db, _currentUserRole);
                if (product.ImagePath != null && product.ImagePath != "")
                {
                    var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);
                    if (File.Exists(imagePath))
                    {
                        product.ImagePath = imagePath;
                    }
                    else
                    {
                        product.ImagePath = _defaultImg;
                    }
                }
                else
                {
                    product.ImagePath = _defaultImg;
                }

                card.DataContext = product;
                ProductList.Children.Add(card);
            }
        }

        private void sortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sortBox.SelectedValue.ToString() == "По возрастанию")
            {
                var allProducts = _db.Products.Include(p => p.Supplier).OrderBy(p => p.Amount).ToList();
                foreach (var product in allProducts)
                {
                    ProductCard card = new ProductCard(_db, _currentUserRole);
                    if (product.ImagePath != null && product.ImagePath != "")
                    {
                        var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);
                        if (File.Exists(imagePath))
                        {
                            product.ImagePath = imagePath;
                        }
                        else
                        {
                            product.ImagePath = _defaultImg;
                        }
                    }
                    else
                    {
                        product.ImagePath = _defaultImg;
                    }

                    card.DataContext = product;
                    ProductList.Children.Add(card);
                }
            }
            else if (sortBox.SelectedValue.ToString() == "По убыванию")
            {
                var allProducts = _db.Products.Include(p => p.Supplier).OrderByDescending(p => p.Amount).ToList();
                foreach (var product in allProducts)
                {
                    ProductCard card = new ProductCard(_db, _currentUserRole);
                    if (product.ImagePath != null && product.ImagePath != "")
                    {
                        var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);
                        if (File.Exists(imagePath))
                        {
                            product.ImagePath = imagePath;
                        }
                        else
                        {
                            product.ImagePath = _defaultImg;
                        }
                    }
                    else
                    {
                        product.ImagePath = _defaultImg;
                    }

                    card.DataContext = product;
                    ProductList.Children.Add(card);
                }
            }
            else
            {
                var allProducts = _db.Products.Include(p => p.Supplier).ToList();
                foreach (var product in allProducts)
                {
                    ProductCard card = new ProductCard(_db, _currentUserRole);
                    if (product.ImagePath != null && product.ImagePath != "")
                    {
                        var imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);
                        if (File.Exists(imagePath))
                        {
                            product.ImagePath = imagePath;
                        }
                        else
                        {
                            product.ImagePath = _defaultImg;
                        }
                    }
                    else
                    {
                        product.ImagePath = _defaultImg;
                    }

                    card.DataContext = product;
                    ProductList.Children.Add(card);
                }
            }
        }

        private void supplierSortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //var allProducts = _db.Products.Where()
            //supplierSortBox.SelectedValue
        }
    }
}
