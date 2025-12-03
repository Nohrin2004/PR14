using PR12.Classes;
using PR12.DbConnection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace PR12.Pages
{
    /// <summary>
    /// Логика взаимодействия для SelectedRolePage.xaml
    /// </summary>
    public partial class SelectedRolePage : Page
    {
        private Role _role;
        private PeopleService _peopleService;
        public ObservableCollection<People> Peoples { get; set; } = new ObservableCollection<People>();
        public SelectedRolePage(Role role)
        {
            InitializeComponent();
            _role = role;
            _peopleService = new PeopleService();
            DataContext = this;
            LoadUsers();
        }

        private void LoadUsers()
        {
            Peoples.Clear();

            // Фильтруем пользователей по роли
            var roleUsers = _peopleService.Peoples.Where(u => u.RoleId == _role.Id).ToList();

            foreach (var user in roleUsers)
            {
                Peoples.Add(user);
            }
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _peopleService.GetAll(); 
            LoadUsers(); 
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
