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
    /// Логика взаимодействия для HotelDialog.xaml
    /// </summary>
    public partial class HotelDialog : Window
    {
        public Hotels Hotel { get; set; }

        public HotelDialog(Hotels hotel = null)
        {
            InitializeComponent();

            if (hotel != null)
            {
                Hotel = hotel;
                NameBox.Text = hotel.Name;
                CountryBox.Text = hotel.Country;
                CityBox.Text = hotel.City;
                AddressBox.Text = hotel.Address;
                CapacityBox.Text = hotel.Capacity.ToString();
                HotelTypeBox.Text = hotel.HotelType;
            }
            else
            {
                Hotel = new Hotels();
            }
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название отеля");
                return;
            }

            Hotel.Name = NameBox.Text;
            Hotel.Country = CountryBox.Text;
            Hotel.City = CityBox.Text;
            Hotel.Address = AddressBox.Text;
            if (int.TryParse(CapacityBox.Text, out int capacity))
                Hotel.Capacity = capacity;
            Hotel.HotelType = HotelTypeBox.Text;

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
