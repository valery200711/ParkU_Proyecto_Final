using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using parku.Models;

namespace parku.Controllers
{
    public class CeldaParqueosController : Controller
    {
        private readonly ParkuContext _context;

        public CeldaParqueosController(ParkuContext context)
        {
            _context = context;
        }

        // GET: CeldaParqueos
        public async Task<IActionResult> Index()
        {
            var parkuContext = _context.CeldaParqueos.Include(c => c.CeldaNavigation).Include(c => c.VehiculoNavigation);
            return View(await parkuContext.ToListAsync());
        }

        // GET: CeldaParqueos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdaParqueo = await _context.CeldaParqueos
                .Include(c => c.CeldaNavigation)
                .Include(c => c.VehiculoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celdaParqueo == null)
            {
                return NotFound();
            }

            return View(celdaParqueo);
        }

        // GET: CeldaParqueos/Create
        public IActionResult Create()
        {
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id");
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id");
            return View();
        }

        // POST: CeldaParqueos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Vehiculo,Celda")] CeldaParqueo celdaParqueo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(celdaParqueo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", celdaParqueo.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", celdaParqueo.Vehiculo);
            return View(celdaParqueo);
        }

        // GET: CeldaParqueos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdaParqueo = await _context.CeldaParqueos.FindAsync(id);
            if (celdaParqueo == null)
            {
                return NotFound();
            }
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", celdaParqueo.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", celdaParqueo.Vehiculo);
            return View(celdaParqueo);
        }

        // POST: CeldaParqueos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Vehiculo,Celda")] CeldaParqueo celdaParqueo)
        {
            if (id != celdaParqueo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(celdaParqueo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CeldaParqueoExists(celdaParqueo.Id))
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
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", celdaParqueo.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", celdaParqueo.Vehiculo);
            return View(celdaParqueo);
        }

        // GET: CeldaParqueos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdaParqueo = await _context.CeldaParqueos
                .Include(c => c.CeldaNavigation)
                .Include(c => c.VehiculoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celdaParqueo == null)
            {
                return NotFound();
            }

            return View(celdaParqueo);
        }

        // POST: CeldaParqueos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var celdaParqueo = await _context.CeldaParqueos.FindAsync(id);
            if (celdaParqueo != null)
            {
                _context.CeldaParqueos.Remove(celdaParqueo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CeldaParqueoExists(int id)
        {
            return _context.CeldaParqueos.Any(e => e.Id == id);
        }
    }
}
