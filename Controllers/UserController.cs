using CodeFirstCRUD.Data;
using CodeFirstCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstCRUD.Controllers
{
    public class UserController : Controller
    {
        ApplicationDbContext _db;

        public UserController(ApplicationDbContext Context)
        {
            _db = Context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.Users.ToListAsync());
        }

        [HttpGet]
        public  IActionResult Create()
        {
            return View("~/Views/User/UserCreate.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Create(User _user)
        {
            return View(_user);
        }
    }
}
