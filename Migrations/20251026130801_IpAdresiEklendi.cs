using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurgutOzalPCTakip.Migrations
{
    /// <inheritdoc />
    public partial class IpAdresiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IpAdresi",
                table: "Bilgisayarlar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IpAdresi",
                table: "Bilgisayarlar");
        }
    }
}
