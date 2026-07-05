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
    /// Логика взаимодействия для TouristDialog.xaml
    /// </summary>
    public partial class TouristDialog : Window
    {
        public Tourists Tourist { get; set; }

        public TouristDialog(Tourists tourist = null)
        {
            InitializeComponent();

            if (tourist != null)
            {
                Tourist = tourist;
                FullNameBox.Text = tourist.FullName;
                PassportBox.Text = tourist.PassportData;
                if (tourist.Gender == "М") GenderBox.SelectedIndex = 0;
                else if (tourist.Gender == "Ж") GenderBox.SelectedIndex = 1;
                AgeBox.Text = tourist.Age.ToString();
                HasChildrenBox.IsChecked = tourist.HasChildren;
            }
            else
            {
                Tourist = new Tourists();
            }
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            Tourist.FullName = FullNameBox.Text;
            Tourist.PassportData = PassportBox.Text;
            Tourist.Gender = (GenderBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (int.TryParse(AgeBox.Text, out int age))
                Tourist.Age = age;
            Tourist.HasChildren = HasChildrenBox.IsChecked ?? false;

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
