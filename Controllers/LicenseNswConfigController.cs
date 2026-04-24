using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.2) ใบอนุญาตหลักสำหรับเชื่อมโยงกับ THAI NSW
public class LicenseNswConfigController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
