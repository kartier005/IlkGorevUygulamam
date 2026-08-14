using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IlkGorevUygulamam.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class TurkceDilDestegi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:CollationDefinition:tr_TR", "tr-TR-x-icu,tr-TR-x-icu,,");

            migrationBuilder.AlterColumn<string>(
                name: "Bolum",
                table: "Stajyerler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                collation: "tr_TR",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AdSoyad",
                table: "Stajyerler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                collation: "tr_TR",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Baslik",
                table: "Gorevler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                collation: "tr_TR",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:CollationDefinition:tr_TR", "tr-TR-x-icu,tr-TR-x-icu,,");

            migrationBuilder.AlterColumn<string>(
                name: "Bolum",
                table: "Stajyerler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldCollation: "tr_TR");

            migrationBuilder.AlterColumn<string>(
                name: "AdSoyad",
                table: "Stajyerler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldCollation: "tr_TR");

            migrationBuilder.AlterColumn<string>(
                name: "Baslik",
                table: "Gorevler",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldCollation: "tr_TR");
        }
    }
}
