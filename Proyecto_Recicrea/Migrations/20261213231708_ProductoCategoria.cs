using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Recicrea.Migrations
{
    /// <inheritdoc />
    public partial class ProductoCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Orden pensado para no perder datos: categorías base → columna nueva → copiar el texto viejo → borrar la columna vieja.
            migrationBuilder.InsertData(
                schema: "productos",
                table: "CategoriasProducto",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Mobiliario" },
                    { 2, "Jardinería" },
                    { 3, "Pisos y revestimientos" },
                    { 4, "Abono" },
                    { 5, "Construcción" }
                });

            migrationBuilder.AddColumn<int>(
                name: "CategoriaProductoId",
                schema: "productos",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
INSERT INTO productos.CategoriasProducto (Nombre)
SELECT DISTINCT LTRIM(RTRIM(p.Categoria)) FROM productos.Productos p
WHERE LTRIM(RTRIM(p.Categoria)) <> '' AND NOT EXISTS (SELECT 1 FROM productos.CategoriasProducto c WHERE c.Nombre = LTRIM(RTRIM(p.Categoria)));
UPDATE p SET CategoriaProductoId = c.Id FROM productos.Productos p JOIN productos.CategoriasProducto c ON c.Nombre = LTRIM(RTRIM(p.Categoria));
UPDATE productos.Productos SET CategoriaProductoId = 1 WHERE CategoriaProductoId IS NULL;");

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaProductoId",
                schema: "productos",
                table: "Productos",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Categoria",
                schema: "productos",
                table: "Productos");

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaProductoId",
                schema: "productos",
                table: "Productos",
                column: "CategoriaProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasProducto_Nombre",
                schema: "productos",
                table: "CategoriasProducto",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_CategoriasProducto_CategoriaProductoId",
                schema: "productos",
                table: "Productos",
                column: "CategoriaProductoId",
                principalSchema: "productos",
                principalTable: "CategoriasProducto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_CategoriasProducto_CategoriaProductoId",
                schema: "productos",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CategoriaProductoId",
                schema: "productos",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_CategoriasProducto_Nombre",
                schema: "productos",
                table: "CategoriasProducto");

            migrationBuilder.DeleteData(
                schema: "productos",
                table: "CategoriasProducto",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "productos",
                table: "CategoriasProducto",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "productos",
                table: "CategoriasProducto",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "productos",
                table: "CategoriasProducto",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "productos",
                table: "CategoriasProducto",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "CategoriaProductoId",
                schema: "productos",
                table: "Productos");

            migrationBuilder.AddColumn<string>(
                name: "Categoria",
                schema: "productos",
                table: "Productos",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");
        }
    }
}
