using Microsoft.AspNetCore.Mvc;

namespace CourseEnrollement.Controllers
{
    public class EnrollementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
