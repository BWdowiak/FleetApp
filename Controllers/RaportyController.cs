using Microsoft.AspNetCore.Mvc;
using FleetApp1.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace FleetApp1.Controllers
{
    public class RaportyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RaportyController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pojazdy = await _context.Pojazdy.Include(p => p.Firma).ToListAsync();
            var liczbaFirm = await _context.Firmy.CountAsync();

            ViewBag.LacznaIlosc = pojazdy.Count;
            ViewBag.Dostepne = pojazdy.Count(p => !p.WSerwisie);
            ViewBag.WSerwisie = pojazdy.Count(p => p.WSerwisie);
            ViewBag.LiczbaFirm = liczbaFirm;
            ViewBag.SredniPrzebieg = pojazdy.Any() ? (int)pojazdy.Average(p => p.Przebieg) : 0;

            var najdrozsze = pojazdy.OrderByDescending(p => p.Cena).FirstOrDefault();
            ViewBag.NajdrozszeAuto = najdrozsze != null ? $"{najdrozsze.Marka} {najdrozsze.Model}" : "Brak danych";
            ViewBag.NajdrozszeCena = najdrozsze?.Cena ?? 0;

            var najtansze = pojazdy.OrderBy(p => p.Cena).FirstOrDefault();
            ViewBag.NajtanszeAuto = najtansze != null ? $"{najtansze.Marka} {najtansze.Model}" : "Brak danych";
            ViewBag.NajtanszeCena = najtansze?.Cena ?? 0;

            var najnowsze = pojazdy.OrderByDescending(p => p.RokProdukcji).FirstOrDefault();
            ViewBag.NajnowszeAuto = najnowsze != null ? $"{najnowsze.Marka} {najnowsze.Model}" : "Brak danych";
            ViewBag.NajnowszeRok = najnowsze?.RokProdukcji.ToString() ?? "-";

            var eko = pojazdy.OrderBy(p => p.Spalanie).FirstOrDefault();
            ViewBag.EkoAuto = eko != null ? $"{eko.Marka} {eko.Model}" : "Brak danych";
            ViewBag.EkoSpalanie = eko?.Spalanie ?? 0;

            var markiRanking = pojazdy
                .GroupBy(p => p.Marka)
                .Select(g => new { Nazwa = g.Key, Ilosc = g.Count() })
                .OrderByDescending(x => x.Ilosc)
                .ToList();

            ViewBag.MarkiRanking = markiRanking;

            return View();
        }
    }
}