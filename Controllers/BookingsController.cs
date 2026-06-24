using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(BookingFilterViewModel filter)
        {
            ViewData["EventTypeId"] = new SelectList(_context.EventTypes, "EventTypeId", "TypeName");
            ViewData["Venues"] = new SelectList(_context.Venues, "VenueId", "VenueName");

            var bookingsQuery = _context.Bookings
                .Include(b => b.Event).ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            if (filter.EventTypeId.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.Event.EventTypeId == filter.EventTypeId);
            }

            if (filter.StartDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate <= filter.EndDate.Value);
            }

            if (filter.OnlyAvailableVenues)
            {
                if (filter.StartDate.HasValue)
                {
                    // Get venue IDs that are NOT booked on the selected date
                    var unavailableVenueIds = await _context.Bookings
                        .Where(b => b.BookingDate == filter.StartDate.Value)
                        .Select(b => b.VenueId)
                        .ToListAsync();

                    bookingsQuery = bookingsQuery.Where(b => !unavailableVenueIds.Contains(b.VenueId));
                }
                else
                {
                    // Fall back to IsAvailable column if no date provided
                    bookingsQuery = bookingsQuery.Where(b => b.Venue.IsAvailable);
                }
            }

            filter.Results = await bookingsQuery.ToListAsync();
            return View(filter);
        }

        public async Task<IActionResult> Create()
        {
            var events = await _context.Events.ToListAsync();
            var venues = await _context.Venues.ToListAsync();

            ViewBag.Events = new SelectList(events, "EventId", "EventName");
            ViewBag.Venues = new SelectList(venues, "VenueId", "VenueName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,EventId,VenueId,BookingDate,UserName")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                bool isDoubleBooked = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId && b.BookingDate == booking.BookingDate);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date.");
                }
                else
                {
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Events = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewBag.Events = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,EventId,VenueId,BookingDate,UserName")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Events = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewBag.Venues = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id) => _context.Bookings.Any(e => e.BookingId == id);
    }
}
