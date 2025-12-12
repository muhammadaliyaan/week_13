using Microsoft.AspNetCore.Mvc;

namespace CourseEnrollement.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
