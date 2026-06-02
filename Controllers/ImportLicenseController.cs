using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

// 1.1) คำขอใบอนุญาตนำเข้า นำผ่าน ส่งออกสินค้าประมง
public class ImportLicenseController : Controller
{
    // รายการคำขอและใบอนุญาตทั้งหมด (ข้อ 1,5,9)
    public IActionResult Index() => View();

    // เลือกประเภทคำขอ 14 ประเภท (ข้อ 6.4.1.1)
    public IActionResult SelectType() => View();

    // แบบฟอร์มยื่นคำขอใหม่ (ข้อ 1,4,14,15,16,18-27)
    public IActionResult Create(string? type) => View();

    // รายละเอียดคำขอ/ใบอนุญาต (ข้อ 5,6,12,20,21,27)
    public IActionResult Detail(string id) => View();

    // ค้นหาใบอนุญาตหลังตรวจปล่อย (ข้อ 10)
    public IActionResult PostInspection() => View();

    // ประวัติดำเนินการ (ข้อ 8)
    public IActionResult History() => View();
}
