using PromoAgency.Model;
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

namespace PromoAgency.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        PromoAgencyDBEntities db = new PromoAgencyDBEntities();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = db.Users
                .FirstOrDefault(u => u.Login == LoginBox.Text
                                  && u.Password == PasswordBox.Password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            if (user.Role == "Promoter")
            {
                new MainWindow(user.PromoterID.Value).Show();
            }
            else
            {
                MessageBox.Show("Заглушка для роли: " + user.Role);
            }

            this.Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegistrationWindow().Show();
        }
    }
}