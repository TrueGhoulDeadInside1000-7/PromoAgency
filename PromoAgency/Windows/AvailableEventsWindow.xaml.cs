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
    /// Логика взаимодействия для AvailableEventsWindow.xaml
    /// </summary>
    public partial class AvailableEventsWindow : Window
    {
        PromoAgencyDBEntities db = new PromoAgencyDBEntities();
        int promoterId;

        public AvailableEventsWindow(int id)
        {
            InitializeComponent();
            promoterId = id;
            LoadData();
        }

        void LoadData()
        {
            var query = db.Events
                .Where(e => e.StartDate > System.DateTime.Now &&
                       e.PromoterEvents.Count < e.RequiredPromoters);

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                query = query.Where(e => e.Name.Contains(SearchTB.Text));
            }

            DataGrid.ItemsSource = query
                .OrderBy(e => e.StartDate)
                .ToList();
        }

        private void SearchTB_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadData();
        }

        private void Join_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите акцию");
                return;
            }

            var selected = DataGrid.SelectedItem as Events;

            if (db.PromoterEvents.Any(pe => pe.EventID == selected.EventID &&
                                           pe.PromoterID == promoterId))
            {
                MessageBox.Show("Вы уже записаны");
                return;
            }

            db.PromoterEvents.Add(new PromoterEvents
            {
                PromoterID = promoterId,
                EventID = selected.EventID
            });

            db.SaveChanges();

            MessageBox.Show("Успешно записаны");
            LoadData();
        }
    }
}