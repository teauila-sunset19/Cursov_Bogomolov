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

namespace Cursov_Bogomolov
{
    /// <summary>
    /// Логика взаимодействия для TurePage.xaml
    /// </summary>
    public partial class TurePage : Page
    {
        public TurePage()
        {
            InitializeComponent();
            var currentServices = Ture_agenstEntities2.GetContext().Trip.ToList();
            ServiceListView.ItemsSource = currentServices;
            ComboType.SelectedIndex = 0;
            UpdateServices();
        }

        private void TboxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateServices();
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateServices();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateServices();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateServices();
        }
        private void UpdateServices()
        {
            var currentServices = Ture_agenstEntities2.GetContext().Trip.ToList();
            firstCount.Text = currentServices.Count.ToString();
            if (ComboType.SelectedIndex == 0)
            {
                
            }
            if (ComboType.SelectedIndex == 1)
            {
                currentServices = currentServices.Where(p => (p.Housing_category == "Эконом")).ToList();
            }
            if (ComboType.SelectedIndex == 2)
            {
                currentServices = currentServices.Where(p => (p.Housing_category == "Стандарт")).ToList();
            }
            if (ComboType.SelectedIndex == 3)
            {
                currentServices = currentServices.Where(p => (p.Housing_category == "Комфорт")).ToList();
            }
            if (ComboType.SelectedIndex == 4)
            {
                currentServices = currentServices.Where(p => (p.Housing_category == "Премиум")).ToList();
            }
            if (ComboType.SelectedIndex == 5)
            {
                currentServices = currentServices.Where(p => (p.Housing_category == "Люкс")).ToList();
            }
            currentServices = currentServices.Where(p => p.Trip_Name.ToLower().Contains(TboxSearch.Text.ToLower())).ToList();
            ServiceListView.ItemsSource = currentServices.ToList();
            if (RButtonDown.IsChecked.Value)
            {
                currentServices = currentServices.OrderByDescending(p => p.Trip_price).ToList();
            }
            if (RButtonUp.IsChecked.Value)
            {
                currentServices = currentServices.OrderBy(p => p.Trip_price).ToList();
            }
            ServiceListView.ItemsSource = currentServices;
            lastCount.Text= currentServices.Count.ToString();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Trip));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                Ture_agenstEntities2.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                ServiceListView.ItemsSource = Ture_agenstEntities2.GetContext().Trip.ToList();
                UpdateServices();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var currentService = (sender as Button).DataContext as Trip;
            var currentClientServices = Ture_agenstEntities2.GetContext().Travelpackage.ToList();
            currentClientServices = currentClientServices.Where(p => p.ID_Trip == currentService.ID_Trip).ToList();
            if (currentClientServices.Count != 0)
                MessageBox.Show("Невозможно выполнить удаление, так как существуют записи на эту услугу");
            else
            {
                if (MessageBox.Show("Вы точно хотите выполнить удаление?", "Внимание!", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        Ture_agenstEntities2.GetContext().Trip.Remove(currentService);
                        Ture_agenstEntities2.GetContext().SaveChanges();
                        ServiceListView.ItemsSource = Ture_agenstEntities2.GetContext().Trip.ToList();
                        UpdateServices();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }
                }
            }
        }

        private void Page_IsVisibleChanged_1(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
    }
}
