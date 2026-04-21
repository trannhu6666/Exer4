using Exer4.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Exer4MvcCore.Controllers
{
    public class AccountController : Controller
    {
        private readonly SaleDbContext _context;

        public AccountController(SaleDbContext context)
        {
            _context = context;
        }

        // 1. Hiển thị trang Đăng Nhập (GET)
        [HttpGet]
        public IActionResult Login()
        {
            // Xóa session cũ
            HttpContext.SignOutAsync("MyCookieAuth");
            return View();
        }

        // 2. Xử lý dữ liệu Đăng Nhập (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password);

            if (user == null)
            {
                ViewBag.ErrorMessage = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            // Đăng nhập thành công, đá về Trang Chủ
            return RedirectToAction("Index", "Home");
        }

        // 3. Xử lý Đăng Xuất
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "Account");
        }
    }
}