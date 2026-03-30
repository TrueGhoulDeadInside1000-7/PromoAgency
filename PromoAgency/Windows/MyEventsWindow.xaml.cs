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
    /// Логика взаимодействия для MyEventsWindow.xaml
    /// </summary>
    public partial class MyEventsWindow : Window
    {
        PromoAgencyDBEntities db = new PromoAgencyDBEntities();
        int promoterId;

        public MyEventsWindow(int id)
        {
            InitializeComponent();
            promoterId = id;

            LoadFilter();
            LoadData();
        }

        void LoadFilter()
        {
            var types = db.EventTypes.ToList();
            types.Insert(0, new EventTypes { TypeName = "Все" });
            FilterTypeCMB.ItemsSource = types;
            FilterTypeCMB.DisplayMemberPath = "TypeName";
            FilterTypeCMB.SelectedIndex = 0;
        }

        void LoadData()
        {
            var query = db.PromoterEvents
                .Where(pe => pe.PromoterID == promoterId)
                .Select(pe => pe.Events)
                .AsQueryable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                query = query.Where(e => e.Name.Contains(SearchTB.Text));
            }

            // Фильтр
            if (FilterTypeCMB.SelectedItem is EventTypes selectedType
                && selectedType.TypeName != "Все")
            {
                query = query.Where(e => e.TypeID == selectedType.TypeID);
            }

            EventsLV.ItemsSource = query
                .OrderBy(e => e.StartDate)
                .ToList();
        }

        private void SearchTB_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadData();
        }

        private void FilterTypeCMB_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            LoadData();
        }
    }
}