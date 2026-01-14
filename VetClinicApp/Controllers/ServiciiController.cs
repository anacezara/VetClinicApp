using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetClinicApp.Data;
using VetClinicApp.Models;

namespace VetClinicApp.Controllers
{
    public class ServiciiController : Controller
    {
        private readonly VetClinicContext _context;

        public ServiciiController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: Servicius
        public async Task<IActionResult> Index()
        {
            return View(await _context.Serviciu.ToListAsync());
        }

        // GET: Servicius/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviciu = await _context.Serviciu
                .FirstOrDefaultAsync(m => m.Id == id);
            if (serviciu == null)
            {
                return NotFound();
            }

            return View(serviciu);
        }

        // GET: Servicius/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Servicius/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NumeServiciu,Pret")] Serviciu serviciu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(serviciu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(serviciu);
        }

        // GET: Servicius/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviciu = await _context.Serviciu.FindAsync(id);
            if (serviciu == null)
            {
                return NotFound();
            }
            return View(serviciu);
        }

        // POST: Servicius/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NumeServiciu,Pret")] Serviciu serviciu)
        {
            if (id != serviciu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serviciu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiciuExists(serviciu.Id))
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
            return View(serviciu);
        }

        // GET: Servicius/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviciu = await _context.Serviciu
                .FirstOrDefaultAsync(m => m.Id == id);
            if (serviciu == null)
            {
                return NotFound();
            }

            return View(serviciu);
        }

        // POST: Servicius/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviciu = await _context.Serviciu.FindAsync(id);
            if (serviciu != null)
            {
                _context.Serviciu.Remove(serviciu);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServiciuExists(int id)
        {
            return _context.Serviciu.Any(e => e.Id == id);
        }
    }
}
