namespace CourseEnrollement.Models.Entity
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public ICollection<Enrollement>? Enrollments { get; set; }
    }
}
