using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecetArreAPI2.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarModeloIngrediente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Unidad",
                table: "Ingredientes");

            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Ingredientes",
                newName: "Notas");

            migrationBuilder.AlterColumn<string>(
                name: "CreadoPorUsuarioId",
                table: "Ingredientes",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Notas",
                table: "Ingredientes",
                newName: "Descripcion");

            migrationBuilder.AlterColumn<string>(
                name: "CreadoPorUsuarioId",
                table: "Ingredientes",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Unidad",
                table: "Ingredientes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
