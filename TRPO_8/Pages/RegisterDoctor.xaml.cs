using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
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
using System.IO;
using TRPO_8.Pages;

namespace TRPO_8.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterDoctor.xaml
    /// </summary>
    public partial class RegisterDoctor : Page
    {
        private string path = System.IO.Path.Combine(AppContext.BaseDirectory, @"files\doctors");
        private Doctor currentDoctor;
        Random rnd = new Random();
        public RegisterDoctor()
        {
            InitializeComponent();
            CurrentDoctor = new Doctor();
            this.DataContext = CurrentDoctor;
        }

        public Doctor CurrentDoctor
        {
            get => currentDoctor;
            set
            {
                currentDoctor = value;
            }
        }

        private void Add_Doctor(object sender, RoutedEventArgs e)
        {
            int doctorid = rnd.Next(10000, 99999);
            try
            {
                var userData = new Doctor
                {
                    Name = NameDoctorTextBox.Text,
                    LastName = LastNameDoctorTextBox.Text,
                    Specialisation = SpecialisationDoctorTextBox.Text,
                    ID = rnd.Next(),
                    MiddleName = MiddleNameDoctorTextBox.Text,
                    Password = PasswordDoctorTextBox.Password

                };
                string filename = $@"files\doctors\D_{doctorid}.json";
                string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);
                string jsonString = JsonSerializer.Serialize(userData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonString);
                MessageBox.Show($"Доктор зарегистрирован! ID: {doctorid}");

                CurrentDoctor = new Doctor();
                UpdateSystemInfo();
                NavigationService.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }


        private void UpdateSystemInfo()
        {

        }

        private void GoBackToMain(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
