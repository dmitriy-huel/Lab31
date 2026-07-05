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
    /// Логика взаимодействия для SalesRecordDialog.xaml
    /// </summary>
    public partial class SalesRecordDialog : Window
    {
        public SalesRecords SalesRecord { get; set; }

        public SalesRecordDialog(List<TourGroups> groups, List<Hotels> hotels, SalesRecords record = null)
        {
            InitializeComponent();
            GroupCombo.ItemsSource = groups;
            HotelCombo.ItemsSource = hotels;

            if (record != null)
            {
                SalesRecord = record;
                GroupCombo.SelectedValue = record.TourGroupId;
                HotelCombo.SelectedValue = record.HotelId;
                SaleDatePicker.SelectedDate = record.SaleDate;
                TotalCostBox.Text = record.TotalCost.ToString();
            }
            else
            {
                SalesRecord = new SalesRecords();
                SaleDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (GroupCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите тургруппу");
                return;
            }

            if (HotelCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите отель");
                return;
            }

            SalesRecord.TourGroupId = (int?)GroupCombo.SelectedValue;
            SalesRecord.HotelId = (int?)HotelCombo.SelectedValue;
            SalesRecord.SaleDate = SaleDatePicker.SelectedDate ?? DateTime.Today;
            if (decimal.TryParse(TotalCostBox.Text, out decimal cost))
                SalesRecord.TotalCost = cost;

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
