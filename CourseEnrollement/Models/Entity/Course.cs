namespace CourseEnrollement.Models.Entity
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int Credits { get; set; }
        public ICollection<Enrollement>? Enrollments { get; set; }
    }
}
