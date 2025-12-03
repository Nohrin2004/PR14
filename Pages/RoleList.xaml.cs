using Microsoft.EntityFrameworkCore;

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
    /// Логика взаимодействия для RoleList.xaml
    /// </summary>
    public partial class RoleList : Page, INotifyPropertyChanged
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        

        public RoleService service { get; set; } = new();
        public Role? role { get; set; }

        public Role? current { get; set; } = null;
        public RoleList()
        {
            InitializeComponent();   
        }
        private void GoBack(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Perexod(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageBox.Show("Выберите роль для просмотра пользователей!");
                return;
            }
            NavigationService.Navigate(new SelectedRolePage(current));
        }
    }
}
