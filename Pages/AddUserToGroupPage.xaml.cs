using PR12.Classes;
using PR12.DbConnection;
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

namespace PR12.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUserToGroupPage.xaml
    /// </summary>
    public partial class AddUserToGroupPage : Page
    {
        private PeopleService _peopleService = new PeopleService();
        private InterestGroupService _interestGroupService = new InterestGroupService();
        private UserInterestGroupService _userInterestGroupService = new UserInterestGroupService();
        public AddUserToGroupPage()
        {
            InitializeComponent();
            Loaded += AddUserToGroupPage_Loaded;
        }
        private void AddUserToGroupPage_Loaded(object sender, RoutedEventArgs e)
        {

            UserComboBox.ItemsSource = _peopleService.Peoples;
            GroupComboBox.ItemsSource = _interestGroupService.InterestGroups;


            Console.WriteLine($"Users: {_peopleService.Peoples.Count}, Groups: {_interestGroupService.InterestGroups.Count}");

            JoinedAtDatePicker.SelectedDate = DateTime.Now;
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            var selectedUser = UserComboBox.SelectedItem as People;
            var selectedGroup = GroupComboBox.SelectedItem as InterestGroup;

            if (selectedUser == null || selectedGroup == null)
            {
                MessageBox.Show("Выберите пользователя и группу");
                return;
            }

            var userInterestGroup = new UserInterestGroup
            {
                PeopleId = selectedUser.Id,
                InterestGroupId = selectedGroup.Id,
                JoinedAt = JoinedAtDatePicker.SelectedDate ?? DateTime.Now,
                IsModerator = IsModeratorCheckBox.IsChecked ?? false
            };

            _userInterestGroupService.Add(userInterestGroup);
            MessageBox.Show("Пользователь добавлен в группу");
            NavigationService.GoBack();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

