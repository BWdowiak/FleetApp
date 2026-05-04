using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FleetApp1.Data;
using FleetApp1.Models;
using Microsoft.AspNetCore.Authorization;

namespace FleetApp1.Controllers
{
    public class PojazdyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PojazdyController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string sortOrder)
        {

            ViewBag.RokSort = sortOrder == "rok_asc" ? "rok_desc" : "rok_asc";
            ViewBag.PrzebiegSort = sortOrder == "przebieg_asc" ? "przebieg_desc" : "przebieg_asc";
            ViewBag.CenaSort = sortOrder == "cena_asc" ? "cena_desc" : "cena_asc";
            ViewBag.SpalanieSort = sortOrder == "spalanie_asc" ? "spalanie_desc" : "spalanie_asc";

            var pojazdyList = await _context.Pojazdy
                                            .Include(p => p.Firma)
                                            .ToListAsync();

            switch (sortOrder)
            {
                case "rok_asc":
                    pojazdyList = pojazdyList.OrderBy(p => p.RokProdukcji).ToList();
                    break;
                case "rok_desc":
                    pojazdyList = pojazdyList.OrderByDescending(p => p.RokProdukcji).ToList();
                    break;
                case "przebieg_asc":
                    pojazdyList = pojazdyList.OrderBy(p => p.Przebieg).ToList();
                    break;
                case "przebieg_desc":
                    pojazdyList = pojazdyList.OrderByDescending(p => p.Przebieg).ToList();
                    break;
                case "cena_asc":
                    pojazdyList = pojazdyList.OrderBy(p => p.Cena).ToList();
                    break;
                case "cena_desc":
                    pojazdyList = pojazdyList.OrderByDescending(p => p.Cena).ToList();
                    break;
                case "spalanie_asc":
                    pojazdyList = pojazdyList.OrderBy(p => p.Spalanie).ToList();
                    break;
                case "spalanie_desc":
                    pojazdyList = pojazdyList.OrderByDescending(p => p.Spalanie).ToList();
                    break;
                default:
                    pojazdyList = pojazdyList.OrderBy(p => p.Marka).ToList();
                    break;
            }

            return View(pojazdyList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pojazd = await _context.Pojazdy
                .Include(p => p.Firma)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (pojazd == null) return NotFound();

            return View(pojazd);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["FirmaId"] = new SelectList(_context.Firmy, "Id", "Nazwa");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Marka,Model,RokProdukcji,Przebieg,Cena,Spalanie,Typ,Kolor,WSerwisie,FirmaId")] Pojazd pojazd)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pojazd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FirmaId"] = new SelectList(_context.Firmy, "Id", "Nazwa", pojazd.FirmaId);
            return View(pojazd);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pojazd = await _context.Pojazdy.FindAsync(id);
            if (pojazd == null) return NotFound();
            
            ViewData["FirmaId"] = new SelectList(_context.Firmy, "Id", "Nazwa", pojazd.FirmaId);
            return View(pojazd);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Marka,Model,RokProdukcji,Przebieg,Cena,Spalanie,Typ,Kolor,WSerwisie,FirmaId")] Pojazd pojazd)
        {
            if (id != pojazd.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pojazd);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PojazdExists(pojazd.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FirmaId"] = new SelectList(_context.Firmy, "Id", "Nazwa", pojazd.FirmaId);
            return View(pojazd);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pojazd = await _context.Pojazdy
                .Include(p => p.Firma)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (pojazd == null) return NotFound();

            return View(pojazd);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pojazd = await _context.Pojazdy.FindAsync(id);
            if (pojazd != null)
            {
                _context.Pojazdy.Remove(pojazd);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        [Authorize]
        public async Task<IActionResult> Wynajmij(int? id)
        {
            if (id == null) return NotFound();

            var pojazd = await _context.Pojazdy.FindAsync(id);
            if (pojazd == null) return NotFound();

            if (pojazd.WSerwisie)
            {
                return RedirectToAction("Index");
            }

            return View(pojazd);
        }

        
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PotwierdzWynajem(int id, DateTime dataOd, DateTime dataDo)
        {
            var pojazd = await _context.Pojazdy.FindAsync(id);
            if (pojazd == null) return NotFound();

            var dni = (dataDo - dataOd).Days;
            if (dni < 1) dni = 1;
            var koszt = dni * pojazd.Cena;

            ViewBag.Marka = pojazd.Marka;
            ViewBag.Model = pojazd.Model;
            ViewBag.Typ = pojazd.Typ;
            ViewBag.Kolor = pojazd.Kolor;
            ViewBag.Rok = pojazd.RokProdukcji;
            ViewBag.Przebieg = pojazd.Przebieg;
            ViewBag.Spalanie = pojazd.Spalanie;
            
            ViewBag.DataOd = dataOd.ToShortDateString();
            ViewBag.DataDo = dataDo.ToShortDateString();
            ViewBag.Dni = dni;
            ViewBag.Koszt = koszt;

            return View("WynajemSukces");
        }

        private bool PojazdExists(int id)
        {
            return _context.Pojazdy.Any(e => e.Id == id);
        }
    }
}