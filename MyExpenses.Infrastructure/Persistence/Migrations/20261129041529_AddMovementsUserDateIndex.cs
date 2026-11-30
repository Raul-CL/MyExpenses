using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyExpenses.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMovementsUserDateIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Movements_UserId",
                table: "Movements");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_UserId_Date",
                table: "Movements",
                columns: new[] { "UserId", "Date" })
                .Annotation("SqlServer:Include", new[] { "MovementType", "Amount", "CategoryId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Movements_UserId_Date",
                table: "Movements");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_UserId",
                table: "Movements",
                column: "UserId");
        }
    }
}
