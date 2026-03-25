using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RecetArreAPI2.Migrations
{
    /// <inheritdoc />
    public partial class TRecetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RecetaId",
                table: "Ingredientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecetaId",
                table: "Categorias",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titulo = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Instrucciones = table.Column<string>(type: "text", nullable: false),
                    TiempoCoccionMinutos = table.Column<int>(type: "integer", nullable: false),
                    Porciones = table.Column<int>(type: "integer", nullable: false),
                    EstaPublicado = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AutorId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recetas_AspNetUsers_AutorId",
                        column: x => x.AutorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ingredientes_RecetaId",
                table: "Ingredientes",
                column: "RecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_RecetaId",
                table: "Categorias",
                column: "RecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_AutorId",
                table: "Recetas",
                column: "AutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categorias_Recetas_RecetaId",
                table: "Categorias",
                column: "RecetaId",
                principalTable: "Recetas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredientes_Recetas_RecetaId",
                table: "Ingredientes",
                column: "RecetaId",
                principalTable: "Recetas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categorias_Recetas_RecetaId",
                table: "Categorias");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingredientes_Recetas_RecetaId",
                table: "Ingredientes");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropIndex(
                name: "IX_Ingredientes_RecetaId",
                table: "Ingredientes");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_RecetaId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "RecetaId",
                table: "Ingredientes");

            migrationBuilder.DropColumn(
                name: "RecetaId",
                table: "Categorias");
        }
    }
}
