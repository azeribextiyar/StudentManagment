using Microsoft.EntityFrameworkCore;
using StudentManagment.Models;

namespace StudentManagment.Contexts
{
    public class StudentManagmentDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=StudentManagment;User id=sa;Password=bextiyar123;TrustServerCertificate=True;Encrypt=True");
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Student>()
        //        .HasOne(department => department.Department)
        //        .WithMany(student => student.Students);

        //    modelBuilder.Entity<Student>()
        //        .OwnsOne(student => student.Name);
        //}
    }
}
