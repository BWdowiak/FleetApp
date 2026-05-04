using FleetApp1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using FleetApp1.Data;
using System.Linq;
using System.Collections.Generic;
using System; 

namespace FleetApp1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // Licznik aut na stronę główną
            int iloscAut = _context.Pojazdy.Count();
            ViewBag.LiczbaAut = iloscAut;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        
        // --- ZAAWANSOWANY GENERATOR DANYCH (FIRM + 100 AUT) ---
        // Uruchom przez: /Home/GenerujPojazdy
        public IActionResult GenerujPojazdy()
        {
            var random = new Random();

            // KROK 1: Inteligentne dodawanie Firm
            // Sprawdzamy każdą firmę z osobna, żeby nie dublować istniejących
            var nazwyFirm = new[] { "Fl33t Global HQ", "EcoMotion Rent", "Prestige Cars Ltd", "Budget Wheels", "City Drive 24/7" };
            var nipyFirm = new[] { "5250000001", "6760000002", "5830000003", "8970000004", "7780000005" };

            for (int j = 0; j < nazwyFirm.Length; j++)
            {
                string nazwa = nazwyFirm[j];
                if (!_context.Firmy.Any(f => f.Nazwa == nazwa))
                {
                    _context.Firmy.Add(new Firma { Nazwa = nazwa, NIP = nipyFirm[j] });
                }
            }
            _context.SaveChanges();

            // Pobieramy ID WSZYSTKICH firm (tych co były i tych nowych)
            var dostepneFirmy = _context.Firmy.ToList();
            var noweAuta = new List<Pojazd>();

            // Słownik Marek i Modeli
            var katalogAut = new Dictionary<string, string[]>
            {
                { "Toyota", new[] { "Corolla", "Yaris", "Camry", "RAV4", "C-HR" } },
                { "BMW", new[] { "Seria 3", "Seria 5", "X3", "X5", "M4" } },
                { "Audi", new[] { "A3", "A4", "A6", "Q5", "Q7" } },
                { "Mercedes", new[] { "Klasa A", "Klasa C", "Klasa E", "GLA", "GLE" } },
                { "Ford", new[] { "Focus", "Fiesta", "Mondeo", "Mustang", "Kuga" } },
                { "Volkswagen", new[] { "Golf", "Passat", "Tiguan", "Arteon", "Polo" } },
                { "Kia", new[] { "Ceed", "Sportage", "Sorento", "Rio", "Stinger" } },
                { "Skoda", new[] { "Octavia", "Fabia", "Superb", "Kodiaq", "Scala" } }
            };

            string[] typy = { "Sedan", "Kombi", "Hatchback", "SUV", "Coupe", "Kabriolet" };
            string[] kolory = { "Czarny", "Biały", "Srebrny", "Szary", "Czerwony", "Niebieski", "Granatowy", "Zielony", "Złoty" };

            // KROK 2: Pętla generująca 100 samochodów
            for (int i = 0; i < 100; i++)
            {
                var wylosowanaMarka = katalogAut.Keys.ElementAt(random.Next(katalogAut.Count));
                var modeleTejMarki = katalogAut[wylosowanaMarka];
                var wylosowanyModel = modeleTejMarki[random.Next(modeleTejMarki.Length)];

                int rok = random.Next(2008, 2025);
                int przebieg;
                decimal cena;
                double spalanie = random.Next(45, 120) / 10.0;

                // Logika realistycznych danych
                if (rok > 2020)
                {
                    przebieg = random.Next(0, 40000);
                    cena = random.Next(200, 600); 
                }
                else if (rok > 2015)
                {
                    przebieg = random.Next(40000, 150000);
                    cena = random.Next(120, 300);
                }
                else
                {
                    przebieg = random.Next(150000, 350000);
                    cena = random.Next(60, 150); 
                }

                bool wSerwisie = random.Next(0, 100) < 10;
                var losowaFirma = dostepneFirmy[random.Next(dostepneFirmy.Count)];

                var auto = new Pojazd
                {
                    Marka = wylosowanaMarka,
                    Model = wylosowanyModel,
                    RokProdukcji = rok,
                    Przebieg = przebieg,
                    Cena = cena,
                    Spalanie = spalanie,
                    Typ = typy[random.Next(typy.Length)],
                    Kolor = kolory[random.Next(kolory.Length)],
                    WSerwisie = wSerwisie,
                    FirmaId = losowaFirma.Id
                };

                noweAuta.Add(auto);
            }

            // KROK 3: Zapis do bazy i przekierowanie
            _context.Pojazdy.AddRange(noweAuta);
            _context.SaveChanges();

            return RedirectToAction("Index", "Pojazdy");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}