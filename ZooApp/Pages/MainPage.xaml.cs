using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace ZooApp.Pages
{
    public partial class MainPage : Page
    {
        private MyDbContext _dbContext;
        private string _currentUserRole;
        public MainPage(MyDbContext myDbContext, string currentUserRole)
        {
            InitializeComponent();

            currentRoleBox.Text = currentUserRole;
            _currentUserRole = currentUserRole;
            _dbContext = myDbContext;
            var productPage = new ProductPage(myDbContext, currentUserRole);
            UserFrame.Navigate(productPage);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.RemoveBackEntry();
            var loginPage = new LoginPage(_dbContext);
            NavigationService.Navigate(loginPage);
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserFrame.CanGoBack) UserFrame.RemoveBackEntry();
            var productPage = new ProductPage(_dbContext, _currentUserRole);
            UserFrame.Navigate(productPage);
        }
    }
}
