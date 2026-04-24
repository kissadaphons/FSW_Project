using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.4) กำหนดค่าเริ่มต้นระบบ
public class SystemDefaultController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
