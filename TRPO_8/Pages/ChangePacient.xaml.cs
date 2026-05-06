using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace TRPO_8.Pages
{
    /// <summary>
    /// Логика взаимодействия для ChangePacient.xaml
    /// </summary>
    public partial class ChangePacient : Page, INotifyPropertyChanged
    {
        private ObservableCollection<Pacient> _pacientList;
        private Pacient changepacient;
        private Pacient? _originalpacient;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
       
        public ChangePacient(ObservableCollection<Pacient> PacientList, Pacient? pacient = null)
        {
            _originalpacient = pacient;
            changepacient = pacient == null ? new Pacient() : new Pacient
            {
                Name = pacient.Name,
                LastName = pacient.LastName,
                MiddleName = pacient.MiddleName,
                Birthday = pacient.Birthday,
                Diagnosis = pacient.Diagnosis,
                Recomendations = pacient.Recomendations,
            };
            _pacientList = PacientList;
            InitializeComponent();
           this.DataContext = changepacient;
        }

        private void GoBackToMainFromPacient(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ChangePatient_Click(object sender, RoutedEventArgs e)
        {
            if (_originalpacient == null)
            {
                _pacientList.Add(changepacient);
                GoBackToMainFromPacient(sender, e);
                return;
            }
            _originalpacient.Name = changepacient.Name;
            _originalpacient.LastName = changepacient.LastName;
            _originalpacient.MiddleName = changepacient.MiddleName;
            _originalpacient.Birthday = changepacient.Birthday;
            _originalpacient.Diagnosis = changepacient.Diagnosis;
            _originalpacient.Recomendations = changepacient.Recomendations;
            GoBackToMainFromPacient(sender, e);
        }
    }
}
