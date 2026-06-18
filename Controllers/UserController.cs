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
            return View("~/Views/User/UserIndex.cshtml",await _db.Users.ToListAsync());
        }

        [HttpGet]
        public  IActionResult Create()
        { 
            return View("~/Views/User/UserCreate.cshtml");
        }

        [HttpGet]
        public IActionResult Edit(int? Id)
        {
            User _user = _db.Users.ToList().FirstOrDefault(x => x.UserId == Id);
            return View("~/Views/User/UserEdit.cshtml", _user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int UserId,[Bind("UserId,UserName,Addess,MobileNo")] User _user)
        {
            if(ModelState.IsValid)
            {
                _db.Update(_user);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(_user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("UserName,Addess,MobileNo")] User _user)
        {
            if(ModelState.IsValid)
            {
                _db.Add(_user);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(_user);
        }
    }
}
