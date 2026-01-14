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
    public class ProgramariController : Controller
    {
        private readonly VetClinicContext _context;

        public ProgramariController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: Programari
        public async Task<IActionResult> Index(string sortOrder, DateTime? startDate, DateTime? endDate)
        {
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";

            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            var programari = from p in _context.Programare
                             .Include(p => p.Animal)
                             .Include(p => p.Medic)
                             .Include(p => p.Serviciu)
                             select p;

            if (startDate.HasValue)
            {
                programari = programari.Where(p => p.Data >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                programari = programari.Where(p => p.Data <= endDate.Value);
            }

            switch (sortOrder)
            {
                case "date_desc":
                    programari = programari.OrderByDescending(p => p.Data);
                    break;
                default:
                    programari = programari.OrderBy(p => p.Data);
                    break;
            }

            return View(await programari.AsNoTracking().ToListAsync());
        }

        // GET: Programari/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programare = await _context.Programare
                .Include(p => p.Animal)
                .Include(p => p.Medic)
                .Include(p => p.Serviciu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programare == null)
            {
                return NotFound();
            }

            return View(programare);
        }

        // GET: Programari/Create
        public IActionResult Create()
        {
            ViewData["AnimalId"] = new SelectList(_context.Animal, "Id", "Nume");
            ViewData["MedicId"] = new SelectList(_context.Medic, "Id", "Nume");
            ViewData["ServiciuId"] = new SelectList(_context.Serviciu, "Id", "NumeServiciu");
            return View();
        }

        // POST: Programari/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Data,Diagnostic,AnimalId,MedicId,ServiciuId")] Programare programare)
        {
            if (ModelState.IsValid)
            {
                _context.Add(programare);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AnimalId"] = new SelectList(_context.Animal, "Id", "Nume", programare.AnimalId);
            ViewData["MedicId"] = new SelectList(_context.Medic, "Id", "Nume", programare.MedicId);
            ViewData["ServiciuId"] = new SelectList(_context.Serviciu, "Id", "NumeServiciu", programare.ServiciuId);
            return View(programare);
        }

        // GET: Programari/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programare = await _context.Programare.FindAsync(id);
            if (programare == null)
            {
                return NotFound();
            }
            ViewData["AnimalId"] = new SelectList(_context.Animal, "Id", "Nume", programare.AnimalId);
            ViewData["MedicId"] = new SelectList(_context.Medic, "Id", "Nume", programare.MedicId);
            ViewData["ServiciuId"] = new SelectList(_context.Serviciu, "Id", "NumeServiciu", programare.ServiciuId);
            return View(programare);
        }

        // POST: Programari/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Data,Diagnostic,AnimalId,MedicId,ServiciuId")] Programare programare)
        {
            if (id != programare.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(programare);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProgramareExists(programare.Id))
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
            ViewData["AnimalId"] = new SelectList(_context.Animal, "Id", "Nume", programare.AnimalId);
            ViewData["MedicId"] = new SelectList(_context.Medic, "Id", "Nume", programare.MedicId);
            ViewData["ServiciuId"] = new SelectList(_context.Serviciu, "Id", "NumeServiciu", programare.ServiciuId);
            return View(programare);
        }

        // GET: Programari/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programare = await _context.Programare
                .Include(p => p.Animal)
                .Include(p => p.Medic)
                .Include(p => p.Serviciu)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programare == null)
            {
                return NotFound();
            }

            return View(programare);
        }

        // POST: Programari/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var programare = await _context.Programare.FindAsync(id);
            if (programare != null)
            {
                _context.Programare.Remove(programare);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProgramareExists(int id)
        {
            return _context.Programare.Any(e => e.Id == id);
        }
    }
}
