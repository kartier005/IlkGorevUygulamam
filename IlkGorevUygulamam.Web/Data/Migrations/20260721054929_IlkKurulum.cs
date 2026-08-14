using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IlkGorevUygulamam.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duyurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Baslik = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duyurular", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Duyurular",
                columns: new[] { "Id", "Aciklama", "Baslik" },
                values: new object[,]
                {
                    { 1, "Bu kayıt Duyurular tablosundan okunur.", "Veritabanı bağlantısı" },
                    { 2, "Views/Home/Index.cshtml dosyasındaki açıklama metnini değiştir.", "Ana sayfa metni" },
                    { 3, "Görev, Stajyer ve Notlar ekranları rehberde sırasıyla hazırlanır.", "Sonraki bölümler" }
                });

            migrationBuilder.Sql(
                "SELECT setval(pg_get_serial_sequence('\"Duyurular\"', 'Id'), 3, true);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Duyurular");
        }
    }
}
