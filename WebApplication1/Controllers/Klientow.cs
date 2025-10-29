using Microsoft.AspNetCore.Mvc;
using KlienciAppWeb.Models;
using KlienciAppWeb.Data;
using System.Linq;

namespace KlienciAppWeb.Controllers
{
    public class KlienciController : Controller
    {
        private readonly AppDbContext _context;

        public KlienciController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var klienci = _context.Klienci.ToList();
            return View(klienci);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Klient k)
        {
            _context.Klienci.Add(k);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient == null) return NotFound();
            return View(klient);
        }

        [HttpPost]
        public IActionResult Edit(Klient k)
        {
            _context.Klienci.Update(k);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient == null) return NotFound();
            return View(klient);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient != null)
            {
                _context.Klienci.Remove(klient);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
