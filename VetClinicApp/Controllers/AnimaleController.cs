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
    public class AnimaleController : Controller
    {
        private readonly VetClinicContext _context;

        public AnimaleController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: Animale
        public async Task<IActionResult> Index(string sortOrder, string searchString, string speciesFilter)
        {

            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            ViewData["AgeSortParm"] = sortOrder == "Age" ? "age_desc" : "Age";

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSpecies"] = speciesFilter;

            var animals = from a in _context.Animal.Include(a => a.Proprietar)
                          select a;

            if (!String.IsNullOrEmpty(searchString))
            {
                animals = animals.Where(s => s.Nume.Contains(searchString));
            }

            IQueryable<string> speciesQuery = _context.Animal.OrderBy(a => a.Specie).Select(a => a.Specie).Distinct();
            ViewBag.SpeciesList = new SelectList(await speciesQuery.ToListAsync());

            if (!String.IsNullOrEmpty(speciesFilter))
            {
                animals = animals.Where(x => x.Specie == speciesFilter);
            }

            switch (sortOrder)
            {
                case "name_desc":
                    animals = animals.OrderByDescending(s => s.Nume);
                    break;
                case "Age":
                    animals = animals.OrderBy(s => s.Varsta);
                    break;
                case "age_desc":
                    animals = animals.OrderByDescending(s => s.Varsta);
                    break;
                default:
                    animals = animals.OrderBy(s => s.Nume);
                    break;
            }

            return View(await animals.AsNoTracking().ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = await _context.Animal
                .Include(a => a.Proprietar)
                .Include(a => a.Programari)
                    .ThenInclude(p => p.Medic)
                .Include(a => a.Programari)
                    .ThenInclude(p => p.Serviciu)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        // GET: Animale/Create
        public IActionResult Create()
        {
            ViewData["ProprietarId"] = new SelectList(_context.Proprietar, "Id", "NumeComplet");
            return View();
        }

        // POST: Animale/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nume,Specie,Varsta,ProprietarId")] Animal animal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProprietarId"] = new SelectList(_context.Proprietar, "Id", "NumeComplet", animal.ProprietarId);
            return View(animal);
        }

        // GET: Animale/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = await _context.Animal.FindAsync(id);
            if (animal == null)
            {
                return NotFound();
            }
            ViewData["ProprietarId"] = new SelectList(_context.Proprietar, "Id", "NumeComplet", animal.ProprietarId);
            return View(animal);
        }

        // POST: Animale/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nume,Specie,Varsta,ProprietarId")] Animal animal)
        {
            if (id != animal.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(animal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalExists(animal.Id))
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
            ViewData["ProprietarId"] = new SelectList(_context.Proprietar, "Id", "NumeComplet", animal.ProprietarId);
            return View(animal);
        }

        // GET: Animale/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = await _context.Animal
                .Include(a => a.Proprietar)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        // POST: Animale/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animal.FindAsync(id);
            if (animal != null)
            {
                _context.Animal.Remove(animal);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AnimalExists(int id)
        {
            return _context.Animal.Any(e => e.Id == id);
        }
    }
}
