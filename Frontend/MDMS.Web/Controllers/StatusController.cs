using Microsoft.AspNetCore.Mvc;
namespace Mdms.Web.Controllers;
public sealed class StatusController : Controller
{
    [Route("/status/{code:int}")]
    public IActionResult Index(int code) => View("~/Views/States/NotFound.cshtml", code);
}
