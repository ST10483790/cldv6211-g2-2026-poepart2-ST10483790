using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public IActionResult Index(string search)
        {
            var query = from b in _context.Bookings
                        join v in _context.Venues on b.VenueID equals v.VenueID
                        join e in _context.Events on b.EventID equals e.EventID
                        select new EventEase.ViewModels.BookingViewModel
                        {
                            BookingID = b.BookingID,
                            VenueName = v.VenueName,
                            EventName = e.EventName,
                            StartDateTime = b.StartDateTime,
                            EndDateTime = b.EndDateTime
                         
                        };
            
            
            
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.EventName.Contains(search) ||
                    x.BookingID.ToString().Contains(search));
            }

            //return View(query.ToList());
            var result = query.ToList();

            return View(result);
        }
        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.EventItem)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName");
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName");

            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            var exists = _context.Bookings.Any(b =>
                b.VenueID == booking.VenueID &&
                b.StartDateTime == booking.StartDateTime&&
                b.EndDateTime == booking.EndDateTime);

            var overlap = _context.Bookings.Any(b =>
             b.VenueID == booking.VenueID &&
             booking.StartDateTime < b.EndDateTime &&
             booking.EndDateTime > b.StartDateTime);
           
            
            if (overlap)
            {
                ModelState.AddModelError("", "This Venue aldreay has a booking during the selected " +
                    "time, please selct a different time");
            }

            if (booking.EndDateTime <= booking.StartDateTime)
            {
                ModelState.AddModelError("",
                    "End time must be after start time.");
            }

            if (exists)
            {
                ModelState.AddModelError("", "This venue is already booked for this date.");

                ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName", booking.VenueID);
                ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName", booking.EventID);

                return View(booking);
            }

            if (ModelState.IsValid)
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName", booking.VenueID);

            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName", booking.EventID);

            var exists =
     _context.Bookings.Any(b =>
         b.BookingID != booking.BookingID &&
         b.VenueID == booking.VenueID &&
         b.StartDateTime == booking.StartDateTime &&
                b.EndDateTime == booking.EndDateTime);

            var overlap = _context.Bookings.Any(b =>
             b.VenueID == booking.VenueID &&
             booking.StartDateTime < b.EndDateTime &&
             booking.EndDateTime > b.StartDateTime);

            if (booking.EndDateTime <= booking.StartDateTime)
            {
                ModelState.AddModelError("",
                    "End time must be after start time.");
            }

            if (exists)
            {
                ModelState.AddModelError(
                    "",
                    "This venue is already booked for this date.");

                ViewData["VenueID"] =
                    new SelectList(
                        _context.Venues,
                        "VenueID",
                        "VenueName",
                        booking.VenueID);

                ViewData["EventID"] =
                    new SelectList(
                        _context.Events,
                        "EventID",
                        "EventName",
                        booking.EventID);
               
            } return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingID,VenueID,EventID,StartDateTime,EndDateTime")] Booking booking)
        {
            if (id != booking.BookingID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName", booking.EventID);
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Location", booking.VenueID);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.EventItem)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingID == id);
        }
    }
}
