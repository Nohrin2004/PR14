using Microsoft.EntityFrameworkCore;
using PR12.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PR12.DbConnection;


namespace PR12.DbConnection
{
    public class PeopleService
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        public ObservableCollection<People> Peoples { get; set; } = new();
        public PeopleService()
        {
            GetAll();
        }
        public void Add(People people)
        {
            var _people = new People
            {
                Name = people.Name,
                Login = people.Login,
                Password = people.Password,
                CreatedAt = DateTime.Now,
                Email = people.Email,
                RoleId = people.RoleId,
                Role = people.Role,
                UserProfile = new UserProfilecs
                {
                    AvatarURL = people.UserProfile?.AvatarURL ?? "",
                    Phonenumber = people.UserProfile?.Phonenumber ?? "",
                    BirthDay = people.UserProfile?.BirthDay ?? DateTime.Now,
                    Bio = people.UserProfile?.Bio ?? ""
                }
            };
            _db.Peoples.Add(_people);
            Commit();
            Peoples.Add(_people);
        }
        public int Commit() => _db.SaveChanges();
        public void GetAll()
        {
            var users = _db.Peoples
            .Include(u => u.Role)
            .Include(u => u.UserProfile)
            .ToList();

            Peoples.Clear();
            foreach (var user in users)
            {
                Peoples.Add(user);
            }
        }



        public void Remove(People people)
        {
            _db.Remove<People>(people);
            if (Commit() > 0)
                if (Peoples.Contains(people))
                    Peoples.Remove(people);
        }
    }
}
