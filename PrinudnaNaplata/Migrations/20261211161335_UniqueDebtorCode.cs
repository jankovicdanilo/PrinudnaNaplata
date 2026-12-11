using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrinudnaNaplata.Migrations
{
    /// <inheritdoc />
    public partial class UniqueDebtorCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ZavedenKodPov",
                table: "Duznici",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Duznici_ZavedenKodPov",
                table: "Duznici",
                column: "ZavedenKodPov",
                unique: true,
                filter: "[ZavedenKodPov] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Duznici_ZavedenKodPov",
                table: "Duznici");

            migrationBuilder.AlterColumn<string>(
                name: "ZavedenKodPov",
                table: "Duznici",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
