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
    public class ParqueaderoesController : Controller
    {
        private readonly ParkuContext _context;

        public ParqueaderoesController(ParkuContext context)
        {
            _context = context;
        }

        // GET: Parqueaderoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Parqueaderos.ToListAsync());
        }

        // GET: Parqueaderoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueadero = await _context.Parqueaderos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parqueadero == null)
            {
                return NotFound();
            }

            return View(parqueadero);
        }

        // GET: Parqueaderoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Parqueaderoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Estado")] Parqueadero parqueadero)
        {
            if (ModelState.IsValid)
            {
                _context.Add(parqueadero);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(parqueadero);
        }

        // GET: Parqueaderoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueadero = await _context.Parqueaderos.FindAsync(id);
            if (parqueadero == null)
            {
                return NotFound();
            }
            return View(parqueadero);
        }

        // POST: Parqueaderoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Estado")] Parqueadero parqueadero)
        {
            if (id != parqueadero.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parqueadero);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParqueaderoExists(parqueadero.Id))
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
            return View(parqueadero);
        }

        // GET: Parqueaderoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parqueadero = await _context.Parqueaderos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (parqueadero == null)
            {
                return NotFound();
            }

            return View(parqueadero);
        }

        // POST: Parqueaderoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parqueadero = await _context.Parqueaderos.FindAsync(id);
            if (parqueadero != null)
            {
                _context.Parqueaderos.Remove(parqueadero);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ParqueaderoExists(int id)
        {
            return _context.Parqueaderos.Any(e => e.Id == id);
        }
    }
}
