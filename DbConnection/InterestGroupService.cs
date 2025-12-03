using PR12.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR12.DbConnection
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = (AppDbContext)BaseDBService.Instance.Context;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public InterestGroupService()
        {
            GetAll();
        }

        public int Commit() => _db.SaveChanges();

        public void Add(InterestGroup group)
        {
            var _group = new InterestGroup
            {
                Title = group.Title,
                Description = group.Description
            };
            _db.Add(_group);
            Commit();
            InterestGroups.Add(_group);
        }

        public void GetAll()
        {
            var groups = _db.InterestGroups.ToList();
            InterestGroups.Clear();
            foreach (var group in groups)
                InterestGroups.Add(group);
        }

        public void Remove(InterestGroup group)
        {
            _db.Remove(group);
            if (Commit() > 0 && InterestGroups.Contains(group))
                InterestGroups.Remove(group);
        }
    }
}
