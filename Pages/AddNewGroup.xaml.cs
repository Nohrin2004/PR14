using PR12.Classes;
using PR12.DbConnection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddNewGroup.xaml
    /// </summary>
    public partial class AddNewGroup : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName =
        null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        private InterestGroupService _service = new InterestGroupService();
        public InterestGroup Group { get; set; } = new InterestGroup();
        bool isEdit = false;
   
        public AddNewGroup(InterestGroup editGroup = null)
        {
            InitializeComponent();
            if (editGroup != null)
            {
                Group = editGroup;
                isEdit = true;
            }

            DataContext = Group;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (isEdit)
                _service.Commit();
            else
                _service.Add(Group);

            NavigationService.GoBack();
        }
    }
}
