using Balena.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Balena.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        //In futuro, nella seconda versione fare anche il giornalino, con le notizie del quartiere
        //Database SQL Server
        //Categorie da mettere Circoli + Ristoranti e pizzerie + Bar + Pasticcerie + Elettronica + Mercerie + Pescherie + Gelaterie + Estetica + Barbieri + Parrucchieri
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
