namespace TurgutOzalPCTakip.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string AdSoyad { get; set; } = string.Empty;
        public string Rol { get; set; } = "Goruntuleyici"; // Admin veya Goruntuleyici
        public bool Aktif { get; set; } = true;
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}