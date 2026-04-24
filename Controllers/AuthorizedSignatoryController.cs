using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class AuthorizedSignatoryController : Controller
{
    // (1) กำหนด แก้ไข ยกเลิก ผู้มีอำนาจลงนาม / ช่วงวันที่รักษาการ / ตำแหน่งที่แสดงในใบอนุญาต
    public IActionResult Index()
    {
        return View();
    }

    // (2) เพิ่ม ลบ แก้ไข ไฟล์ลายมือชื่ออิเล็กทรอนิกส์ของหน่วยงาน
    public IActionResult SignatureFile()
    {
        return View();
    }
}
