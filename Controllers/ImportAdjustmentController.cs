using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
    public class ImportAdjustmentController : Controller
    {
        // 1.6 ขอแจ้งปรับปรุงปริมาณและแหล่งที่มาของสัตว์น้ำในการส่งออก

        // GET: /ImportAdjustment
        public IActionResult Index()
        {
            return View();
        }

        // GET: /ImportAdjustment/CreateImportAdjustment
        public IActionResult CreateImportAdjustment(int? id)
        {
            return View();
        }

        // POST: /ImportAdjustment/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            // TODO: Delete by id
            TempData["Success"] = "ลบคำขอเรียบร้อยแล้ว";
            return RedirectToAction(nameof(Index));
        }

        // POST: /ImportAdjustment/Sign
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sign(int id, string signerName)
        {
            // TODO: Record electronic signature
            TempData["Success"] = "ลงลายมือชื่ออิเล็กทรอนิกส์เรียบร้อยแล้ว";
            return RedirectToAction(nameof(Index));
        }

        // POST: /ImportAdjustment/Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(int id)
        {
            // TODO: Change status to submitted
            TempData["Success"] = "ยื่นคำขอเรียบร้อยแล้ว";
            return RedirectToAction(nameof(Index));
        }

        // POST: /ImportAdjustment/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id, string reason)
        {
            // TODO: Change status to cancelled
            TempData["Success"] = "ยกเลิกคำขอเรียบร้อยแล้ว";
            return RedirectToAction(nameof(Index));
        }

        // GET: /ImportAdjustment/History/{id}
        public IActionResult History(int id)
        {
            return Json(new { id, history = new object[0] });
        }
    }
}