using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalieTech.Models;
using TalieTech.Models.Identity;

namespace TalieTech.Data
{
    public class AppDbContext: IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }       
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students => Set<Student>();
        
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // ⭐⭐⭐ حیاتی


            //Fluent API
            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasMaxLength(100)
                .IsRequired();

            // Composite key for the join table

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Subjects)
                .HasForeignKey(s => s.CategoryId)
                .IsRequired();

            // Concurrency
            modelBuilder.Entity<Student>()
                .Property(s => s.RowVersion)
                .IsRowVersion();
            // Soft Delete
            modelBuilder.Entity<Student>()
                .HasQueryFilter(s => !s.IsDeleted);

            // Initial Data
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Talieh", LastName = "Jafari",Mobile="09121212121" }
                );
        }
    }
}
