using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IlkGorevUygulamam.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class GoreveStajyerEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StajyerId",
                table: "Gorevler",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_StajyerId",
                table: "Gorevler",
                column: "StajyerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gorevler_Stajyerler_StajyerId",
                table: "Gorevler",
                column: "StajyerId",
                principalTable: "Stajyerler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gorevler_Stajyerler_StajyerId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_Gorevler_StajyerId",
                table: "Gorevler");

            migrationBuilder.DropColumn(
                name: "StajyerId",
                table: "Gorevler");
        }
    }
}
