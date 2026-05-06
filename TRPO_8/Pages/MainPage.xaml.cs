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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    /// 
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        public ObservableCollection<Pacient> Pacients { get; set; } = new();
        private int _doctorsCount;
        private int _pacientsCount;
        private int _totalCount;
        private string pacientspath = System.IO.Path.Combine(AppContext.BaseDirectory, @"files\patients");
        public Pacient? SelectedPacient { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public int DoctorsCount
        {
            get => _doctorsCount;
            set { _doctorsCount = value; OnPropertyChanged(); }
        }

        public int PacientsCount
        {
            get => _pacientsCount;
            set { _pacientsCount = value; OnPropertyChanged(); }
        }

        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(); }
        }
       
        public MainPage(Doctor d)
        {
            InitializeComponent();
            LoadPatients();
            UpdateStats();
            ll.DataContext = this;
            Info.DataContext = d;
            AllCount.DataContext = this;
        }
        private void UpdateStats()
        {
            DoctorsCount = Directory.GetFiles(@"E:\PR9-main\TRPO_8\bin\Debug\net8.0-windows\files\doctors", "D_*.json").Length;
            PacientsCount = Directory.GetFiles(@"E:\PR9-main\TRPO_8\bin\Debug\net8.0-windows\files\patients", "P_*.json").Length;
            TotalCount = DoctorsCount + PacientsCount;
        }
        private void LoadPatients()
        {
            foreach (string path in Directory.EnumerateFiles(pacientspath))
            {

                string json = File.ReadAllText(path);
                Pacient pat = JsonSerializer.Deserialize<Pacient>(json);
                Pacients.Add(pat);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient == null)
            {
                MessageBox.Show("Не выбран элемент списка");
                return;
            }
            NavigationService.Navigate(new ChangePacient(Pacients, SelectedPacient));
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPatient(Pacients));
        }
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient == null)
            {
                MessageBox.Show("Не выбран элемент списка");
                return;
            }
            NavigationService.Navigate(new PriemPacienta(SelectedPacient));
        }

        private void DeleteItem(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient == null)
            {
                MessageBox.Show("Пользователь не выбран");
                return;
            }
            bool confirm = MessageBox.Show(
                "Вы действительно хотите удалить запись?",
"Подтверждение удаления",
MessageBoxButton.YesNo,
MessageBoxImage.Question
) == MessageBoxResult.Yes;
            if (confirm)
            {
                Pacients.Remove(SelectedPacient);
            }
        }
    }
}
