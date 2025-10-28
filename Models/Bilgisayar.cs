namespace TurgutOzalPCTakip.Models
{
    public class Bilgisayar
    {
        public int Id { get; set; }
        public string Fakulte { get; set; } = string.Empty;
        public string OdaLab { get; set; } = string.Empty;
        public int PcNumarasi { get; set; }
        public string? IpAdresi { get; set; }
        public bool InternetVarMi { get; set; }
        public bool AcikMi { get; set; }
        public DateTime SonKontrolZamani { get; set; }

        // Geçmiş kayıtlar için ilişki
        public List<BilgisayarGecmis>? Gecmis { get; set; }
    }
}
