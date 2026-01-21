using StudentManagment.Models.ValueObject;

namespace StudentManagment.Models
{
    public class Student
    {
        public int Id { get; set; }
        public int Age { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public Name Name { get; set; }
    }
}
