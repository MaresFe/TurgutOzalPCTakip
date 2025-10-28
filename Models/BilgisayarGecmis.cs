using System.Text.Json.Serialization;

namespace TurgutOzalPCTakip.Models
{
    public class BilgisayarGecmis
    {
        public int Id { get; set; }
        public int BilgisayarId { get; set; }
        public bool InternetVarMi { get; set; }
        public bool AcikMi { get; set; }
        public DateTime KayitZamani { get; set; }

        // İlişki - JSON'a dahil etme
        [JsonIgnore]
        public Bilgisayar? Bilgisayar { get; set; }
    }
}