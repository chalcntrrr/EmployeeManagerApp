using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EquipmentController> _logger;

        public EquipmentController(ApplicationDbContext context, ILogger<EquipmentController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Equipment
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var equipmentList = await _context.Equipment
                .AsNoTracking()
                .OrderBy(e => e.ItemName)
                .ToListAsync();

            return View(equipmentList);
        }

        // GET: /Equipment/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Equipment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
        {
            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            try
            {
                _context.Add(equipment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Equipment was added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while creating equipment.");
                ModelState.AddModelError(string.Empty,
                    "Unable to save changes. Please try again, and contact support if the problem persists.");
                return View(equipment);
            }
        }

        // GET: /Equipment/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
        {
            if (id != equipment.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            try
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Equipment was updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EquipmentExists(equipment.Id))
                {
                    return NotFound();
                }

                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while updating equipment with Id {Id}.", equipment.Id);
                ModelState.AddModelError(string.Empty,
                    "Unable to save changes. Please try again, and contact support if the problem persists.");
                return View(equipment);
            }
        }

        // GET: /Equipment/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid delete request.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var equipment = await _context.Equipment.FindAsync(id);
                if (equipment != null)
                {
                    _context.Equipment.Remove(equipment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Equipment was deleted successfully.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error while deleting equipment with Id {Id}.", id);
                TempData["ErrorMessage"] = "Unable to delete the equipment. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<bool> EquipmentExists(int id)
        {
            return await _context.Equipment.AnyAsync(e => e.Id == id);
        }
    }
}