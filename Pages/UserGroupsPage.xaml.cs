
using Microsoft.EntityFrameworkCore;
using PR12.DbConnection;
using PR12.Classes;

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
    /// Логика взаимодействия для UserGroupsPage.xaml
    /// </summary>
    public partial class UserGroupsPage : Page
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        private People _people;
        public ObservableCollection<UserInterestGroup> UserGroups { get; set; } = new();
        public UserGroupsPage(People user)
        {
            InitializeComponent();
            _people = user;
            DataContext = this;
            Loaded += UserGroupsPage_Loaded;
        }
        private void UserGroupsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserGroups();
        }


        private void LoadUserGroups()
        {
            var groups = _db.UserInterestGroups
                .Include(uig => uig.InterestGroup)
                .Where(uig => uig.PeopleId == _people.Id)
                .ToList();

            UserGroups.Clear();
            foreach (var group in groups)
                UserGroups.Add(group);

            UserGroupsListView.ItemsSource = UserGroups;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
