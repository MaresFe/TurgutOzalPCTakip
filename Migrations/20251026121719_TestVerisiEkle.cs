using Microsoft.EntityFrameworkCore.Migrations;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

#nullable disable

namespace TurgutOzalPCTakip.Migrations
{
    /// <inheritdoc />
    public partial class TestVerisiEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Test için geçmiş veriler ekle
            for (int pcId = 1; pcId <= 10; pcId++)
            {
                for (int i = 0; i < 24; i++)
                {
                    var zaman = DateTime.Now.AddHours(-i);
                    migrationBuilder.InsertData(
                        table: "BilgisayarGecmisleri",
                        columns: new[] { "BilgisayarId", "InternetVarMi", "AcikMi", "KayitZamani" },
                        values: new object[] { pcId, i % 3 != 0, i % 4 != 0, zaman }
                    );
                }
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
