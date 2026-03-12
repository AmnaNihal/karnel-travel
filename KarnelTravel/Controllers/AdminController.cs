using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KarnelTravel.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Dashboard()
        {
            int userCount = _userManager.Users.Count();
            ViewBag.UserCount = userCount;

           
            return View();
        } 
    }
}
