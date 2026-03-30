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
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        PromoAgencyDBEntities db = new PromoAgencyDBEntities();

        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (db.Promoters.Any(p => p.Phone == PhoneBox.Text || p.Email == EmailBox.Text))
            {
                MessageBox.Show("Такой пользователь уже существует");
                return;
            }

            var promoter = new Promoters
            {
                FullName = NameBox.Text,
                Phone = PhoneBox.Text,
                Email = EmailBox.Text
            };

            db.Promoters.Add(promoter);
            db.SaveChanges();

            var user = new Users
            {
                Login = LoginBox.Text,
                Password = PasswordBox.Password,
                Role = "Promoter",
                PromoterID = promoter.PromoterID
            };

            db.Users.Add(user);
            db.SaveChanges();

            MessageBox.Show("Регистрация успешна");
            this.Close();
        }
    }
}