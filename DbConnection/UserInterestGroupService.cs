using Microsoft.EntityFrameworkCore;
using PR12.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR12.DbConnection
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;

        public static ObservableCollection<UserInterestGroup> UserInterestGroups { get; set; } = new();
        public void Add(UserInterestGroup userInterestGroup)
        {
            var _entity = new UserInterestGroup
            {
                PeopleId = userInterestGroup.PeopleId,
                InterestGroupId = userInterestGroup.InterestGroupId,
                JoinedAt = userInterestGroup.JoinedAt,
                IsModerator = userInterestGroup.IsModerator
            };
            _db.Add(_entity);
            _db.SaveChanges();
        }
        public void GetAll()
        {
            var userinterest = _db.UserInterestGroups.ToList();
            UserInterestGroups.Clear();
            foreach (var role in userinterest)
                UserInterestGroups.Add(role);
        }


        public ObservableCollection<People> GetUsersByGroup(int roleId)
        {
            var users = _db.Peoples
                .Include(u => u.Role)
                .Include(u => u.UserInterestGroups)
                .Where(u => u.RoleId == roleId)
                .ToList();

            var result = new ObservableCollection<People>();
            foreach (var user in users)
            {
                result.Add(user);
            }
            return result;
        }
        public void Remove(UserInterestGroup userInterestGroup)
        {
            var entity = _db.UserInterestGroups.Find(userInterestGroup.PeopleId, userInterestGroup.InterestGroupId);
            if (entity != null)
            {
                _db.Remove(entity);
                _db.SaveChanges();
            }
        }
    }
}
