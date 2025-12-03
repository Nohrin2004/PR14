
using Microsoft.EntityFrameworkCore;
using PR12.Classes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PR12.DbConnection
{
    public class AppDbContext : DbContext
    {
        public DbSet<People> Peoples { get; set; }

        public DbSet<UserProfilecs> UserProfiles { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-S1J39F3;Database=PR12Final;User Id = MCBORROW; Password = 2281337; TrustServerCertificate = True; ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<People>()
            .HasOne(s => s.UserProfile)
            .WithOne(ps => ps.People)
            .HasForeignKey<UserProfilecs>(ps => ps.PeopleId);

            modelBuilder.Entity<Role>() 
               .HasMany(g => g.Peoples)
               .WithOne(s => s.Role)
               .HasForeignKey(s => s.RoleId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasKey(uig => new { uig.PeopleId, uig.InterestGroupId });

            // Связь с User
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.People)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(uig => uig.PeopleId);

            // Связь с InterestGroup
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.InterestGroup)
                .WithMany(ig => ig.UserInterestGroups)
                .HasForeignKey(uig => uig.InterestGroupId);
        }
    }
}
