using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class ReportsController : Controller
    {
        // 4.10 รายงาน Static และ Dynamic
        public IActionResult Index()
        {
            return View();
        }

        // Shared report viewer (receives reportCode via route)
        public IActionResult View(string id)
        {
            return View("ReportView");
        }
    }
}
