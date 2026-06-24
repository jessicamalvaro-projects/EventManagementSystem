using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType)
                .ToListAsync();
            return View(events);
        }

        public IActionResult Create()
        {
            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName");
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "TypeName");


            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventName,EventDate,Description,VenueId,EventTypeId")] Event evt)
        {
            if (ModelState.IsValid)
            {
                var venue = await _context.Venues.FirstOrDefaultAsync(v => v.VenueId == evt.VenueId);
                if (venue == null)
                {
                    ModelState.AddModelError("VenueId", "The selected venue does not exist.");
                    return View(evt);
                }

                evt.ImageUrl = venue.ImageUrl;
                _context.Add(evt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", evt.VenueId);
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", evt.EventTypeId);
            return View(evt);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var evt = await _context.Events.FindAsync(id);
            if (evt == null) return NotFound();

            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", evt.VenueId);
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", evt.EventTypeId);
            return View(evt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventName,Description,EventDate,VenueId,EventTypeId")] Event evt)
        {
            if (id != evt.EventId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var venue = await _context.Venues.FirstOrDefaultAsync(v => v.VenueId == evt.VenueId);
                    if (venue != null)
                    {
                        evt.ImageUrl = venue.ImageUrl;
                    }

                    _context.Update(evt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.EventId == id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", evt.VenueId);
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "TypeName", evt.EventTypeId);
            return View(evt);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var evt = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (evt == null) return NotFound();
            return View(evt);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null) return NotFound();

            var hasBookings = await _context.Bookings.AnyAsync(b => b.EventId == id);
            if (hasBookings)
            {
                TempData["Error"] = "Cannot delete this event. It has active bookings.";
                return RedirectToAction(nameof(Index));
            }

            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
