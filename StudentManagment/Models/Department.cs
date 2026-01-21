namespace StudentManagment.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}
