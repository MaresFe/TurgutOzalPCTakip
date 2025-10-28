using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurgutOzalPCTakip.Migrations
{
    /// <inheritdoc />
    public partial class OrnekVeriEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Bilgisayarlar",
                columns: new[] { "Fakulte", "OdaLab", "PcNumarasi", "InternetVarMi", "AcikMi", "SonKontrolZamani" },
                values: new object[,]
                {
        { "Mühendislik Fakültesi", "Bilgisayar Lab-1", 1, true, true, DateTime.Now },
        { "Mühendislik Fakültesi", "Bilgisayar Lab-1", 2, true, true, DateTime.Now },
        { "Mühendislik Fakültesi", "Bilgisayar Lab-1", 3, false, true, DateTime.Now },
        { "Mühendislik Fakültesi", "Bilgisayar Lab-2", 1, true, false, DateTime.Now },
        { "Mühendislik Fakültesi", "Bilgisayar Lab-2", 2, true, true, DateTime.Now },
        { "İktisadi ve İdari Bilimler", "Oda-101", 1, true, true, DateTime.Now },
        { "İktisadi ve İdari Bilimler", "Oda-101", 2, false, false, DateTime.Now },
        { "İktisadi ve İdari Bilimler", "Oda-102", 1, true, true, DateTime.Now },
        { "Tıp Fakültesi", "Bilgisayar Lab", 1, true, true, DateTime.Now },
        { "Tıp Fakültesi", "Bilgisayar Lab", 2, true, false, DateTime.Now }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
