using Microsoft.Win32;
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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Trip currentTrip = new Trip();
        public AddEditPage(Trip SelectedService)
        {
            InitializeComponent();
            if (SelectedService != null)
                currentTrip = SelectedService;
            DataContext = currentTrip;
            ComboTyp.SelectedIndex = 0;
            ComboTransport.SelectedIndex = 0;
            ComboFood.SelectedIndex = 0;
            if (currentTrip.Housing_category == "Эконом") 
                ComboTyp.SelectedIndex = 1;
            if (currentTrip.Housing_category == "Стандарт")
                ComboTyp.SelectedIndex = 2;
            if (currentTrip.Housing_category == "Комфорт")
                ComboTyp.SelectedIndex = 3;
            if (currentTrip.Housing_category == "Премиум")
                ComboTyp.SelectedIndex = 4;
            if (currentTrip.Housing_category == "Люкс")
                ComboTyp.SelectedIndex = 5;
            if (currentTrip.Type_food == "Полный")
                ComboFood.SelectedIndex = 1;
            if (currentTrip.Type_food == "Завтрак")
                ComboFood.SelectedIndex = 2;
            if (currentTrip.Type_food == "Разовое")
                ComboFood.SelectedIndex = 3;
            if (currentTrip.Type_food == "Дегустация")
                ComboFood.SelectedIndex = 4;
            if (currentTrip.Type_food == "Нет")
                ComboFood.SelectedIndex = 5;
            if (currentTrip.Transport == "Автобус")
                ComboTransport.SelectedIndex = 1;
            if (currentTrip.Transport == "Самолет")
                ComboTransport.SelectedIndex = 2;
            if (currentTrip.Transport == "Корабль")
                ComboTransport.SelectedIndex = 3;
            if (currentTrip.Transport == "Поезд")
                ComboTransport.SelectedIndex = 4;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(currentTrip.Trip_Name))
                errors.AppendLine("Укажите название тура");
            if (currentTrip.Trip_price <= 0)
                errors.AppendLine("Укажите стоимость");
            if (ComboTyp.SelectedIndex == 0)
                errors.AppendLine("Укажите тип жилья");
            if (ComboFood.SelectedIndex == 0)
                errors.AppendLine("Укажите питания");
            if (ComboTransport.SelectedIndex == 0)
                errors.AppendLine("Укажите транспорт");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            if (ComboTyp.SelectedIndex == 1)
                currentTrip.Housing_category = "Эконом";
            if (ComboTyp.SelectedIndex == 2)
                currentTrip.Housing_category = "Стандарт";
            if (ComboTyp.SelectedIndex == 3)
                currentTrip.Housing_category = "Комфорт";
            if (ComboTyp.SelectedIndex == 4)
                currentTrip.Housing_category = "Премиум";
            if (ComboTyp.SelectedIndex == 5)
                currentTrip.Housing_category = "Люкс";
            if (ComboFood.SelectedIndex == 1)
                currentTrip.Type_food = "Полный";
            if (ComboFood.SelectedIndex == 2)
                currentTrip.Type_food = "Завтрак";
            if (ComboFood.SelectedIndex == 3)
                currentTrip.Type_food = "Разовое";
            if (ComboFood.SelectedIndex == 4)
                currentTrip.Type_food = "Дегустация";
            if (ComboFood.SelectedIndex == 5)
                currentTrip.Type_food = "Нет";
            if (ComboTransport.SelectedIndex == 1)
                currentTrip.Transport = "Автобус";
            if (ComboTransport.SelectedIndex == 2)
                currentTrip.Transport = "Самолет";
            if (ComboTransport.SelectedIndex == 3)
                currentTrip.Transport = "Корабль";
            if (ComboTransport.SelectedIndex == 4)
                currentTrip.Transport = "Поезд";


            var allServices = Ture_agenstEntities2.GetContext().Trip.ToList();
            allServices = allServices.Where(p => p.Trip_Name == currentTrip.Trip_Name).ToList();
            if (allServices.Count == 0 || currentTrip.ID_Trip != 0)
            {
                if (currentTrip.ID_Trip == 0)
                    Ture_agenstEntities2.GetContext().Trip.Add(currentTrip);
                try
                {
                    Ture_agenstEntities2.GetContext().SaveChanges();
                    MessageBox.Show("информация сохранена");
                    Manager.MainFrame.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
            else
            {
                MessageBox.Show("Уже существует такая услуга");
            }
        }
        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            if (myOpenFileDialog.ShowDialog() == true)
            {
                currentTrip.Photo = myOpenFileDialog.FileName;
                LogoImage.Source = new BitmapImage(new Uri(myOpenFileDialog.FileName));
            }
        }
    }
}