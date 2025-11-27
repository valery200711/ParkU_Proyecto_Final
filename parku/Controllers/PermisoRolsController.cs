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
    public class PermisoRolsController : Controller
    {
        private readonly ParkuContext _context;

        public PermisoRolsController(ParkuContext context)
        {
            _context = context;
        }

        // GET: PermisoRols
        public async Task<IActionResult> Index()
        {
            var parkuContext = _context.PermisoRols.Include(p => p.PermisoNavigation).Include(p => p.RolNavigation);
            return View(await parkuContext.ToListAsync());
        }

        // GET: PermisoRols/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoRol = await _context.PermisoRols
                .Include(p => p.PermisoNavigation)
                .Include(p => p.RolNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (permisoRol == null)
            {
                return NotFound();
            }

            return View(permisoRol);
        }

        // GET: PermisoRols/Create
        public IActionResult Create()
        {
            ViewData["Permiso"] = new SelectList(_context.Permisos, "Id", "Id");
            ViewData["Rol"] = new SelectList(_context.Rols, "Id", "Id");
            return View();
        }

        // POST: PermisoRols/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Rol,Permiso")] PermisoRol permisoRol)
        {
            if (ModelState.IsValid)
            {
                _context.Add(permisoRol);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Permiso"] = new SelectList(_context.Permisos, "Id", "Id", permisoRol.Permiso);
            ViewData["Rol"] = new SelectList(_context.Rols, "Id", "Id", permisoRol.Rol);
            return View(permisoRol);
        }

        // GET: PermisoRols/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoRol = await _context.PermisoRols.FindAsync(id);
            if (permisoRol == null)
            {
                return NotFound();
            }
            ViewData["Permiso"] = new SelectList(_context.Permisos, "Id", "Id", permisoRol.Permiso);
            ViewData["Rol"] = new SelectList(_context.Rols, "Id", "Id", permisoRol.Rol);
            return View(permisoRol);
        }

        // POST: PermisoRols/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Rol,Permiso")] PermisoRol permisoRol)
        {
            if (id != permisoRol.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(permisoRol);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PermisoRolExists(permisoRol.Id))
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
            ViewData["Permiso"] = new SelectList(_context.Permisos, "Id", "Id", permisoRol.Permiso);
            ViewData["Rol"] = new SelectList(_context.Rols, "Id", "Id", permisoRol.Rol);
            return View(permisoRol);
        }

        // GET: PermisoRols/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoRol = await _context.PermisoRols
                .Include(p => p.PermisoNavigation)
                .Include(p => p.RolNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (permisoRol == null)
            {
                return NotFound();
            }

            return View(permisoRol);
        }

        // POST: PermisoRols/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var permisoRol = await _context.PermisoRols.FindAsync(id);
            if (permisoRol != null)
            {
                _context.PermisoRols.Remove(permisoRol);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PermisoRolExists(int id)
        {
            return _context.PermisoRols.Any(e => e.Id == id);
        }
    }
}
