using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class MemberRiskAssessmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Edit()
        {
            return View("Create");
        }

        public IActionResult Detail()
        {
            return View();
        }

        public IActionResult UnlockRequest()
        {
            return View();
        }
    }
}
