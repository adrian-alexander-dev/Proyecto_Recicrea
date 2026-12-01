using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Recicrea.Migrations
{
    /// <inheritdoc />
    public partial class EsquemasPorModulo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "simulacion");

            migrationBuilder.EnsureSchema(
                name: "inventario");

            migrationBuilder.EnsureSchema(
                name: "clasificacion");

            migrationBuilder.EnsureSchema(
                name: "productos");

            migrationBuilder.EnsureSchema(
                name: "seguridad");

            migrationBuilder.EnsureSchema(
                name: "optimizacion");

            migrationBuilder.EnsureSchema(
                name: "proveedores");

            migrationBuilder.EnsureSchema(
                name: "costos");

            migrationBuilder.EnsureSchema(
                name: "calidad");

            migrationBuilder.EnsureSchema(
                name: "produccion");

            migrationBuilder.EnsureSchema(
                name: "trazabilidad");

            migrationBuilder.EnsureSchema(
                name: "reportes");

            migrationBuilder.EnsureSchema(
                name: "admin");

            migrationBuilder.RenameTable(
                name: "VersionesReceta",
                newName: "VersionesReceta",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "VariablesProceso",
                newName: "VariablesProceso",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "ValoresIndicador",
                newName: "ValoresIndicador",
                newSchema: "reportes");

            migrationBuilder.RenameTable(
                name: "Usuarios",
                newName: "Usuarios",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "UnidadesMedida",
                newName: "UnidadesMedida",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "TrazasLote",
                newName: "TrazasLote",
                newSchema: "trazabilidad");

            migrationBuilder.RenameTable(
                name: "TiposRecurso",
                newName: "TiposRecurso",
                newSchema: "costos");

            migrationBuilder.RenameTable(
                name: "TiposMovimiento",
                newName: "TiposMovimiento",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "TiposDefecto",
                newName: "TiposDefecto",
                newSchema: "calidad");

            migrationBuilder.RenameTable(
                name: "TiposContaminante",
                newName: "TiposContaminante",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "TarifasRecurso",
                newName: "TarifasRecurso",
                newSchema: "costos");

            migrationBuilder.RenameTable(
                name: "Subproductos",
                newName: "Subproductos",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "Simulaciones",
                newName: "Simulaciones",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "RutasProceso",
                newName: "RutasProceso",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "RolesPermisos",
                newName: "RolesPermisos",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "Roles",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "ResultadosIndicador",
                newName: "ResultadosIndicador",
                newSchema: "calidad");

            migrationBuilder.RenameTable(
                name: "ResultadosImpacto",
                newName: "ResultadosImpacto",
                newSchema: "trazabilidad");

            migrationBuilder.RenameTable(
                name: "ResultadosEtapa",
                newName: "ResultadosEtapa",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "RestriccionesOptimizacion",
                newName: "RestriccionesOptimizacion",
                newSchema: "optimizacion");

            migrationBuilder.RenameTable(
                name: "ReservasMaterial",
                newName: "ReservasMaterial",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "RequisitosFabricacion",
                newName: "RequisitosFabricacion",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Reportes",
                newName: "Reportes",
                newSchema: "reportes");

            migrationBuilder.RenameTable(
                name: "ReglasClasificacion",
                newName: "ReglasClasificacion",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "RegistrosCosto",
                newName: "RegistrosCosto",
                newSchema: "costos");

            migrationBuilder.RenameTable(
                name: "RegistrosAcceso",
                newName: "RegistrosAcceso",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "Recetas",
                newName: "Recetas",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Recepciones",
                newName: "Recepciones",
                newSchema: "proveedores");

            migrationBuilder.RenameTable(
                name: "Proveedores",
                newName: "Proveedores",
                newSchema: "proveedores");

            migrationBuilder.RenameTable(
                name: "Productos",
                newName: "Productos",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Permisos",
                newName: "Permisos",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "PerdidasMaterial",
                newName: "PerdidasMaterial",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "ParametrosSistema",
                newName: "ParametrosSistema",
                newSchema: "admin");

            migrationBuilder.RenameTable(
                name: "ParametrosEtapa",
                newName: "ParametrosEtapa",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "ParametrosEscenario",
                newName: "ParametrosEscenario",
                newSchema: "optimizacion");

            migrationBuilder.RenameTable(
                name: "Organizaciones",
                newName: "Organizaciones",
                newSchema: "admin");

            migrationBuilder.RenameTable(
                name: "OrdenesProduccion",
                newName: "OrdenesProduccion",
                newSchema: "produccion");

            migrationBuilder.RenameTable(
                name: "Optimizaciones",
                newName: "Optimizaciones",
                newSchema: "optimizacion");

            migrationBuilder.RenameTable(
                name: "MovimientosInventario",
                newName: "MovimientosInventario",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "MedicionesProceso",
                newName: "MedicionesProceso",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "MateriasPrimas",
                newName: "MateriasPrimas",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "LotesSimulacion",
                newName: "LotesSimulacion",
                newSchema: "simulacion");

            migrationBuilder.RenameTable(
                name: "Lotes",
                newName: "Lotes",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "InsumosReceta",
                newName: "InsumosReceta",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Insumos",
                newName: "Insumos",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "IndicadoresAnaliticos",
                newName: "IndicadoresAnaliticos",
                newSchema: "reportes");

            migrationBuilder.RenameTable(
                name: "IndicadoresAmbientales",
                newName: "IndicadoresAmbientales",
                newSchema: "trazabilidad");

            migrationBuilder.RenameTable(
                name: "HistorialEstadosOrden",
                newName: "HistorialEstadosOrden",
                newSchema: "produccion");

            migrationBuilder.RenameTable(
                name: "EvidenciasLote",
                newName: "EvidenciasLote",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "EtapasReceta",
                newName: "EtapasReceta",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Escenarios",
                newName: "Escenarios",
                newSchema: "optimizacion");

            migrationBuilder.RenameTable(
                name: "Equipos",
                newName: "Equipos",
                newSchema: "produccion");

            migrationBuilder.RenameTable(
                name: "DetallesRecepcion",
                newName: "DetallesRecepcion",
                newSchema: "proveedores");

            migrationBuilder.RenameTable(
                name: "DetallesCaracterizacion",
                newName: "DetallesCaracterizacion",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "DefectosEstimados",
                newName: "DefectosEstimados",
                newSchema: "calidad");

            migrationBuilder.RenameTable(
                name: "CriteriosCalidad",
                newName: "CriteriosCalidad",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "ControlesCalidad",
                newName: "ControlesCalidad",
                newSchema: "calidad");

            migrationBuilder.RenameTable(
                name: "ContactosProveedor",
                newName: "ContactosProveedor",
                newSchema: "proveedores");

            migrationBuilder.RenameTable(
                name: "ConsumosRecurso",
                newName: "ConsumosRecurso",
                newSchema: "costos");

            migrationBuilder.RenameTable(
                name: "ComprobantesEntrega",
                newName: "ComprobantesEntrega",
                newSchema: "proveedores");

            migrationBuilder.RenameTable(
                name: "ComparacionesEscenario",
                newName: "ComparacionesEscenario",
                newSchema: "optimizacion");

            migrationBuilder.RenameTable(
                name: "CodigosRecuperacion",
                newName: "CodigosRecuperacion",
                newSchema: "seguridad");

            migrationBuilder.RenameTable(
                name: "ClasificacionesLote",
                newName: "ClasificacionesLote",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "CategoriasProducto",
                newName: "CategoriasProducto",
                newSchema: "productos");

            migrationBuilder.RenameTable(
                name: "Caracterizaciones",
                newName: "Caracterizaciones",
                newSchema: "clasificacion");

            migrationBuilder.RenameTable(
                name: "Almacenes",
                newName: "Almacenes",
                newSchema: "inventario");

            migrationBuilder.RenameTable(
                name: "AdvertenciasSimulacion",
                newName: "AdvertenciasSimulacion",
                newSchema: "simulacion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "VersionesReceta",
                schema: "productos",
                newName: "VersionesReceta");

            migrationBuilder.RenameTable(
                name: "VariablesProceso",
                schema: "simulacion",
                newName: "VariablesProceso");

            migrationBuilder.RenameTable(
                name: "ValoresIndicador",
                schema: "reportes",
                newName: "ValoresIndicador");

            migrationBuilder.RenameTable(
                name: "Usuarios",
                schema: "seguridad",
                newName: "Usuarios");

            migrationBuilder.RenameTable(
                name: "UnidadesMedida",
                schema: "productos",
                newName: "UnidadesMedida");

            migrationBuilder.RenameTable(
                name: "TrazasLote",
                schema: "trazabilidad",
                newName: "TrazasLote");

            migrationBuilder.RenameTable(
                name: "TiposRecurso",
                schema: "costos",
                newName: "TiposRecurso");

            migrationBuilder.RenameTable(
                name: "TiposMovimiento",
                schema: "inventario",
                newName: "TiposMovimiento");

            migrationBuilder.RenameTable(
                name: "TiposDefecto",
                schema: "calidad",
                newName: "TiposDefecto");

            migrationBuilder.RenameTable(
                name: "TiposContaminante",
                schema: "clasificacion",
                newName: "TiposContaminante");

            migrationBuilder.RenameTable(
                name: "TarifasRecurso",
                schema: "costos",
                newName: "TarifasRecurso");

            migrationBuilder.RenameTable(
                name: "Subproductos",
                schema: "simulacion",
                newName: "Subproductos");

            migrationBuilder.RenameTable(
                name: "Simulaciones",
                schema: "simulacion",
                newName: "Simulaciones");

            migrationBuilder.RenameTable(
                name: "RutasProceso",
                schema: "clasificacion",
                newName: "RutasProceso");

            migrationBuilder.RenameTable(
                name: "RolesPermisos",
                schema: "seguridad",
                newName: "RolesPermisos");

            migrationBuilder.RenameTable(
                name: "Roles",
                schema: "seguridad",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "ResultadosIndicador",
                schema: "calidad",
                newName: "ResultadosIndicador");

            migrationBuilder.RenameTable(
                name: "ResultadosImpacto",
                schema: "trazabilidad",
                newName: "ResultadosImpacto");

            migrationBuilder.RenameTable(
                name: "ResultadosEtapa",
                schema: "simulacion",
                newName: "ResultadosEtapa");

            migrationBuilder.RenameTable(
                name: "RestriccionesOptimizacion",
                schema: "optimizacion",
                newName: "RestriccionesOptimizacion");

            migrationBuilder.RenameTable(
                name: "ReservasMaterial",
                schema: "inventario",
                newName: "ReservasMaterial");

            migrationBuilder.RenameTable(
                name: "RequisitosFabricacion",
                schema: "productos",
                newName: "RequisitosFabricacion");

            migrationBuilder.RenameTable(
                name: "Reportes",
                schema: "reportes",
                newName: "Reportes");

            migrationBuilder.RenameTable(
                name: "ReglasClasificacion",
                schema: "clasificacion",
                newName: "ReglasClasificacion");

            migrationBuilder.RenameTable(
                name: "RegistrosCosto",
                schema: "costos",
                newName: "RegistrosCosto");

            migrationBuilder.RenameTable(
                name: "RegistrosAcceso",
                schema: "seguridad",
                newName: "RegistrosAcceso");

            migrationBuilder.RenameTable(
                name: "Recetas",
                schema: "productos",
                newName: "Recetas");

            migrationBuilder.RenameTable(
                name: "Recepciones",
                schema: "proveedores",
                newName: "Recepciones");

            migrationBuilder.RenameTable(
                name: "Proveedores",
                schema: "proveedores",
                newName: "Proveedores");

            migrationBuilder.RenameTable(
                name: "Productos",
                schema: "productos",
                newName: "Productos");

            migrationBuilder.RenameTable(
                name: "Permisos",
                schema: "seguridad",
                newName: "Permisos");

            migrationBuilder.RenameTable(
                name: "PerdidasMaterial",
                schema: "inventario",
                newName: "PerdidasMaterial");

            migrationBuilder.RenameTable(
                name: "ParametrosSistema",
                schema: "admin",
                newName: "ParametrosSistema");

            migrationBuilder.RenameTable(
                name: "ParametrosEtapa",
                schema: "productos",
                newName: "ParametrosEtapa");

            migrationBuilder.RenameTable(
                name: "ParametrosEscenario",
                schema: "optimizacion",
                newName: "ParametrosEscenario");

            migrationBuilder.RenameTable(
                name: "Organizaciones",
                schema: "admin",
                newName: "Organizaciones");

            migrationBuilder.RenameTable(
                name: "OrdenesProduccion",
                schema: "produccion",
                newName: "OrdenesProduccion");

            migrationBuilder.RenameTable(
                name: "Optimizaciones",
                schema: "optimizacion",
                newName: "Optimizaciones");

            migrationBuilder.RenameTable(
                name: "MovimientosInventario",
                schema: "inventario",
                newName: "MovimientosInventario");

            migrationBuilder.RenameTable(
                name: "MedicionesProceso",
                schema: "simulacion",
                newName: "MedicionesProceso");

            migrationBuilder.RenameTable(
                name: "MateriasPrimas",
                schema: "clasificacion",
                newName: "MateriasPrimas");

            migrationBuilder.RenameTable(
                name: "LotesSimulacion",
                schema: "simulacion",
                newName: "LotesSimulacion");

            migrationBuilder.RenameTable(
                name: "Lotes",
                schema: "inventario",
                newName: "Lotes");

            migrationBuilder.RenameTable(
                name: "InsumosReceta",
                schema: "productos",
                newName: "InsumosReceta");

            migrationBuilder.RenameTable(
                name: "Insumos",
                schema: "productos",
                newName: "Insumos");

            migrationBuilder.RenameTable(
                name: "IndicadoresAnaliticos",
                schema: "reportes",
                newName: "IndicadoresAnaliticos");

            migrationBuilder.RenameTable(
                name: "IndicadoresAmbientales",
                schema: "trazabilidad",
                newName: "IndicadoresAmbientales");

            migrationBuilder.RenameTable(
                name: "HistorialEstadosOrden",
                schema: "produccion",
                newName: "HistorialEstadosOrden");

            migrationBuilder.RenameTable(
                name: "EvidenciasLote",
                schema: "inventario",
                newName: "EvidenciasLote");

            migrationBuilder.RenameTable(
                name: "EtapasReceta",
                schema: "productos",
                newName: "EtapasReceta");

            migrationBuilder.RenameTable(
                name: "Escenarios",
                schema: "optimizacion",
                newName: "Escenarios");

            migrationBuilder.RenameTable(
                name: "Equipos",
                schema: "produccion",
                newName: "Equipos");

            migrationBuilder.RenameTable(
                name: "DetallesRecepcion",
                schema: "proveedores",
                newName: "DetallesRecepcion");

            migrationBuilder.RenameTable(
                name: "DetallesCaracterizacion",
                schema: "clasificacion",
                newName: "DetallesCaracterizacion");

            migrationBuilder.RenameTable(
                name: "DefectosEstimados",
                schema: "calidad",
                newName: "DefectosEstimados");

            migrationBuilder.RenameTable(
                name: "CriteriosCalidad",
                schema: "productos",
                newName: "CriteriosCalidad");

            migrationBuilder.RenameTable(
                name: "ControlesCalidad",
                schema: "calidad",
                newName: "ControlesCalidad");

            migrationBuilder.RenameTable(
                name: "ContactosProveedor",
                schema: "proveedores",
                newName: "ContactosProveedor");

            migrationBuilder.RenameTable(
                name: "ConsumosRecurso",
                schema: "costos",
                newName: "ConsumosRecurso");

            migrationBuilder.RenameTable(
                name: "ComprobantesEntrega",
                schema: "proveedores",
                newName: "ComprobantesEntrega");

            migrationBuilder.RenameTable(
                name: "ComparacionesEscenario",
                schema: "optimizacion",
                newName: "ComparacionesEscenario");

            migrationBuilder.RenameTable(
                name: "CodigosRecuperacion",
                schema: "seguridad",
                newName: "CodigosRecuperacion");

            migrationBuilder.RenameTable(
                name: "ClasificacionesLote",
                schema: "clasificacion",
                newName: "ClasificacionesLote");

            migrationBuilder.RenameTable(
                name: "CategoriasProducto",
                schema: "productos",
                newName: "CategoriasProducto");

            migrationBuilder.RenameTable(
                name: "Caracterizaciones",
                schema: "clasificacion",
                newName: "Caracterizaciones");

            migrationBuilder.RenameTable(
                name: "Almacenes",
                schema: "inventario",
                newName: "Almacenes");

            migrationBuilder.RenameTable(
                name: "AdvertenciasSimulacion",
                schema: "simulacion",
                newName: "AdvertenciasSimulacion");
        }
    }
}
