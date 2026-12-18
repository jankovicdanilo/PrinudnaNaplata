using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrinudnaNaplata.Migrations
{
    /// <inheritdoc />
    public partial class UniqueDebtorJmbg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Duznici_JMBG",
                table: "Duznici",
                column: "JMBG",
                unique: true,
                filter: "[JMBG] IS NOT NULL AND [JMBG] <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Duznici_JMBG",
                table: "Duznici");
        }
    }
}
