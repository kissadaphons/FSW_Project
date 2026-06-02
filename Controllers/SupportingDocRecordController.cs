using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 1.4) การบันทึกเอกสารประกอบการขอใบอนุญาตนำเข้า นำผ่าน ส่งออก
public class SupportingDocRecordController : Controller
{
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Delete(int id) =>
        Json(new { success = true, message = "ลบเอกสารเรียบร้อยแล้ว" });

    [HttpPost]
    public IActionResult Save(int? id) =>
        Json(new { success = true, message = "บันทึกเอกสารเรียบร้อยแล้ว" });

    [HttpGet]
    public IActionResult PullFromNsw(string nswRef) =>
        Json(new { success = true, docNo = nswRef, issuer = "Ministry of Fisheries, Vietnam", issueDate = "2026-01-10", country = "Vietnam" });

    [HttpGet]
    public IActionResult PullNotification(string notifNo) =>
        Json(new { success = true, vessel = "MV Pacific Star", flag = "Philippines", date = "2026-01-18" });

    [HttpGet]
    public IActionResult PullStowagePlan(string stowageNo) =>
        Json(new { success = true, vessel = "เรือ สยามประมง 1", date = "2026-01-18" });

    [HttpGet]
    public IActionResult LinkPI(string piNo) =>
        Json(new { success = true, vessel = "เรือ ไทยทะเล 5", registration = "TH-0056789" });
}