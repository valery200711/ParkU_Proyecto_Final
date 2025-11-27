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
    public class PqrsController : Controller
    {
        private readonly ParkuContext _context;

        public PqrsController(ParkuContext context)
        {
            _context = context;
        }

        // GET: Pqrs
        public async Task<IActionResult> Index()
        {
            var parkuContext = _context.Pqrs.Include(p => p.UsuarioNavigation);
            return View(await parkuContext.ToListAsync());
        }

        // GET: Pqrs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pqr = await _context.Pqrs
                .Include(p => p.UsuarioNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pqr == null)
            {
                return NotFound();
            }

            return View(pqr);
        }

        // GET: Pqrs/Create
        public IActionResult Create()
        {
            ViewData["Usuario"] = new SelectList(_context.Usuarios, "Id", "Id");
            return View();
        }

        // POST: Pqrs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Usuario,Descripcion,Estado,FechaCreacion")] Pqr pqr)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pqr);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Usuario"] = new SelectList(_context.Usuarios, "Id", "Id", pqr.Usuario);
            return View(pqr);
        }

        // GET: Pqrs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pqr = await _context.Pqrs.FindAsync(id);
            if (pqr == null)
            {
                return NotFound();
            }
            ViewData["Usuario"] = new SelectList(_context.Usuarios, "Id", "Id", pqr.Usuario);
            return View(pqr);
        }

        // POST: Pqrs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Usuario,Descripcion,Estado,FechaCreacion")] Pqr pqr)
        {
            if (id != pqr.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pqr);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PqrExists(pqr.Id))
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
            ViewData["Usuario"] = new SelectList(_context.Usuarios, "Id", "Id", pqr.Usuario);
            return View(pqr);
        }

        // GET: Pqrs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pqr = await _context.Pqrs
                .Include(p => p.UsuarioNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pqr == null)
            {
                return NotFound();
            }

            return View(pqr);
        }

        // POST: Pqrs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pqr = await _context.Pqrs.FindAsync(id);
            if (pqr != null)
            {
                _context.Pqrs.Remove(pqr);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PqrExists(int id)
        {
            return _context.Pqrs.Any(e => e.Id == id);
        }
    }
}
