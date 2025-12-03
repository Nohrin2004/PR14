using PR12.Objects;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR12.Classes
{
    public  class Role : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }


        private string _rolename;
        public string RoleName
        {
            get => _rolename;
            set => SetProperty(ref _rolename, value);
        }

        private ObservableCollection<People> _people;
        public ObservableCollection<People> Peoples
        {
            get => _people;
            set => SetProperty(ref _people, value);
        }
        public Role()
        {
            _people = new ObservableCollection<People>();
        }
    }
}
