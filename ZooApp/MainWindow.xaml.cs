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
using ZooApp.Pages;

namespace ZooApp
{
    public partial class MainWindow : Window
    {
        private MyDbContext _dbContext = new MyDbContext();
        public MainWindow()
        {
            InitializeComponent();
            _dbContext.Database.EnsureCreated();
            var loginPage = new LoginPage(_dbContext);
            MainFrame.NavigationService.Navigate(loginPage);

            Icon = new BitmapImage(new Uri("Images/logo.png", UriKind.Relative));
            //Icon = new BitmapImage(new Uri(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images/logo.png")));
        }
    }
}
