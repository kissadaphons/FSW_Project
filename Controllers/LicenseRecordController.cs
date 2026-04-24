using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 1.2) การบันทึกใบอนุญาตนำเข้า นำผ่าน ส่งออก (กรณีระบบขัดข้อง/บันทึกภายหลัง)
public class LicenseRecordController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Create() => View();
}
