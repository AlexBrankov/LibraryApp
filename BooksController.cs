
using Microsoft.AspNetCore.Mvc;

namespace LibraryAppPerfect.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult About() => View();
    }
}
