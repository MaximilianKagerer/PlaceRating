using System;
using Microsoft.EntityFrameworkCore;
using WebAPI.Datenbank;

namespace WebAPI.Datenbank
{
    public class DbContextClass : DbContext
    {
        public DbContextClass(DbContextOptions<DbContextClass> options) : base(options) { }

        public DbContextClass() { }

        public DbSet<Db_User> Users { get; set; }
        public DbSet<Db_SearchResults> SearchResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Db_SearchResults>()
                .HasKey(sr => sr.SearchId);

            modelBuilder.Entity<Db_User>()
                .HasKey(u => u.UserID);

            modelBuilder.Entity<Db_SearchResults>()
                .HasOne(sr => sr.User)
                .WithMany(u => u.SearchResults)
                .HasForeignKey(sr => sr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Db_User>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=WebAPI_database.db");
            }
        }
    }
}

