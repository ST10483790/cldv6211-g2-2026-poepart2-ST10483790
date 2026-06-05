using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using EventEase.Services;

namespace EventEase.Controllers
{
    public class EventItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobService _blobService;

        public EventItemsController( ApplicationDbContext context,
 BlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: EventItems
        public async Task<IActionResult> Index()
        {
            return View(await _context.Events.ToListAsync());
        }

        // GET: EventItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events
                .FirstOrDefaultAsync(m => m.EventID == id);
            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // GET: EventItems/Create
        public IActionResult Create()
        {
            ViewBag.EventTypeID =
                new SelectList(
                    _context.EventTypes,
                    "EventTypeID",
                    "Name");

            return View();
        }

        // POST: EventItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventItem eventItem)
        {
            if (eventItem.ImageFile != null)
            {
                eventItem.ImageUrl =
                    await _blobService.UploadFileAsync(eventItem.ImageFile);
            }

            if (ModelState.IsValid)
            {
                _context.Add(eventItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["EventTypeID"] =
    new SelectList(
        _context.EventTypes,
        "EventTypeID",
        "Name",
        eventItem.EventTypeID);

            return View(eventItem);
        }

        // GET: EventItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            ViewData["EventTypeID"] =
    new SelectList(
        _context.EventTypes,
        "EventTypeID",
        "Name",
        eventItem.EventTypeID);

            return View(eventItem);
        }

        // POST: EventItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventItem eventItem)
        {
            if (id != eventItem.EventID)
            {
                return NotFound();
            }

            var existingEvent =
                await _context.Events.FindAsync(id);

            if (existingEvent == null)
            {
                return NotFound();
            }

            existingEvent.EventName = eventItem.EventName;
            existingEvent.Description = eventItem.Description;
            existingEvent.StartDate = eventItem.StartDate;
            existingEvent.EndDate = eventItem.EndDate;

            if (eventItem.ImageFile != null)
            {
                existingEvent.ImageUrl =
                    await _blobService.UploadFileAsync(eventItem.ImageFile);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: EventItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventItem = await _context.Events
                .FirstOrDefaultAsync(m => m.EventID == id);
            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // POST: EventItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool hasBookings =
                _context.Bookings.Any(
                    b => b.EventID == id);

            if (hasBookings)
            {
                TempData["Error"] =
                    "Cannot delete event because bookings exist.";

                return RedirectToAction(nameof(Index));
            }

            var eventItem =
                await _context.Events.FindAsync(id);

            if (eventItem != null)
            {
                _context.Events.Remove(eventItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EventItemExists(int id)
        {
            return _context.Events.Any(e => e.EventID == id);
        }

     

    }
}
