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

namespace LR31
{
    /// <summary>
    /// Логика взаимодействия для TourDialog.xaml
    /// </summary>
    public partial class TourDialog : Window
    {
        public Tours Tour { get; set; }

        public TourDialog(Tours tour = null)
        {
            InitializeComponent();

            if (tour != null)
            {
                Tour = tour;
                NameBox.Text = tour.Name;
                CountryBox.Text = tour.Country;
                CitiesBox.Text = tour.Cities;
                TransportBox.Text = tour.TransportType;
                MealBox.Text = tour.MealType;
                PriceBox.Text = tour.Price.ToString();
                AccommodationBox.Text = tour.AccommodationType;
            }
            else
            {
                Tour = new Tours();
            }
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название тура");
                return;
            }

            Tour.Name = NameBox.Text;
            Tour.Country = CountryBox.Text;
            Tour.Cities = CitiesBox.Text;
            Tour.TransportType = TransportBox.Text;
            Tour.MealType = MealBox.Text;
            if (decimal.TryParse(PriceBox.Text, out decimal price))
                Tour.Price = price;
            Tour.AccommodationType = AccommodationBox.Text;

            DialogResult = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
