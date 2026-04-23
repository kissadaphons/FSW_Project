using Microsoft.AspNetCore.Mvc;
namespace AspnetCoreMvcFull.Controllers;
public class AdminController : Controller
{
  public IActionResult Index()
  {
    return View();
  }

  public IActionResult CreateAdmin()
  {
    return View();
  }
}
