using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для GroupMembersPage.xaml
    /// </summary>
    public partial class GroupMembersPage : Page
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        private InterestGroup _group;
        public ObservableCollection<UserInterestGroup> Members { get; set; } = new();
        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            DataContext = this;
            Loaded += GroupMembersPage_Loaded; ;
        }
        private void GroupMembersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            var members = _db.UserInterestGroups
                .Include(uig => uig.People)
                .Where(uig => uig.InterestGroupId == _group.Id)
                .ToList();

            Members.Clear();
            foreach (var member in members)
                Members.Add(member);

            MembersListView.ItemsSource = Members;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
