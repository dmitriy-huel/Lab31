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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;

namespace LR31
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TourAgencyDBEntities db;
        private int currentTab = 0;

        public MainWindow()
        {
            InitializeComponent();
            db = new TourAgencyDBEntities();
            LoadCurrentTab();
        }

        private void LoadCurrentTab()
        {
            switch (currentTab)
            {
                case 0:
                    TouristsGrid.ItemsSource = db.Tourists.ToList();
                    StatusText.Text = $"Туристов: {db.Tourists.Count()}";
                    break;
                case 1:
                    ToursGrid.ItemsSource = db.Tours.ToList();
                    StatusText.Text = $"Туров: {db.Tours.Count()}";
                    break;
                case 2:
                    GroupsGrid.ItemsSource = db.TourGroups.ToList();
                    StatusText.Text = $"Групп: {db.TourGroups.Count()}";
                    break;
                case 3:
                    HotelsGrid.ItemsSource = db.Hotels.ToList();
                    StatusText.Text = $"Отелей: {db.Hotels.Count()}";
                    break;
                case 4:
                    SalesGrid.ItemsSource = db.SalesRecords.ToList();
                    StatusText.Text = $"Продаж: {db.SalesRecords.Count()}";
                    break;
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            currentTab = MainTabControl.SelectedIndex;
            LoadCurrentTab();
            SearchBox.Text = "";
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (currentTab != 0) return;

            if (string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                TouristsGrid.ItemsSource = db.Tourists.ToList();
                StatusText.Text = $"Туристов: {db.Tourists.Count()}";
            }
            else
            {
                var filtered = db.Tourists
                    .Where(t => t.FullName.Contains(SearchBox.Text))
                    .ToList();
                TouristsGrid.ItemsSource = filtered;
                StatusText.Text = $"Найдено: {filtered.Count()}";
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTab)
            {
                case 0:
                    var touristDialog = new TouristDialog();
                    if (touristDialog.ShowDialog() == true)
                    {
                        db.Tourists.Add(touristDialog.Tourist);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 1:
                    var tourDialog = new TourDialog();
                    if (tourDialog.ShowDialog() == true)
                    {
                        db.Tours.Add(tourDialog.Tour);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 2:
                    var tours = db.Tours.ToList();
                    var groupDialog = new TourGroupDialog(tours);
                    if (groupDialog.ShowDialog() == true)
                    {
                        db.TourGroups.Add(groupDialog.TourGroup);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 3:
                    var hotelDialog = new HotelDialog();
                    if (hotelDialog.ShowDialog() == true)
                    {
                        db.Hotels.Add(hotelDialog.Hotel);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 4:
                    var groups = db.TourGroups.ToList();
                    var hotels = db.Hotels.ToList();
                    var saleDialog = new SalesRecordDialog(groups, hotels);
                    if (saleDialog.ShowDialog() == true)
                    {
                        db.SalesRecords.Add(saleDialog.SalesRecord);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTab)
            {
                case 0:
                    var selectedTourist = TouristsGrid.SelectedItem as Tourists;
                    if (selectedTourist == null) { MessageBox.Show("Выберите туриста"); return; }
                    var touristDialog = new TouristDialog(selectedTourist);
                    if (touristDialog.ShowDialog() == true)
                    {
                        db.Entry(selectedTourist).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 1:
                    var selectedTour = ToursGrid.SelectedItem as Tours;
                    if (selectedTour == null) { MessageBox.Show("Выберите тур"); return; }
                    var tourDialog = new TourDialog(selectedTour);
                    if (tourDialog.ShowDialog() == true)
                    {
                        db.Entry(selectedTour).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 2:
                    var selectedGroup = GroupsGrid.SelectedItem as TourGroups;
                    if (selectedGroup == null) { MessageBox.Show("Выберите группу"); return; }
                    var tours = db.Tours.ToList();
                    var groupDialog = new TourGroupDialog(tours, selectedGroup);
                    if (groupDialog.ShowDialog() == true)
                    {
                        db.Entry(selectedGroup).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 3:
                    var selectedHotel = HotelsGrid.SelectedItem as Hotels;
                    if (selectedHotel == null) { MessageBox.Show("Выберите отель"); return; }
                    var hotelDialog = new HotelDialog(selectedHotel);
                    if (hotelDialog.ShowDialog() == true)
                    {
                        db.Entry(selectedHotel).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 4:
                    var selectedSale = SalesGrid.SelectedItem as SalesRecords;
                    if (selectedSale == null) { MessageBox.Show("Выберите продажу"); return; }
                    var groups = db.TourGroups.ToList();
                    var hotels = db.Hotels.ToList();
                    var saleDialog = new SalesRecordDialog(groups, hotels, selectedSale);
                    if (saleDialog.ShowDialog() == true)
                    {
                        db.Entry(selectedSale).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            switch (currentTab)
            {
                case 0:
                    var selected = TouristsGrid.SelectedItem as Tourists;
                    if (selected == null) { MessageBox.Show("Выберите туриста"); return; }
                    if (MessageBox.Show($"Удалить {selected.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        db.Tourists.Remove(selected);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 1:
                    var selectedTour = ToursGrid.SelectedItem as Tours;
                    if (selectedTour == null) { MessageBox.Show("Выберите тур"); return; }
                    if (MessageBox.Show($"Удалить {selectedTour.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        db.Tours.Remove(selectedTour);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 2:
                    var selectedGroup = GroupsGrid.SelectedItem as TourGroups;
                    if (selectedGroup == null) { MessageBox.Show("Выберите группу"); return; }
                    if (MessageBox.Show($"Удалить {selectedGroup.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        db.TourGroups.Remove(selectedGroup);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 3:
                    var selectedHotel = HotelsGrid.SelectedItem as Hotels;
                    if (selectedHotel == null) { MessageBox.Show("Выберите отель"); return; }
                    if (MessageBox.Show($"Удалить {selectedHotel.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        db.Hotels.Remove(selectedHotel);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
                case 4:
                    var selectedSale = SalesGrid.SelectedItem as SalesRecords;
                    if (selectedSale == null) { MessageBox.Show("Выберите продажу"); return; }
                    if (MessageBox.Show($"Удалить продажу?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        db.SalesRecords.Remove(selectedSale);
                        db.SaveChanges();
                        LoadCurrentTab();
                    }
                    break;
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadCurrentTab();
        }
    }
}
