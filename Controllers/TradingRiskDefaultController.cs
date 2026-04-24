using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.7) กำหนดค่าเริ่มต้นการประเมินความเสี่ยงตามมาตรการของประเทศคู่ค้า
public class TradingRiskDefaultController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
