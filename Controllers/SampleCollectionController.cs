using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class SampleCollectionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Detail()
        {
            return View();
        }

        public IActionResult TransportForm()
        {
            return View();
        }

        public IActionResult AnalysisResult()
        {
            return View();
        }
    }
}
