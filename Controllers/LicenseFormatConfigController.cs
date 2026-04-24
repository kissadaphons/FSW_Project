using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.3) กำหนดรูปแบบการจัดทำใบอนุญาต
public class LicenseFormatConfigController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
