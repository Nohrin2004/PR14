using PR12.Objects;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR12.Classes
{
    public class UserProfilecs : ObservableObject
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _avatarurl;
        public string AvatarURL
        {
            get => _avatarurl;
            set => SetProperty(ref _avatarurl, value);
        }


        private string _phonenumber;
        public string Phonenumber
        {
            get => _phonenumber;
            set => SetProperty(ref _phonenumber, value);
        }
        private string _bio;
        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }

        private DateTime _birthday;
        public DateTime BirthDay
        {
            get => _birthday;
            set => SetProperty(ref _birthday, value);
        }

        private int _peopleId;
        public int PeopleId
        {
            get => _peopleId;
            set => SetProperty(ref _peopleId, value);
        }
        private People _people;
        public People People
        {
            get => _people;
            set => SetProperty(ref _people, value);
        }
    }
}
