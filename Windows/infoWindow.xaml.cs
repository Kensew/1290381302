using Bicycle1.DatabaseContext;
using Bicycle1.Pages;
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
using System.Windows.Shapes;

namespace Bicycle1.Windows
{
    /// <summary>
    /// Логика взаимодействия для infoWindow.xaml
    /// </summary>
    public partial class infoWindow : Window
    {
        public infoWindow()
        {
            InitializeComponent();

            var currentUser = CurrentUser.currentUser;

            FullNameTextBlock.Text =
                string.IsNullOrWhiteSpace(currentUser.FullName)
                    ? currentUser.Login
                    : currentUser.FullName;

            if (currentUser.ID_Role == 3 || currentUser.ID_Role == 0)
            {
                OrderButton.Visibility = Visibility.Collapsed;
            }

            OpenProductPage();
        }

        private void ProductButton_Click(object sender, RoutedEventArgs e)
        {
            OpenProductPage();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Orderinfo();
            Title = "МебельОрг - Заказы";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.currentUser = null;

            var mainWindow = new MainWindow();
            mainWindow.Show();

            Close();
        }

        private void OpenProductPage()
        {
            MainFrame.Content = new ProductInfo();
            Title = "МебельОрг - Товары";
        }
    }
}
