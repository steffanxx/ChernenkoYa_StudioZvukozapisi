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

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для AutoPage.xaml
    /// </summary>
    public partial class AutoPage : Page
    {
        public AutoPage()
        {
            InitializeComponent();
        }

        private void GuestLogin_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу клиента
            NavigationService.Navigate(new ClientPage());
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Проверка логина/пароля (заглушка)
            if (loginTextBox.Text == "admin" && passwordTextBox.Text == "123")
            {
                MessageBox.Show("Успешный вход!");
                // NavigationService.Navigate(new AdminPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }
    }
}
