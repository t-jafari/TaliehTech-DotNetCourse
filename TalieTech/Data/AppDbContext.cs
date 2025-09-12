using Microsoft.EntityFrameworkCore;
using TalieTech.Models;

namespace TalieTech.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //Fluent API
            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasMaxLength(100)
                .IsRequired();

            // Initial Data
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Talieh", LastName = "Jafari",Mobile="09121212121" }
                );
        }
    }
}
