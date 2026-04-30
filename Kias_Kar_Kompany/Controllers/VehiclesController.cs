using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Kias_Kar_Kompany.Data;
using Kias_Kar_Kompany.Models;
using Microsoft.EntityFrameworkCore;

namespace Kias_Kar_Kompany.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly Kias_Kar_KompanyContext _context;

        public VehiclesController(Kias_Kar_KompanyContext context)
        {
            _context = context;
        }

        // GET: Vehicles
        public async Task<IActionResult> Index()
        {
            var vehicles = await _context.Vehicle
                .Include(v => v.Manufacturer)
                .ToListAsync();
            return View(vehicles);
        }

        // GET: Vehicles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var vehicle = await _context.Vehicle
                .Include(v => v.Manufacturer)
                .FirstOrDefaultAsync(m => m.VehicleId == id);

            if (vehicle == null)
                return NotFound();

            return View(vehicle);
        }

        // GET: Vehicles/Create
        public IActionResult Create()
        {
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturer, "Id", "Manufacturer_Name");
            ViewData["VehicleTypes"] = new SelectList(new[] { "Sedan", "SUV", "Truck", "Coupe", "Hatchback", "Van", "Convertible" });
            return View();
        }

        // POST: Vehicles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VehicleId,VehicleName,VehicleModel,VehiclePrice,VehicleType,VehicleImageURL")] Vehicle vehicle, int? ManufacturerId)
        {
            if (ModelState.IsValid)
            {
                if (ManufacturerId.HasValue)
                {
                    vehicle.Manufacturer = await _context.Manufacturer.FindAsync(ManufacturerId.Value);
                }
                _context.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturer, "Id", "Manufacturer_Name", ManufacturerId);
            ViewData["VehicleTypes"] = new SelectList(new[] { "Sedan", "SUV", "Truck", "Coupe", "Hatchback", "Van", "Convertible" }, vehicle.VehicleType);
            return View(vehicle);
        }

        // GET: Vehicles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var vehicle = await _context.Vehicle
                .Include(v => v.Manufacturer)
                .FirstOrDefaultAsync(v => v.VehicleId == id);

            if (vehicle == null)
                return NotFound();

            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturer, "Id", "Manufacturer_Name", vehicle.Manufacturer?.Id);
            ViewData["VehicleTypes"] = new SelectList(new[] { "Sedan", "SUV", "Truck", "Coupe", "Hatchback", "Van", "Convertible" }, vehicle.VehicleType);
            return View(vehicle);
        }

        // POST: Vehicles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VehicleId,VehicleName,VehicleModel,VehiclePrice,VehicleType,VehicleImageURL")] Vehicle vehicle, int? ManufacturerId)
        {
            if (id != vehicle.VehicleId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (ManufacturerId.HasValue)
                    {
                        vehicle.Manufacturer = await _context.Manufacturer.FindAsync(ManufacturerId.Value);
                    }
                    _context.Update(vehicle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehicleExists(vehicle.VehicleId))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturer, "Id", "Manufacturer_Name", ManufacturerId);
            ViewData["VehicleTypes"] = new SelectList(new[] { "Sedan", "SUV", "Truck", "Coupe", "Hatchback", "Van", "Convertible" }, vehicle.VehicleType);
            return View(vehicle);
        }

        // GET: Vehicles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var vehicle = await _context.Vehicle
                .Include(v => v.Manufacturer)
                .FirstOrDefaultAsync(m => m.VehicleId == id);

            if (vehicle == null)
                return NotFound();

            return View(vehicle);
        }

        // POST: Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicle.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicle.Remove(vehicle);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VehicleExists(int id)
        {
            return _context.Vehicle.Any(e => e.VehicleId == id);
        }
    }
}