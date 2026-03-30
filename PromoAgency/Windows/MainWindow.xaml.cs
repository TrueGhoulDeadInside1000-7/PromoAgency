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
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int promoterId;

        public MainWindow(int id)
        {
            InitializeComponent();
            promoterId = id;
        }

        private void MyEvents_Click(object sender, RoutedEventArgs e)
        {
            new MyEventsWindow(promoterId).Show();
        }

        private void Available_Click(object sender, RoutedEventArgs e)
        {
            new AvailableEventsWindow(promoterId).Show();
        }

        private void Fines_Click(object sender, RoutedEventArgs e)
        {
            new FinesWindow(promoterId).Show();
        }
    }
}
