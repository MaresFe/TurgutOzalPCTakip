using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurgutOzalPCTakip.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bilgisayarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fakulte = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OdaLab = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PcNumarasi = table.Column<int>(type: "int", nullable: false),
                    InternetVarMi = table.Column<bool>(type: "bit", nullable: false),
                    AcikMi = table.Column<bool>(type: "bit", nullable: false),
                    SonKontrolZamani = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bilgisayarlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BilgisayarGecmisleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BilgisayarId = table.Column<int>(type: "int", nullable: false),
                    InternetVarMi = table.Column<bool>(type: "bit", nullable: false),
                    AcikMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitZamani = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BilgisayarGecmisleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BilgisayarGecmisleri_Bilgisayarlar_BilgisayarId",
                        column: x => x.BilgisayarId,
                        principalTable: "Bilgisayarlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "KullaniciAdi", "Sifre" },
                values: new object[] { 1, "Sistem Yöneticisi", "admin", "admin123" });

            migrationBuilder.CreateIndex(
                name: "IX_BilgisayarGecmisleri_BilgisayarId",
                table: "BilgisayarGecmisleri",
                column: "BilgisayarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BilgisayarGecmisleri");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Bilgisayarlar");
        }
    }
}
