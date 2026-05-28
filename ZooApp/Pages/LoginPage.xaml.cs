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
using ZooApp.Models;

namespace ZooApp.Pages
{
    public partial class LoginPage : Page
    {
        private MyDbContext _dbContext;
        public LoginPage(MyDbContext myDbContext)
        {
            InitializeComponent();
            _dbContext = myDbContext;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var user = _dbContext.Users
                                       .Include(u => u.Role)
                                       .FirstOrDefault(u => u.Email == loginBox.Text);
            string password = passwordBox.Password;
            if (user != null && user.Password == password)
            {
                string? role = user.Role?.Name;
                MainPage mainPage = new MainPage(_dbContext, role);
                NavigationService.Navigate(mainPage);
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestLoginButton_Click(object sender, RoutedEventArgs e)
        {
            MainPage mainPage = new MainPage(_dbContext, "Гость");
            NavigationService.Navigate(mainPage);
        }
    }
}
