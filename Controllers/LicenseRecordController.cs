using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class NswDocDto
{
    public string NswRef    { get; set; } = string.Empty;
    public string DocType   { get; set; } = string.Empty;
    public string Issuer    { get; set; } = string.Empty;
    public string Country   { get; set; } = string.Empty;
    public string IssueDate { get; set; } = string.Empty;
}

// 1.2) การบันทึกใบอนุญาตนำเข้า นำผ่าน ส่งออก (กรณีระบบขัดข้อง/บันทึกภายหลัง)
// ฟีเจอร์: ร่าง แก้ไข บันทึก ลบ ยื่น เก็บประวัติ ค้นหา ใบอนุญาตและเอกสารประกอบ
public class LicenseRecordController : Controller
{
    // แสดงรายการใบอนุญาตทั้งหมด (ค้นหา/กรอง/ประวัติ)
    public IActionResult Index() => View();

    // สร้างรายการใหม่ (ร่าง/บันทึก/ยื่น)
    public IActionResult Create() => View();

    // แก้ไขรายการที่เป็นร่าง
    public IActionResult Edit(int id)
    {
        ViewBag.Id = id;
        return View();
    }

    // ลบรายการ (เฉพาะสถานะร่าง) — mock: return JSON
    [HttpPost]
    public IActionResult Delete(int id)
    {
        return Json(new { success = true, message = "ลบรายการเรียบร้อยแล้ว" });
    }

    // ยื่นคำขอ (เปลี่ยนสถานะเป็น submitted) — mock: return JSON
    [HttpPost]
    public IActionResult Submit(int id)
    {
        return Json(new { success = true, message = "ยื่นคำขอเรียบร้อยแล้ว" });
    }

    // ยกเลิกคำขอ — mock: return JSON
    [HttpPost]
    public IActionResult Cancel(int id, string reason)
    {
        return Json(new { success = true, message = "ยกเลิกคำขอเรียบร้อยแล้ว" });
    }

    // ดึงข้อมูลเอกสารประกอบจาก THAI NSW — mock: return JSON
    [HttpGet]
    public IActionResult PullNswDoc(string nswRef)
    {
        if (string.IsNullOrWhiteSpace(nswRef))
            return Json(new { success = false, message = "กรุณาระบุเลขที่อ้างอิง NSW" });

        // TODO: เชื่อมต่อ THAI NSW API จริง
        return Json(new
        {
            success   = true,
            nswRef    = nswRef,
            docType   = "ใบอนุญาตนำเข้า/ส่งออกสัตว์น้ำ (ต้นทาง)",
            issuer    = "Dept. of Fisheries (ประเทศคู่ค้า)",
            country   = "สาธารณรัฐประชาชนจีน",
            issueDate = DateTime.Today.ToString("yyyy-MM-dd"),
            status    = "pending"
        });
    }

    // บันทึกรายการเอกสาร NSW ที่แนบกับคำขอ — mock: return JSON
    [HttpPost]
    public IActionResult SaveNswDocs(int licenseRecordId, [FromBody] List<NswDocDto> docs)
    {
        return Json(new { success = true, message = $"บันทึกเอกสาร NSW {docs?.Count ?? 0} รายการเรียบร้อยแล้ว" });
    }
}
