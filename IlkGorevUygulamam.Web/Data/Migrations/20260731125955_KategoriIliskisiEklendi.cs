using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IlkGorevUygulamam.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class KategoriIliskisiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KategoriId",
                table: "Gorevler",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_KategoriId",
                table: "Gorevler",
                column: "KategoriId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gorevler_Kategoriler_KategoriId",
                table: "Gorevler",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gorevler_Kategoriler_KategoriId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_Gorevler_KategoriId",
                table: "Gorevler");

            migrationBuilder.DropColumn(
                name: "KategoriId",
                table: "Gorevler");
        }
    }
}
