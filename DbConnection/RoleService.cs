using Microsoft.EntityFrameworkCore;
using PR12.Classes;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PR12.DbConnection
{
    public class RoleService
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;
        public static ObservableCollection<Role> Roles { get; set; } = new();
        public void GetAll()
        {
            var roles = _db.Roles.ToList();
            Roles.Clear();
            foreach (var role in roles)
                Roles.Add(role);
        }
        public int Commit() => _db.SaveChanges();
        public RoleService()
        {
            GetAll();
        }
        public void Add(Role role)
        {
            var _role = new Role
            {
                RoleName = role.RoleName,
            };
            _db.Add(_role);
            Commit();
            Roles.Add(_role);
        }
        public void Remove(Role role)
        {
            _db.Remove(role);
            if (Commit() > 0)
                if (Roles.Contains(role))
                    Roles.Remove(role);
        }
        public void LoadRelation(Role role, string relation)
        {
            var entry = _db.Entry(role);
            var navigation = entry.Metadata.FindNavigation(relation)
            ?? throw new InvalidOperationException($"Navigation '{relation}' notfound");
            if (navigation.IsCollection)
            {
                entry.Collection(relation).Load();
            }
            else
            {
                entry.Reference(relation).Load();
            }
        }
        public ObservableCollection<People> GetUsersByRole(int roleId)
        {
            var users = _db.Peoples
                .Include(u => u.Role)
                .Include(u => u.UserProfile)
                .Where(u => u.RoleId == roleId)
                .ToList();

            var result = new ObservableCollection<People>();
            foreach (var user in users)
            {
                result.Add(user);
            }
            return result;
        }
    }
}
