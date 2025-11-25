using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RezerwacjeSalonu.Data;
using RezerwacjeSalonu.Models;

namespace RezerwacjeSalonu.Controllers
{
    [Authorize] 
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReservationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

    
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge(); 

            var reservations = await _context.Reservations
                .Include(r => r.Service)
                .Where(r => r.UserId == user.Id)
                .OrderBy(r => r.Date)
                .ToListAsync();

            return View(reservations);
        }

        public async Task<IActionResult> Create(int serviceId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return NotFound();

            var slots = await _context.TimeSlots
                .Where(t => t.ServiceId == serviceId && !t.IsBooked && t.Start > DateTime.Now)
                .OrderBy(t => t.Start)
                .ToListAsync();

            ViewBag.Service = service;
            ViewBag.Slots = slots;

            return View();
        }
        [Authorize]
        public async Task<IActionResult> My()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge(); // przekieruje do logowania, jeśli coś nie tak
            }

            var reservations = await _context.Reservations
                .Include(r => r.Service)
                .Where(r => r.UserId == user.Id)
                .OrderBy(r => r.Date)
                .ToListAsync();

            return View(reservations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int serviceId, int timeSlotId)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            
            var slot = await _context.TimeSlots
                .FirstOrDefaultAsync(t => t.Id == timeSlotId
                                       && t.ServiceId == serviceId
                                       && !t.IsBooked);

            if (slot == null)
            {
                
                ModelState.AddModelError("", "Wybrany termin nie jest już dostępny.");
                var slots = await _context.TimeSlots
                    .Where(t => t.ServiceId == serviceId && !t.IsBooked && t.Start > DateTime.Now)
                    .OrderBy(t => t.Start)
                    .ToListAsync();

                ViewBag.Service = service;
                ViewBag.Slots = slots;
                return View();
            }

            var reservation = new Reservation
            {
                ServiceId = serviceId,
                UserId = user.Id,
                Date = slot.Start,
                Status = "Pending"
            };

            
            slot.IsBooked = true;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Service)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == user.Id);

            if (reservation == null || reservation.Status != "Pending")
                return NotFound();

            return View(reservation);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DateTime date)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == user.Id);

            if (reservation == null || reservation.Status != "Pending")
                return NotFound();

            reservation.Date = date;
            _context.Update(reservation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == user.Id);

            if (reservation == null)
                return NotFound();

            reservation.Status = "Cancelled";

           
            var slot = await _context.TimeSlots
                .FirstOrDefaultAsync(t => t.ServiceId == reservation.ServiceId
                                       && t.Start == reservation.Date);

            if (slot != null)
            {
                slot.IsBooked = false;
            }

            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }
    }
}
