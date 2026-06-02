using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class ReportsController : Controller
    {
        // 4.10 รายงาน Static และ Dynamic (ทั้งหมด 21 รายการ)
        public IActionResult Index()
        {
            return View();
        }

        // 2.9 รายงานสำหรับเจ้าหน้าที่ด่าน/ศูนย์เขต / ออกใบอนุญาต / ส่วนกลาง (11 รายการ)
        public IActionResult StaffIndex()
        {
            return View();
        }

        // Shared report viewer (receives reportCode via route)
        public IActionResult Detail(string id)
        {
            return View("ReportView");
        }
    }
}
