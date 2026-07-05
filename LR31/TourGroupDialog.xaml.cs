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
    /// Логика взаимодействия для TourGroupDialog.xaml
    /// </summary>
    public partial class TourGroupDialog : Window
    {
        public TourGroups TourGroup { get; set; }

        public TourGroupDialog(List<Tours> tours, TourGroups group = null)
        {
            InitializeComponent();
            TourCombo.ItemsSource = tours;

            if (group != null)
            {
                TourGroup = group;
                NameBox.Text = group.Name;
                TourCombo.SelectedValue = group.TourId;
                DepartureDatePicker.SelectedDate = group.DepartureDate;
                ArrivalDatePicker.SelectedDate = group.ArrivalDate;
                TouristCountBox.Text = group.TouristCount.ToString();
            }
            else
            {
                TourGroup = new TourGroups();
                DepartureDatePicker.SelectedDate = DateTime.Today;
                ArrivalDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            }
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название группы");
                return;
            }

            TourGroup.Name = NameBox.Text;
            TourGroup.TourId = (int?)TourCombo.SelectedValue;
            TourGroup.DepartureDate = DepartureDatePicker.SelectedDate ?? DateTime.Today;
            TourGroup.ArrivalDate = ArrivalDatePicker.SelectedDate ?? DateTime.Today;
            if (int.TryParse(TouristCountBox.Text, out int count))
                TourGroup.TouristCount = count;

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
