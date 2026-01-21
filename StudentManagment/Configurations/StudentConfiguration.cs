using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagment.Models;

namespace StudentManagment.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(student => student.Id);

            builder.Property(student => student.Age).IsRequired();

            builder.HasOne(student => student.Department)
                .WithMany(department => department.Students)
                .HasForeignKey(student => student.DepartmentId);

            builder.OwnsOne(student => student.Name);
        }
    }
}
