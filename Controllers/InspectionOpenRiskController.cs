using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.8) การประเมินความเสี่ยงในการพิจารณาเปิดตรวจสินค้า (Admin)
public class InspectionOpenRiskController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
