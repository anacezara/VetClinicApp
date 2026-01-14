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
    public class ProprietariController : Controller
    {
        private readonly VetClinicContext _context;

        public ProprietariController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: Proprietari
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var proprietari = from p in _context.Proprietar
                              select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                proprietari = proprietari.Where(s => s.Nume.Contains(searchString) || s.Prenume.Contains(searchString));
            }
            
            return View(await proprietari.AsNoTracking().ToListAsync());
        }

        // GET: Proprietari/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proprietar = await _context.Proprietar
        .Include(p => p.Animale) 
        .AsNoTracking()          
        .FirstOrDefaultAsync(m => m.Id == id);
            if (proprietar == null)
            {
                return NotFound();
            }

            return View(proprietar);
        }

        // GET: Proprietari/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Proprietari/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nume,Prenume,Email,Telefon")] Proprietar proprietar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proprietar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(proprietar);
        }

        // GET: Proprietari/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proprietar = await _context.Proprietar.FindAsync(id);
            if (proprietar == null)
            {
                return NotFound();
            }
            return View(proprietar);
        }

        // POST: Proprietari/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nume,Prenume,Email,Telefon")] Proprietar proprietar)
        {
            if (id != proprietar.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proprietar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProprietarExists(proprietar.Id))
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
            return View(proprietar);
        }

        // GET: Proprietari/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proprietar = await _context.Proprietar
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proprietar == null)
            {
                return NotFound();
            }

            return View(proprietar);
        }

        // POST: Proprietari/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proprietar = await _context.Proprietar.FindAsync(id);
            if (proprietar != null)
            {
                _context.Proprietar.Remove(proprietar);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProprietarExists(int id)
        {
            return _context.Proprietar.Any(e => e.Id == id);
        }
    }
}
