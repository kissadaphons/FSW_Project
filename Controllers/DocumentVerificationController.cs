using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class DocumentVerificationController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Detail(string id)
    {
        return View();
    }
}
