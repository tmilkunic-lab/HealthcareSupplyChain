using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using HealthcareSupplyChain.Data;
using HealthcareSupplyChain.Models;


namespace HealthcareSupplyChain.Controllers
{
    public class InventoryTxnsController : Controller
    {
        private readonly SupplyContext _context;

        public InventoryTxnsController(SupplyContext context)
        {
            _context = context;
        }


        // ---------- helpers ----------
        private void LoadLookups(string? loc = null, string? item = null, string? type = null)
        {
            ViewData["ParLocationCode"] = new SelectList(
                _context.ParLocations.OrderBy(l => l.Name),
                "Code", "Name", loc);

            ViewData["ItemNumber"] = new SelectList(
                _context.Items.OrderBy(i => i.ItemNumber)
                    .Select(i => new { i.ItemNumber, Label = i.ItemNumber + " - " + i.Description }),
                "ItemNumber", "Label", item);

            ViewData["Type"] = new SelectList(new[] { "Receipt", "Usage" }, type);
        }

        // normalize sign so: Receipt = positive, Usage = negative
        private static int NormalizeSignedQty(string type, int qtyAbs)
            => type == "Usage" ? -Math.Abs(qtyAbs) : Math.Abs(qtyAbs);

        // ---------- Index ----------
        public async Task<IActionResult> Index()
        {
            var q = _context.InventoryTxns
                .Include(t => t.Item)
                .Include(t => t.ParLocation)
                .OrderByDescending(t => t.Date)
                .ThenBy(t => t.ItemNumber);

            return View(await q.ToListAsync());
        }

        // ---------- Details ----------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var txn = await _context.InventoryTxns
                .Include(t => t.Item)
                .Include(t => t.ParLocation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (txn == null) return NotFound();
            return View(txn);
        }

        // ---------- Create ----------
        public IActionResult Create()
        {
            LoadLookups();
            // default today
            vavar model = new InventoryTxn { Date = DateTime.Today, Type = "Receipt" };

            return View(model);
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Date,Type,ItemNumber,ParLocationCode,Quantity")] InventoryTxn model)

        {
            if (!ModelState.IsValid)
            {
                LoadLookups(model.ParLocationCode, model.ItemNumber, model.Type);
                return View(model);
            }
            model.Quantity = NormalizeSignedQty(model.Type, model.Quantity);
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ---------- Edit ----------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var model = await _context.InventoryTxns.FindAsync(id);
            if (model == null) return NotFound();

            
            var inferredType = model.Quantity < 0 ? "Usage" : "Receipt";
            model.Type = inferredType;

            LoadLookups(model.ParLocationCode, model.ItemNumber, model.Type);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Type,ItemNumber,ParLocationCode,Quantity")] InventoryTxn model)

        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    model.Quantity = NormalizeSignedQty(model.Type, model.Quantity);
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.InventoryTxns.AnyAsync(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadLookups(model.ParLocationCode, model.ItemNumber, model.Type);
            return View(model);
        }

        // ---------- Delete ----------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var txn = await _context.InventoryTxns
                .Include(t => t.Item)
                .Include(t => t.ParLocation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (txn == null) return NotFound();
            return View(txn);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var txn = await _context.InventoryTxns.FindAsync(id);
            if (txn != null)
            {
                _context.InventoryTxns.Remove(txn);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
