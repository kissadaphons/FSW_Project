using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class AnalysisConfigController : Controller
    {
        // 4.9(1)(2)(3): กำหนดค่าพารามิเตอร์ / มาตรฐาน / หน่วยนับ
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Edit(string id)
        {
            return View();
        }
    }
}
