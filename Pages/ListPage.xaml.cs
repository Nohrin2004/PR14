using PR12.Classes;
using PR12.DbConnection;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    /// Логика взаимодействия для ListPage.xaml
    /// </summary>
    public partial class ListPage : Page, INotifyPropertyChanged
    {
        public PeopleService service { get; set; } = new();
        public People? people { get; set; }
        public ListPage()
        {
            InitializeComponent();
        }

        private void go_form(object sender, RoutedEventArgs e)
        {
            if (people == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }

            // Создаем полную копию пользователя для редактирования
            var userCopy = new People
            {
                Id = people.Id,
                Login = people.Login,
                Name = people.Name,
                Email = people.Email,
                Password = people.Password,
                CreatedAt = people.CreatedAt,
                RoleId = people.RoleId,
                Role = people.Role,
                UserProfile = people.UserProfile != null ? new UserProfilecs
                {
                    AvatarURL = people.UserProfile.AvatarURL,
                    Phonenumber = people.UserProfile.Phonenumber,
                    BirthDay = people.UserProfile.BirthDay,
                    Bio = people.UserProfile.Bio
                } : new UserProfilecs()
            };

            NavigationService.Navigate(new AddPage(service, userCopy));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        public void Edit(object sender, EventArgs e)
        {
            if (people == null)
            {
                MessageBox.Show("--------");
                return;
            }
            NavigationService.Navigate(new AddPage(service));
        }

        private void remove(object sender, RoutedEventArgs e)
        {
            if (people == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(people);
            }
        }

        private void go_role(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleList());
        }

        private void go_group(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupList());
        }

        private void go_usergroup(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUserToGroupPage());
        }

        private void go_usergrouplist(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserGroupsPage(people)); 
        }
    }
}
