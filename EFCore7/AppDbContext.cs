using EFCore7.Entities;
using Microsoft.EntityFrameworkCore;
using EFCore7.Entities;
using System;

namespace MoviesPlatform
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=MoviesPlatformDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Movie>()
                .Property(m => m.Title)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Movie>()
                .Property(m => m.Year)
                .IsRequired();

            modelBuilder.Entity<Movie>()
                .Property(m => m.AddedDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.User)
                .WithMany(u => u.Movies)
                .HasForeignKey(m => m.UserId);
        }
    }
}