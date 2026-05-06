using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using TRPO_8.Classes;

namespace TRPO_8
{
    public class Pacient : INotifyPropertyChanged
    {
        private int id;
        private string name = "";
        private string fullname = "";
        private string lastName = "";
        private string middleName = "";
        private DateTime birthday = DateTime.Now;
        private string lastAppointment = "";
        private int lastDoctor;
        private string diagnosis = "";
        private string recomendations = "";
        private string appoinmentStories = "";
        private string phoneNumber = "";
        public int ID
        {
            get => id;
            set { id = value; OnPropertyChanged(); }
        }

        public string FullName
        {
            get => fullname;
            set { fullname = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => name;
            set { name = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => lastName;
            set { lastName = value; OnPropertyChanged(); }
        }

        public string MiddleName
        {
            get => middleName;
            set { middleName = value; OnPropertyChanged(); }
        }

        [JsonPropertyName("PBirthday")]
        private DateTime _Birthday;
        public DateTime Birthday
        {
            get => _Birthday;
            set { _Birthday = value; OnPropertyChanged(); }
        }

        public string LastAppointment
        {
            get => lastAppointment;
            set { lastAppointment = value; OnPropertyChanged(); }
        }

        public int LastDoctor
        {
            get => lastDoctor;
            set { lastDoctor = value; OnPropertyChanged(); }
        }

        public string Diagnosis
        {
            get => diagnosis;
            set { diagnosis = value; OnPropertyChanged(); }
        }

        public string Recomendations
        {
            get => recomendations;
            set { recomendations = value; OnPropertyChanged(); }
        }

        public string PhoneNumber
        {
            get => phoneNumber;
            set { phoneNumber = value; OnPropertyChanged(); }
        }


        private List<Appoinment> appointmentStories { get; set; } = new List<Appoinment>();

        public List<Appoinment> AppointmentStories
        {
            get => appointmentStories;
            set
            {
                if (appointmentStories != value)
                {
                    appointmentStories = value;
                    OnPropertyChanged();
                }
            }
        }

        public void SaveToFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText($"P_{ID}.json", json);

        }

        public Pacient? LoadFromFIle(int ID)
        {
            string path = $"P_{ID}.json";

            if (File.Exists(path))
            {

                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Pacient>(json);



            }
            else { MessageBox.Show("Такого пациента нет"); }

            return null;


        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
