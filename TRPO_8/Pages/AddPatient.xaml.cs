using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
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

namespace TRPO_8.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPatient.xaml
    /// </summary>
    public partial class AddPatient : Page, INotifyPropertyChanged
    {
        private Pacient newPatient;
        private string path = System.IO.Path.Combine(AppContext.BaseDirectory, @"files\patients");
        private ObservableCollection<Pacient> _userList;
        Random rnd = new Random();
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public AddPatient(ObservableCollection<Pacient> PatientList, Pacient? pacient = null)
        {
            InitializeComponent();
            NewPatient = new Pacient();
            this.DataContext = NewPatient;
            _userList = PatientList;
        }

        public Pacient NewPatient
        {
            get => newPatient;
            set
            {
                newPatient = value;
            }
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            int pacientid = rnd.Next(10000, 99999);
            try
            {
                var userData = new Pacient
                {
                    Name = PNameBox.Text,
                    LastName = PLastNameBox.Text,
                    MiddleName = PMiddleNameBox.Text,
                    ID = rnd.Next(),
                    Birthday = (DateTime)Birthday.SelectedDate,
                    Diagnosis = PDiagnosisTextBox.Text,
                    Recomendations = PRecomendationsTextBox.Text,

                };
                string filename = $@"files\patients\P_{pacientid}.json";
                string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);
                string jsonString = JsonSerializer.Serialize(userData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, jsonString);
                MessageBox.Show($"Пациент зарегистрирован! ID: {pacientid}");

                NewPatient = new Pacient();
          
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void GoBackToMainFromPacient(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
