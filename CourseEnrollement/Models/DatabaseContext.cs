using CourseEnrollement.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace CourseEnrollement.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollement> Enrollments { get; set; }
        public DbSet<Course> Course { get; set; }
    }
}