using HotelBooking.Data;
using HotelBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ admin mới truy cập
    public class MembersController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MembersController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Trang danh sách khách hàng
        public async Task<IActionResult> Index()
        {
            var members = await _db.Users.ToListAsync();
            return View(members);
        }

        // Thêm Member (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Thêm Member (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fullName, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email và mật khẩu là bắt buộc.";
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true
            };

            var userManager = HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "User");
                TempData["SuccessMessage"] = "Thêm khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }
        }

        // Chỉnh sửa Member (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var member = await _db.Users.FindAsync(id);
            if (member == null) return NotFound();
            return View(member);
        }

        // Chỉnh sửa Member (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ApplicationUser model)
        {
            if (!ModelState.IsValid) return View(model);

            var member = await _db.Users.FindAsync(model.Id);
            if (member == null) return NotFound();

            member.FullName = model.FullName;
            member.PhoneNumber = model.PhoneNumber;

            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật thành công!";
            return RedirectToAction(nameof(Index));
        }

        // Xóa Member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var member = await _db.Users.FindAsync(id);
            if (member == null) return NotFound();

            _db.Users.Remove(member);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa khách hàng thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
