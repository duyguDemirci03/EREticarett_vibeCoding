using EREticarett.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace EREticarett.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> urunler { get; set; }
        public DbSet<User> users { get; set; }
        public IEnumerable<object> Products { get; internal set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var admin = new User
            {
                Id = 1,
                Name = "Erdoğan",
                Surname = "Demirci",
                Email = "duygudemirci98@gmail.com",
                Role = "Admin",
                PasswordHash= "AQAAAAIAAYagAAAAEG7v/Xslv6RxGtfich2iLBP4rx5UH4FOk1ZT4nd/QFGf8xfou/S0iA6MlCty6u4a8Q=="
            };
           
            modelBuilder.Entity<User>().HasData(admin);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique(); // Email için benzersiz index
        }


    }
}
