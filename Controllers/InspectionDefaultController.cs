using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.5) กำหนดค่าเริ่มต้นการแจ้งตรวจสินค้า
public class InspectionDefaultController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
