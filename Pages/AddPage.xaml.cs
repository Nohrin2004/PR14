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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private PeopleService _peopleservice;
        public People _people = new();
        private People _originalpeople;
        bool isEdit = false;
        public AddPage(PeopleService service, People? editpeople = null)
        {
            InitializeComponent();
            _peopleservice = service;

            if (editpeople != null)
            {
                _people = editpeople;
                _originalpeople = _peopleservice.Peoples.FirstOrDefault(u => u.Id == editpeople.Id);
                isEdit = true;

                if (_people.UserProfile == null)
                {
                    _people.UserProfile = new UserProfilecs();
                }
            }
            else
            {
                // Для нового пользователя создаем UserProfile
                _people.UserProfile = new UserProfilecs();
            }

            DataContext = _people;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (_people.UserProfile == null)
            {
                _people.UserProfile = new UserProfilecs();
            }

            if (isEdit && _originalpeople != null)
            {
                // Обновляем свойства
                _originalpeople.Login = _originalpeople.Login;
                _originalpeople.Name = _originalpeople.Name;
                _originalpeople.Email = _originalpeople.Email;
                _originalpeople.Password = _originalpeople.Password;
                _originalpeople.CreatedAt = _originalpeople.CreatedAt;
                _originalpeople.RoleId = _originalpeople.RoleId;

                // Обновляем UserProfile
                if (_originalpeople.UserProfile == null)
                {
                    _originalpeople.UserProfile = new UserProfilecs();
                }
                _originalpeople.UserProfile.AvatarURL = _originalpeople.UserProfile.AvatarURL;
                _originalpeople.UserProfile.Phonenumber = _originalpeople.UserProfile.Phonenumber;
                _originalpeople.UserProfile.BirthDay = _originalpeople.UserProfile.BirthDay;
                _originalpeople.UserProfile.Bio = _originalpeople.UserProfile.Bio;

                _peopleservice.Commit();
                MessageBox.Show("Данные успешно обновлены!");
            }
            else
            {
                _peopleservice.Add(_people);
                MessageBox.Show("Пользователь успешно добавлен!");
            }
            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
