using Microsoft.AspNetCore.Mvc;


namespace CodeFirstCRUD.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Test1.cshtml");
        }
    }
}
