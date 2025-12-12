using CourseEnrollement.Models;
using CourseEnrollement.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CourseEnrollement.Controllers
{
    public class StudentController1 : Controller

    {
        private readonly DatabaseContext _context;
        public StudentController1(DatabaseContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewData["Title"] = "Student List";
            var students = _context.Students.ToList();
            return View(students);
        }
        public IActionResult Create()
        {
            ViewBag.PageTitle = "Create Student";
            return View();

        }

    }
}
