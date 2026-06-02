using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 1.7) การซื้อขายสัตว์น้ำนำเข้า (IMD/IMPD)
public class AquaticTradeImdController : Controller
{
    // IMD - หนังสือกำกับสัตว์น้ำนำเข้า
    public IActionResult Index() => View();
    public IActionResult Create() => View();

    // IMPD - หนังสือกำกับการซื้อขายสัตว์น้ำนำเข้า
    public IActionResult Impd() => View();
    public IActionResult ImpdCreate() => View();

    // ค้นหาและติดตามกระบวนการซื้อขายสัตว์น้ำนำเข้า (สำหรับเจ้าหน้าที่)
    public IActionResult ProcessSearch() => View();
}
