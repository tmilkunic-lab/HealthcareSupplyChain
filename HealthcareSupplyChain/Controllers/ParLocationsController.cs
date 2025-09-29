using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using HealthcareSupplyChain.Data;     // SupplyContext
using HealthcareSupplyChain.Models;   // ParLocation, CostCenter

namespace HealthcareSupplyChain.Controllers
{
    public class ParLocationsController : Controller
    {
        private readonly SupplyContext _context;

        public ParLocationsController(SupplyContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var data = _context.ParLocations
                .Include(p => p.CostCenter)
                .OrderBy(p => p.Name);
            return View(await data.ToListAsync());
        }

        
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var parLocation = await _context.ParLocations
                .Include(p => p.CostCenter)
                .FirstOrDefaultAsync(m => m.Code == id);

            if (parLocation == null) return NotFound();
            return View(parLocation);
        }

        
        private void LoadCostCenters(object selected = null)
        {
            ViewData["CostCenterCode"] = new SelectList(
                _context.CostCenters
                    .OrderBy(c => c.Name),
                "Code", "Name", selected);
        }

        //  ParLocations/Create
        public IActionResult Create()
        {
            LoadCostCenters();
            return View();
        }

        //  ParLocations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,CostCenterCode")] ParLocation parLocation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(parLocation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            
            LoadCostCenters(parLocation.CostCenterCode);
            return View(parLocation);
        }

        //  ParLocations/Edit/ED-C2-05
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var parLocation = await _context.ParLocations.FindAsync(id);
            if (parLocation == null) return NotFound();

            LoadCostCenters(parLocation.CostCenterCode);
            return View(parLocation);
        }

        // ParLocations/Edit/ED-C2-05
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Code,Name,CostCenterCode")] ParLocation parLocation)
        {
            if (id != parLocation.Code) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parLocation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParLocationExists(parLocation.Code)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadCostCenters(parLocation.CostCenterCode);
            return View(parLocation);
        }

        
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var parLocation = await _context.ParLocations
                .Include(p => p.CostCenter)
                .FirstOrDefaultAsync(m => m.Code == id);

            if (parLocation == null) return NotFound();
            return View(parLocation);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var parLocation = await _context.ParLocations.FindAsync(id);
            if (parLocation != null)
            {
                _context.ParLocations.Remove(parLocation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ParLocationExists(string id)
            => _context.ParLocations.Any(e => e.Code == id);
    }
}
