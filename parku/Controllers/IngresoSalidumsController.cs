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
    public class IngresoSalidumsController : Controller
    {
        private readonly ParkuContext _context;

        public IngresoSalidumsController(ParkuContext context)
        {
            _context = context;
        }

        // GET: IngresoSalidums
        public async Task<IActionResult> Index()
        {
            var parkuContext = _context.IngresoSalida.Include(i => i.CeldaNavigation).Include(i => i.VehiculoNavigation);
            return View(await parkuContext.ToListAsync());
        }

        // GET: IngresoSalidums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingresoSalidum = await _context.IngresoSalida
                .Include(i => i.CeldaNavigation)
                .Include(i => i.VehiculoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ingresoSalidum == null)
            {
                return NotFound();
            }

            return View(ingresoSalidum);
        }

        // GET: IngresoSalidums/Create
        public IActionResult Create()
        {
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id");
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id");
            return View();
        }

        // POST: IngresoSalidums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Tipo,Vehiculo,Celda,FechaHora")] IngresoSalidum ingresoSalidum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ingresoSalidum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", ingresoSalidum.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", ingresoSalidum.Vehiculo);
            return View(ingresoSalidum);
        }

        // GET: IngresoSalidums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingresoSalidum = await _context.IngresoSalida.FindAsync(id);
            if (ingresoSalidum == null)
            {
                return NotFound();
            }
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", ingresoSalidum.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", ingresoSalidum.Vehiculo);
            return View(ingresoSalidum);
        }

        // POST: IngresoSalidums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Tipo,Vehiculo,Celda,FechaHora")] IngresoSalidum ingresoSalidum)
        {
            if (id != ingresoSalidum.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ingresoSalidum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IngresoSalidumExists(ingresoSalidum.Id))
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
            ViewData["Celda"] = new SelectList(_context.Celda, "Id", "Id", ingresoSalidum.Celda);
            ViewData["Vehiculo"] = new SelectList(_context.Vehiculos, "Id", "Id", ingresoSalidum.Vehiculo);
            return View(ingresoSalidum);
        }

        // GET: IngresoSalidums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ingresoSalidum = await _context.IngresoSalida
                .Include(i => i.CeldaNavigation)
                .Include(i => i.VehiculoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ingresoSalidum == null)
            {
                return NotFound();
            }

            return View(ingresoSalidum);
        }

        // POST: IngresoSalidums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ingresoSalidum = await _context.IngresoSalida.FindAsync(id);
            if (ingresoSalidum != null)
            {
                _context.IngresoSalida.Remove(ingresoSalidum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IngresoSalidumExists(int id)
        {
            return _context.IngresoSalida.Any(e => e.Id == id);
        }
    }
}
