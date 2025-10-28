using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurgutOzalPCTakip.Data;
using TurgutOzalPCTakip.Models;

namespace TurgutOzalPCTakip.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kontrol paneli ana sayfa
        public IActionResult Index()
        {
            var bilgisayarlar = _context.Bilgisayarlar
                .OrderBy(b => b.Fakulte)
                .ThenBy(b => b.OdaLab)
                .ThenBy(b => b.PcNumarasi)
                .ToList();

            return View(bilgisayarlar);
        }

        // Yeni PC ekleme sayfası
        public IActionResult Ekle()
        {
            return View();
        }

        // Yeni PC ekleme işlemi
        [HttpPost]
        public IActionResult Ekle(Bilgisayar bilgisayar)
        {
            if (ModelState.IsValid)
            {
                bilgisayar.SonKontrolZamani = DateTime.Now;
                _context.Bilgisayarlar.Add(bilgisayar);
                _context.SaveChanges();

                TempData["Mesaj"] = "Bilgisayar başarıyla eklendi!";
                return RedirectToAction("Index");
            }

            return View(bilgisayar);
        }

        // PC düzenleme sayfası
        public IActionResult Duzenle(int id)
        {
            var bilgisayar = _context.Bilgisayarlar.Find(id);
            if (bilgisayar == null)
            {
                return NotFound();
            }

            return View(bilgisayar);
        }

        // PC düzenleme işlemi
        [HttpPost]
        public IActionResult Duzenle(Bilgisayar bilgisayar)
        {
            if (ModelState.IsValid)
            {
                _context.Bilgisayarlar.Update(bilgisayar);
                _context.SaveChanges();

                TempData["Mesaj"] = "Bilgisayar başarıyla güncellendi!";
                return RedirectToAction("Index");
            }

            return View(bilgisayar);
        }

        // PC silme işlemi
        [HttpPost]
        public IActionResult Sil(int id)
        {
            var bilgisayar = _context.Bilgisayarlar.Find(id);
            if (bilgisayar != null)
            {
                // Önce geçmiş kayıtları sil
                var gecmisler = _context.BilgisayarGecmisleri.Where(g => g.BilgisayarId == id);
                _context.BilgisayarGecmisleri.RemoveRange(gecmisler);

                // Sonra bilgisayarı sil
                _context.Bilgisayarlar.Remove(bilgisayar);
                _context.SaveChanges();

                TempData["Mesaj"] = "Bilgisayar başarıyla silindi!";
            }

            return RedirectToAction("Index");
        }
    }
}