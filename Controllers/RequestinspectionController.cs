using Microsoft.AspNetCore.Mvc;
namespace AspnetCoreMvcFull.Controllers;
public class RequestinspectionController : Controller
{
private readonly IWebHostEnvironment _env;

  public RequestinspectionController(IWebHostEnvironment env)
  {
    _env = env;
  }

  public IActionResult Index()
  {
    return View();
  }

  public IActionResult CreateRequestinspection()
  {
    return View();
  }

  public IActionResult WatchRequestinspection()
  {
    return View();
  }

  public IActionResult PrintPreview()
  {
    return View();
  }
}