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
    public class CeldumsController : Controller
    {
        private readonly ParkuContext _context;

        public CeldumsController(ParkuContext context)
        {
            _context = context;
        }

        // GET: Celdums
        public async Task<IActionResult> Index()
        {
            var parkuContext = _context.Celda.Include(c => c.ParqueaderoNavigation);
            return View(await parkuContext.ToListAsync());
        }

        // GET: Celdums/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdum = await _context.Celda
                .Include(c => c.ParqueaderoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celdum == null)
            {
                return NotFound();
            }

            return View(celdum);
        }

        // GET: Celdums/Create
        public IActionResult Create()
        {
            ViewData["Parqueadero"] = new SelectList(_context.Parqueaderos, "Id", "Id");
            return View();
        }

        // POST: Celdums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Parqueadero,Estado")] Celdum celdum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(celdum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Parqueadero"] = new SelectList(_context.Parqueaderos, "Id", "Id", celdum.Parqueadero);
            return View(celdum);
        }

        // GET: Celdums/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdum = await _context.Celda.FindAsync(id);
            if (celdum == null)
            {
                return NotFound();
            }
            ViewData["Parqueadero"] = new SelectList(_context.Parqueaderos, "Id", "Id", celdum.Parqueadero);
            return View(celdum);
        }

        // POST: Celdums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Parqueadero,Estado")] Celdum celdum)
        {
            if (id != celdum.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(celdum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CeldumExists(celdum.Id))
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
            ViewData["Parqueadero"] = new SelectList(_context.Parqueaderos, "Id", "Id", celdum.Parqueadero);
            return View(celdum);
        }

        // GET: Celdums/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var celdum = await _context.Celda
                .Include(c => c.ParqueaderoNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celdum == null)
            {
                return NotFound();
            }

            return View(celdum);
        }

        // POST: Celdums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var celdum = await _context.Celda.FindAsync(id);
            if (celdum != null)
            {
                _context.Celda.Remove(celdum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CeldumExists(int id)
        {
            return _context.Celda.Any(e => e.Id == id);
        }
    }
}
