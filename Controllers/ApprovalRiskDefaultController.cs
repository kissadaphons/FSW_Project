using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 4.6) กำหนดค่าเริ่มต้นการประเมินความเสี่ยงในการพิจารณาอนุญาต
public class ApprovalRiskDefaultController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
