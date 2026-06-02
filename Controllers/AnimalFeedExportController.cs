using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class AnimalFeedExportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Detail(string id)
        {
            return View();
        }

        public IActionResult Approve(string id)
        {
            return View();
        }
    }
}
