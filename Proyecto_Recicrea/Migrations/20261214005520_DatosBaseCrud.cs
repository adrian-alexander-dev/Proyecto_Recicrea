using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Proyecto_Recicrea.Migrations
{
    /// <inheritdoc />
    public partial class DatosBaseCrud : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                columns: new[] { "Id", "Activo", "ContaminacionHasta", "Decision", "Grado", "MateriaPrimaId", "PurezaDesde", "RutaProceso" },
                values: new object[,]
                {
                    { 1, true, 5m, "Aceptar", "A", 1, 90m, "Lavado → trituración → extrusión/moldeo" },
                    { 2, true, 10m, "Condicional", "B", 1, 80m, "Limpieza adicional → Lavado → trituración → extrusión/moldeo" },
                    { 3, true, 100m, "Rechazar", "C", 1, 0m, null },
                    { 4, true, 6m, "Aceptar", "A", 2, 88m, "Lavado → trituración → moldeo" },
                    { 5, true, 11m, "Condicional", "B", 2, 78m, "Limpieza adicional → Lavado → trituración → moldeo" },
                    { 6, true, 100m, "Rechazar", "C", 2, 0m, null },
                    { 7, true, 6m, "Aceptar", "A", 3, 88m, "Lavado → trituración → moldeo" },
                    { 8, true, 11m, "Condicional", "B", 3, 78m, "Limpieza adicional → Lavado → trituración → moldeo" },
                    { 9, true, 100m, "Rechazar", "C", 3, 0m, null },
                    { 10, true, 10m, "Aceptar", "A", 4, 70m, "Trituración → separación de acero y fibras → prensado" },
                    { 11, true, 15m, "Condicional", "B", 4, 60m, "Limpieza adicional → Trituración → separación de acero y fibras → prensado" },
                    { 12, true, 100m, "Rechazar", "C", 4, 0m, null },
                    { 13, true, 3m, "Aceptar", "A", 5, 85m, "Mezcla → compostaje → maduración" },
                    { 14, true, 8m, "Condicional", "B", 5, 75m, "Limpieza adicional → Mezcla → compostaje → maduración" },
                    { 15, true, 100m, "Rechazar", "C", 5, 0m, null },
                    { 16, true, 3m, "Aceptar", "A", 6, 85m, "Mezcla → compostaje → maduración" },
                    { 17, true, 8m, "Condicional", "B", 6, 75m, "Limpieza adicional → Mezcla → compostaje → maduración" },
                    { 18, true, 100m, "Rechazar", "C", 6, 0m, null }
                });

            migrationBuilder.InsertData(
                schema: "inventario",
                table: "TiposMovimiento",
                columns: new[] { "Id", "Nombre", "Signo" },
                values: new object[,]
                {
                    { 1, "Entrada", 1 },
                    { 2, "Salida", -1 },
                    { 3, "Pérdida", -1 },
                    { 4, "Ajuste positivo", 1 },
                    { 5, "Ajuste negativo", -1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "clasificacion",
                table: "ReglasClasificacion",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "inventario",
                table: "TiposMovimiento",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "inventario",
                table: "TiposMovimiento",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "inventario",
                table: "TiposMovimiento",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "inventario",
                table: "TiposMovimiento",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "inventario",
                table: "TiposMovimiento",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
