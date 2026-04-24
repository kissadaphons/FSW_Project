using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.1) ฐานข้อมูลโครงสร้างเอกสารประกอบการอนุญาตของแต่ละรูปแบบ
public class DocRequirementConfigController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
