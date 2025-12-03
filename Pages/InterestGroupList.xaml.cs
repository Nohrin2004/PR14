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
    /// Логика взаимодействия для InterestGroupList.xaml
    /// </summary>
    public partial class InterestGroupList : Page, INotifyPropertyChanged
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }



        public InterestGroupService service { get; set; } = new();
        public InterestGroup? interestGroup { get; set; }

        public InterestGroup? current { get; set; } = null;
        public InterestGroupList()
        {
            InitializeComponent();
        }
        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void NewGroupAddClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddNewGroup());
        }

        private void DeleteGroupClick(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(current);
            }
        }

        private void EditGroupClick(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите группу");
                return;
            }
            NavigationService.Navigate(new AddNewGroup(current));
        }

        private void GroupInformationClick(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите группу");
                return;
            }
            NavigationService.Navigate(new GroupMembersPage(current));
        }
    }
}
