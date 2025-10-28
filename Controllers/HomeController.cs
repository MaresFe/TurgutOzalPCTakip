using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurgutOzalPCTakip.Data;
using TurgutOzalPCTakip.Models;
using OfficeOpenXml;

namespace TurgutOzalPCTakip.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ana sayfa - Bilgisayar listesi
        public IActionResult Index()
        {
            var bilgisayarlar = _context.Bilgisayarlar
                .OrderBy(b => b.Fakulte)
                .ThenBy(b => b.OdaLab)
                .ThenBy(b => b.PcNumarasi)
                .ToList();

            return View(bilgisayarlar);
        }

        // Bilgisayar detay sayfasý
        public IActionResult Detay(int id)
        {
            var bilgisayar = _context.Bilgisayarlar
                .FirstOrDefault(b => b.Id == id);

            if (bilgisayar == null)
            {
                return NotFound();
            }

            // Geçmiþ kayýtlarý ayrý al (circular reference önlemek için)
            bilgisayar.Gecmis = _context.BilgisayarGecmisleri
                .Where(g => g.BilgisayarId == id)
                .OrderByDescending(g => g.KayitZamani)
                .Take(100)
                .ToList();

            return View(bilgisayar);
        }
        // Excel'e aktar
        public IActionResult ExcelIndir()
        {
            var bilgisayarlar = _context.Bilgisayarlar
                .OrderBy(b => b.Fakulte)
                .ThenBy(b => b.OdaLab)
                .ThenBy(b => b.PcNumarasi)
                .ToList();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Bilgisayarlar");

                // Baþlýklar
                worksheet.Cells[1, 1].Value = "Fakülte";
                worksheet.Cells[1, 2].Value = "Oda/Lab";
                worksheet.Cells[1, 3].Value = "PC No";
                worksheet.Cells[1, 4].Value = "Ýnternet Durumu";
                worksheet.Cells[1, 5].Value = "Açýk/Kapalý";
                worksheet.Cells[1, 6].Value = "Son Kontrol";

                // Baþlýk stili
                using (var range = worksheet.Cells[1, 1, 1, 6])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 32, 96));
                    range.Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                // Veriler
                int row = 2;
                foreach (var pc in bilgisayarlar)
                {
                    worksheet.Cells[row, 1].Value = pc.Fakulte;
                    worksheet.Cells[row, 2].Value = pc.OdaLab;
                    worksheet.Cells[row, 3].Value = pc.PcNumarasi;
                    worksheet.Cells[row, 4].Value = pc.InternetVarMi ? "Var" : "Yok";
                    worksheet.Cells[row, 5].Value = pc.AcikMi ? "Açýk" : "Kapalý";
                    worksheet.Cells[row, 6].Value = pc.SonKontrolZamani.ToString("dd.MM.yyyy HH:mm");
                    row++;
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"BilgisayarListesi_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        // Ýnternet durumunu güncelle (Ajax için)
        // Tüm bilgisayarlarý yenile
        [HttpPost]
        public async Task<IActionResult> TumunuYenile()
        {
            try
            {
                var bilgisayarlar = _context.Bilgisayarlar.ToList();
                var random = new Random();

                foreach (var pc in bilgisayarlar)
                {
                    // Random deðerler (gerçek uygulamada ping atýlacak)
                    pc.InternetVarMi = random.Next(0, 10) > 2; // %80 ihtimalle internet var
                    pc.AcikMi = random.Next(0, 10) > 3; // %70 ihtimalle açýk
                    pc.SonKontrolZamani = DateTime.Now;

                    // Geçmiþ kaydý ekle
                    _context.BilgisayarGecmisleri.Add(new BilgisayarGecmis
                    {
                        BilgisayarId = pc.Id,
                        InternetVarMi = pc.InternetVarMi,
                        AcikMi = pc.AcikMi,
                        KayitZamani = DateTime.Now
                    });
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true, adet = bilgisayarlar.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, hata = ex.Message });
            }
        }
    }
}
