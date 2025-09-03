using HotelBooking.Data;
using HotelBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Controllers
{
    [Authorize] // khách hàng phải đăng nhập
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // Trang xem lịch sử đặt phòng
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var bookings = await _db.Bookings
                .Include(b => b.Room)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
            return View(bookings);
        }

        // Trang tạo đặt phòng mới
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Rooms = await _db.Rooms.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (checkOut <= checkIn)
            {
                ModelState.AddModelError("", "Ngày check-out phải lớn hơn check-in.");
                ViewBag.Rooms = await _db.Rooms.ToListAsync();
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            var room = await _db.Rooms.FindAsync(roomId);
            if (room == null) return NotFound();

            var booking = new Booking
            {
                UserId = user.Id,
                RoomId = room.Id,
                CheckIn = checkIn,
                CheckOut = checkOut,
                UnitPrice = room.PricePerNight,
                Status = "Confirmed"
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đặt phòng thành công!";
            return RedirectToAction(nameof(Index));
        }

        // Thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int bookingId)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == user.Id);

            if (booking == null) return NotFound();

            booking.Status = "Paid";
            booking.PaymentRef = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}";
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thanh toán thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
