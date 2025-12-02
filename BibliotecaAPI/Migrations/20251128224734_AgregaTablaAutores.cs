using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotecaAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregaTablaAutores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Autor",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "Genero",
                table: "Libros");

            migrationBuilder.AddColumn<int>(
                name: "id_Autor",
                table: "Libros",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "id_Genero",
                table: "Libros",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Autores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Libros_id_Autor",
                table: "Libros",
                column: "id_Autor");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_id_Genero",
                table: "Libros",
                column: "id_Genero");

            migrationBuilder.AddForeignKey(
                name: "FK_Libros_Autores_id_Autor",
                table: "Libros",
                column: "id_Autor",
                principalTable: "Autores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Libros_Generos_id_Genero",
                table: "Libros",
                column: "id_Genero",
                principalTable: "Generos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Autores_id_Autor",
                table: "Libros");

            migrationBuilder.DropForeignKey(
                name: "FK_Libros_Generos_id_Genero",
                table: "Libros");

            migrationBuilder.DropTable(
                name: "Autores");

            migrationBuilder.DropTable(
                name: "Generos");

            migrationBuilder.DropIndex(
                name: "IX_Libros_id_Autor",
                table: "Libros");

            migrationBuilder.DropIndex(
                name: "IX_Libros_id_Genero",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "id_Autor",
                table: "Libros");

            migrationBuilder.DropColumn(
                name: "id_Genero",
                table: "Libros");

            migrationBuilder.AddColumn<string>(
                name: "Autor",
                table: "Libros",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "Libros",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
