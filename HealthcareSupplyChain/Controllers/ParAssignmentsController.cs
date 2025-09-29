using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using HealthcareSupplyChain.Data;
using HealthcareSupplyChain.Models;


namespace HealthcareSupplyChain.Controllers
{
    public class ParAssignmentsController : Controller
    {
        private readonly SupplyContext _context;

        public ParAssignmentsController(SupplyContext context)
        {
            _context = context;
        }

        // ---------- Helpers ----------
        private void LoadLookups(string? selectedLoc = null, string? selectedItem = null)
        {
            ViewData["ParLocationCode"] = new SelectList(
                _context.ParLocations.OrderBy(l => l.Name),
                "Code", "Name", selectedLoc);

            ViewData["ItemNumber"] = new SelectList(
                _context.Items
                    .OrderBy(i => i.ItemNumber)
                    .Select(i => new { i.ItemNumber, Label = i.ItemNumber + " - " + i.Description }),
                "ItemNumber", "Label", selectedItem);
        }

        private bool Exists(string parLocationCode, string itemNumber) =>
            _context.ParAssignments.Any(e => e.ParLocationCode == parLocationCode && e.ItemNumber == itemNumber);

        // ---------- Index ----------
        public async Task<IActionResult> Index()
        {
            var q = _context.ParAssignments
                .Include(p => p.ParLocation).ThenInclude(l => l.CostCenter)
                .Include(p => p.Item)
                .OrderBy(p => p.ParLocation.Name).ThenBy(p => p.ItemNumber);

            return View(await q.ToListAsync());
        }

        // ---------- Details ----------
        public async Task<IActionResult> Details(string? parLocationCode, string? itemNumber)
        {
            if (parLocationCode == null || itemNumber == null) return NotFound();

            var entity = await _context.ParAssignments
                .Include(p => p.ParLocation).ThenInclude(l => l.CostCenter)
                .Include(p => p.Item)
                .FirstOrDefaultAsync(m => m.ParLocationCode == parLocationCode && m.ItemNumber == itemNumber);

            if (entity == null) return NotFound();
            return View(entity);
        }

        // ---------- Create ----------
        public IActionResult Create()
        {
            LoadLookups();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ParLocationCode,ItemNumber,ParQty")] ParAssignment model)
        {
            if (Exists(model.ParLocationCode, model.ItemNumber))
                ModelState.AddModelError("", "This item is already assigned to the selected PAR Location.");

            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadLookups(model.ParLocationCode, model.ItemNumber);
            return View(model);
        }

        // ---------- Edit ----------
        public async Task<IActionResult> Edit(string? parLocationCode, string? itemNumber)
        {
            if (parLocationCode == null || itemNumber == null) return NotFound();

            var entity = await _context.ParAssignments.FindAsync(parLocationCode, itemNumber);
            if (entity == null) return NotFound();

           
            LoadLookups(entity.ParLocationCode, entity.ItemNumber);
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string parLocationCode, string itemNumber, [Bind("ParLocationCode,ItemNumber,ParQty")] ParAssignment model)
        {
            if (parLocationCode != model.ParLocationCode || itemNumber != model.ItemNumber) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Exists(model.ParLocationCode, model.ItemNumber)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadLookups(model.ParLocationCode, model.ItemNumber);
            return View(model);
        }

        // ---------- Delete ----------
        public async Task<IActionResult> Delete(string? parLocationCode, string? itemNumber)
        {
            if (parLocationCode == null || itemNumber == null) return NotFound();

            var entity = await _context.ParAssignments
                .Include(p => p.ParLocation).ThenInclude(l => l.CostCenter)
                .Include(p => p.Item)
                .FirstOrDefaultAsync(m => m.ParLocationCode == parLocationCode && m.ItemNumber == itemNumber);

            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string parLocationCode, string itemNumber)
        {
            var entity = await _context.ParAssignments.FindAsync(parLocationCode, itemNumber);
            if (entity != null)
            {
                _context.ParAssignments.Remove(entity);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
