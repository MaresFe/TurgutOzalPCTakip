using System.Net.NetworkInformation;
using Microsoft.EntityFrameworkCore;
using TurgutOzalPCTakip.Data;
using TurgutOzalPCTakip.Models;

namespace TurgutOzalPCTakip.Services
{
    public class VeriKayitServisi : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<VeriKayitServisi> _logger;

        public VeriKayitServisi(IServiceScopeFactory scopeFactory, ILogger<VeriKayitServisi> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Veri Kayıt Servisi başlatıldı.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        var bilgisayarlar = await context.Bilgisayarlar.ToListAsync();
                        var random = new Random();

                        foreach (var pc in bilgisayarlar)
                        {
                            // GERÇEK HAYAT TESTİ: IP adresi ekleyip ping atabilirsiniz
                            // Örnek: her PC'ye bir IP adresi verin ve gerçekten ping atın

                            // ŞİMDİLİK: Random değerler (test için)
                            pc.InternetVarMi = random.Next(0, 10) > 2;
                            pc.AcikMi = random.Next(0, 10) > 3;

                            /* GERÇEK HAYAT KULLANIMI (IP adresi olduğunda):
                            try
                            {
                                using (var ping = new Ping())
                                {
                                    // PC'nin IP adresine ping at
                                    var reply = ping.Send("192.168.1.10", 1000); // 1 saniye timeout
                                    pc.AcikMi = reply.Status == IPStatus.Success;
                                    pc.InternetVarMi = reply.Status == IPStatus.Success;
                                }
                            }
                            catch
                            {
                                pc.AcikMi = false;
                                pc.InternetVarMi = false;
                            }
                            */

                            pc.SonKontrolZamani = DateTime.Now;

                            // Geçmiş kaydı ekle
                            context.BilgisayarGecmisleri.Add(new BilgisayarGecmis
                            {
                                BilgisayarId = pc.Id,
                                InternetVarMi = pc.InternetVarMi,
                                AcikMi = pc.AcikMi,
                                KayitZamani = DateTime.Now
                            });
                        }

                        await context.SaveChangesAsync();
                        _logger.LogInformation($"{bilgisayarlar.Count} bilgisayar durumu güncellendi.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Veri kayıt sırasında hata oluştu.");
                }

                // Her 5 dakikada bir çalış (demo için 5 dakika, gerçekte daha kısa olabilir)
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}