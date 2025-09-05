using Microsoft.AspNetCore.Mvc;
using Prueba_2_CS.Services;
using Prueba__2_CS.Models;

namespace Prueba_2_CS.Controllers
{
    public class UsersController : Controller
    {
        private readonly RandomUserService _userService;

        public UsersController(RandomUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var users = await _userService.GetUsersAsync(page, 10);
            ViewBag.CurrentPage = page;
            return View(users);
        }

        public async Task<IActionResult> Details(string email, int page = 1)
        {
            var users = await _userService.GetUsersAsync(page, 10);
            var user = users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return NotFound();

            return View(user);
        }
    }
}
