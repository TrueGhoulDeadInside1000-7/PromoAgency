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
    /// Логика взаимодействия для FinesWindow.xaml
    /// </summary>
    public partial class FinesWindow : Window
    {
        PromoAgencyDBEntities db = new PromoAgencyDBEntities();
        int promoterId;

        public FinesWindow(int id)
        {
            InitializeComponent();
            promoterId = id;
            LoadData();
        }

        void LoadData()
        {
            var fines = db.Fines
                .Where(f => f.PromoterID == promoterId)
                .Select(f => new
                {
                    f.Events.Name,
                    f.Amount,
                    f.Description
                })
                .ToList();

            FinesLV.ItemsSource = fines;
        }

        private void Sum_Click(object sender, RoutedEventArgs e)
        {
            var sum = db.Fines
                .Where(f => f.PromoterID == promoterId)
                .Sum(f => (decimal?)f.Amount) ?? 0;

            MessageBox.Show("Общая сумма штрафов: " + sum);
        }
    }
}