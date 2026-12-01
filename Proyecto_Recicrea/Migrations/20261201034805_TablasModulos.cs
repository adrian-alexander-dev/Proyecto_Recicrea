using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Recicrea.Migrations
{
    /// <inheritdoc />
    public partial class TablasModulos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CodigosRecuperacion_Usuarios_UsuarioId",
                table: "CodigosRecuperacion");

            migrationBuilder.CreateTable(
                name: "Almacenes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CapacidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Almacenes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoriasProducto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasProducto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactosProveedor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Cargo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactosProveedor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactosProveedor_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CriteriosCalidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Indicador = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Unidad = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    RangoMin = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    RangoMax = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Fuente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CriteriosCalidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CriteriosCalidad_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Linea = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CapacidadKgHora = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IndicadoresAmbientales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Unidad = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Supuesto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicadoresAmbientales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IndicadoresAnaliticos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Formula = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicadoresAnaliticos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ParametrosSistema",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Clave = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametrosSistema", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permisos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Modulo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permisos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recepciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProveedorId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PesoTotalKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recepciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recepciones_Proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "Proveedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recepciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recetas_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reportes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PeriodoDesde = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PeriodoHasta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ArchivoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reportes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reportes_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RequisitosFabricacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequisitosFabricacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequisitosFabricacion_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RutasProceso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Linea = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RutasProceso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposContaminante",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Linea = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposContaminante", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDefecto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CausaProbable = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDefecto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposMovimiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Signo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposMovimiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposRecurso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Unidad = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposRecurso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnidadesMedida",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Simbolo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnidadesMedida", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VariablesProceso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Unidad = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Linea = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariablesProceso", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ValoresIndicador",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IndicadorAnaliticoId = table.Column<int>(type: "int", nullable: false),
                    Periodo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValoresIndicador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ValoresIndicador_IndicadoresAnaliticos_IndicadorAnaliticoId",
                        column: x => x.IndicadorAnaliticoId,
                        principalTable: "IndicadoresAnaliticos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolesPermisos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    PermisoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesPermisos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolesPermisos_Permisos_PermisoId",
                        column: x => x.PermisoId,
                        principalTable: "Permisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolesPermisos_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComprobantesEntrega",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecepcionId = table.Column<int>(type: "int", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ArchivoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprobantesEntrega", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComprobantesEntrega_Recepciones_RecepcionId",
                        column: x => x.RecepcionId,
                        principalTable: "Recepciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesRecepcion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecepcionId = table.Column<int>(type: "int", nullable: false),
                    MateriaPrimaId = table.Column<int>(type: "int", nullable: false),
                    PesoKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesRecepcion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesRecepcion_MateriasPrimas_MateriaPrimaId",
                        column: x => x.MateriaPrimaId,
                        principalTable: "MateriasPrimas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesRecepcion_Recepciones_RecepcionId",
                        column: x => x.RecepcionId,
                        principalTable: "Recepciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VersionesReceta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecetaId = table.Column<int>(type: "int", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CambiosRealizados = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Vigente = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionesReceta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VersionesReceta_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VersionesReceta_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TarifasRecurso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoRecursoId = table.Column<int>(type: "int", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    VigenteDesde = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TarifasRecurso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TarifasRecurso_TiposRecurso_TipoRecursoId",
                        column: x => x.TipoRecursoId,
                        principalTable: "TiposRecurso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Insumos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UnidadMedidaId = table.Column<int>(type: "int", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insumos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Insumos_UnidadesMedida_UnidadMedidaId",
                        column: x => x.UnidadMedidaId,
                        principalTable: "UnidadesMedida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DetalleRecepcionId = table.Column<int>(type: "int", nullable: false),
                    MateriaPrimaId = table.Column<int>(type: "int", nullable: false),
                    AlmacenId = table.Column<int>(type: "int", nullable: true),
                    Origen = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    PesoInicialKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    PesoDisponibleKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lotes_Almacenes_AlmacenId",
                        column: x => x.AlmacenId,
                        principalTable: "Almacenes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lotes_DetallesRecepcion_DetalleRecepcionId",
                        column: x => x.DetalleRecepcionId,
                        principalTable: "DetallesRecepcion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lotes_MateriasPrimas_MateriaPrimaId",
                        column: x => x.MateriaPrimaId,
                        principalTable: "MateriasPrimas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EtapasReceta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersionRecetaId = table.Column<int>(type: "int", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    MermaEsperadaPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    DuracionHoras = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtapasReceta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EtapasReceta_VersionesReceta_VersionRecetaId",
                        column: x => x.VersionRecetaId,
                        principalTable: "VersionesReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesProduccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VersionRecetaId = table.Column<int>(type: "int", nullable: false),
                    EquipoId = table.Column<int>(type: "int", nullable: true),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    UnidadesObjetivo = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccion_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccion_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccion_VersionesReceta_VersionRecetaId",
                        column: x => x.VersionRecetaId,
                        principalTable: "VersionesReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InsumosReceta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersionRecetaId = table.Column<int>(type: "int", nullable: false),
                    MateriaPrimaId = table.Column<int>(type: "int", nullable: true),
                    InsumoId = table.Column<int>(type: "int", nullable: true),
                    Proporcion = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InsumosReceta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InsumosReceta_Insumos_InsumoId",
                        column: x => x.InsumoId,
                        principalTable: "Insumos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InsumosReceta_MateriasPrimas_MateriaPrimaId",
                        column: x => x.MateriaPrimaId,
                        principalTable: "MateriasPrimas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InsumosReceta_VersionesReceta_VersionRecetaId",
                        column: x => x.VersionRecetaId,
                        principalTable: "VersionesReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Caracterizaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    PurezaPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    HumedadPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    ContaminacionPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caracterizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Caracterizaciones_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClasificacionesLote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    ReglaClasificacionId = table.Column<int>(type: "int", nullable: false),
                    RutaProcesoId = table.Column<int>(type: "int", nullable: true),
                    Decision = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClasificacionesLote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClasificacionesLote_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClasificacionesLote_ReglasClasificacion_ReglaClasificacionId",
                        column: x => x.ReglaClasificacionId,
                        principalTable: "ReglasClasificacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClasificacionesLote_RutasProceso_RutaProcesoId",
                        column: x => x.RutaProcesoId,
                        principalTable: "RutasProceso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EvidenciasLote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    ArchivoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvidenciasLote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvidenciasLote_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosInventario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    TipoMovimientoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosInventario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_TiposMovimiento_TipoMovimientoId",
                        column: x => x.TipoMovimientoId,
                        principalTable: "TiposMovimiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosInventario_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PerdidasMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Causa = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerdidasMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerdidasMaterial_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParametrosEtapa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtapaRecetaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Unidad = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ValorMin = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    ValorMax = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    ValorDefecto = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Fuente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametrosEtapa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParametrosEtapa_EtapasReceta_EtapaRecetaId",
                        column: x => x.EtapaRecetaId,
                        principalTable: "EtapasReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstadosOrden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenProduccionId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstadosOrden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialEstadosOrden_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstadosOrden_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReservasMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    OrdenProduccionId = table.Column<int>(type: "int", nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Liberada = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservasMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservasMaterial_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservasMaterial_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Simulaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VersionRecetaId = table.Column<int>(type: "int", nullable: false),
                    OrdenProduccionId = table.Column<int>(type: "int", nullable: true),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MasaEntradaKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    MasaUtilKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    UnidadesEstimadas = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Simulaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Simulaciones_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Simulaciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Simulaciones_VersionesReceta_VersionRecetaId",
                        column: x => x.VersionRecetaId,
                        principalTable: "VersionesReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesCaracterizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaracterizacionId = table.Column<int>(type: "int", nullable: false),
                    TipoContaminanteId = table.Column<int>(type: "int", nullable: false),
                    Porcentaje = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesCaracterizacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesCaracterizacion_Caracterizaciones_CaracterizacionId",
                        column: x => x.CaracterizacionId,
                        principalTable: "Caracterizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesCaracterizacion_TiposContaminante_TipoContaminanteId",
                        column: x => x.TipoContaminanteId,
                        principalTable: "TiposContaminante",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AdvertenciasSimulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    Nivel = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdvertenciasSimulacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdvertenciasSimulacion_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConsumosRecurso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    TipoRecursoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumosRecurso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumosRecurso_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumosRecurso_TiposRecurso_TipoRecursoId",
                        column: x => x.TipoRecursoId,
                        principalTable: "TiposRecurso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ControlesCalidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioValidaId = table.Column<int>(type: "int", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cumple = table.Column<bool>(type: "bit", nullable: false),
                    IndiceGlobal = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControlesCalidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ControlesCalidad_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ControlesCalidad_Usuarios_UsuarioValidaId",
                        column: x => x.UsuarioValidaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LotesSimulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LotesSimulacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LotesSimulacion_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LotesSimulacion_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicionesProceso",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    VariableProcesoId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    DiaOEtapa = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicionesProceso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicionesProceso_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicionesProceso_VariablesProceso_VariableProcesoId",
                        column: x => x.VariableProcesoId,
                        principalTable: "VariablesProceso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosCosto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    CostoPorUnidadAceptable = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosCosto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosCosto_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResultadosEtapa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    EtapaRecetaId = table.Column<int>(type: "int", nullable: false),
                    MasaEntradaKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    MasaSalidaKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    MermaKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    PerdidaHumedadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadosEtapa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResultadosEtapa_EtapasReceta_EtapaRecetaId",
                        column: x => x.EtapaRecetaId,
                        principalTable: "EtapasReceta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResultadosEtapa_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResultadosImpacto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    IndicadorAmbientalId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadosImpacto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResultadosImpacto_IndicadoresAmbientales_IndicadorAmbientalId",
                        column: x => x.IndicadorAmbientalId,
                        principalTable: "IndicadoresAmbientales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResultadosImpacto_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subproductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subproductos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subproductos_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrazasLote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoteId = table.Column<int>(type: "int", nullable: false),
                    SimulacionId = table.Column<int>(type: "int", nullable: true),
                    Evento = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrazasLote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrazasLote_Lotes_LoteId",
                        column: x => x.LoteId,
                        principalTable: "Lotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrazasLote_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DefectosEstimados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlCalidadId = table.Column<int>(type: "int", nullable: false),
                    TipoDefectoId = table.Column<int>(type: "int", nullable: false),
                    UnidadesAfectadas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectosEstimados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefectosEstimados_ControlesCalidad_ControlCalidadId",
                        column: x => x.ControlCalidadId,
                        principalTable: "ControlesCalidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefectosEstimados_TiposDefecto_TipoDefectoId",
                        column: x => x.TipoDefectoId,
                        principalTable: "TiposDefecto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ResultadosIndicador",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlCalidadId = table.Column<int>(type: "int", nullable: false),
                    CriterioCalidadId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Semaforo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Explicacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResultadosIndicador", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResultadosIndicador_ControlesCalidad_ControlCalidadId",
                        column: x => x.ControlCalidadId,
                        principalTable: "ControlesCalidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ResultadosIndicador_CriteriosCalidad_CriterioCalidadId",
                        column: x => x.CriterioCalidadId,
                        principalTable: "CriteriosCalidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComparacionesEscenario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EscenarioBaseId = table.Column<int>(type: "int", nullable: false),
                    EscenarioComparadoId = table.Column<int>(type: "int", nullable: false),
                    DiferenciaUnidadesPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    DiferenciaCostoPct = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Conclusion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComparacionesEscenario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Escenarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionId = table.Column<int>(type: "int", nullable: false),
                    OptimizacionId = table.Column<int>(type: "int", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EsBase = table.Column<bool>(type: "bit", nullable: false),
                    Viable = table.Column<bool>(type: "bit", nullable: false),
                    UnidadesAceptables = table.Column<int>(type: "int", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    EnergiaKwh = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Hipotesis = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escenarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Escenarios_Simulaciones_SimulacionId",
                        column: x => x.SimulacionId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Optimizaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SimulacionBaseId = table.Column<int>(type: "int", nullable: false),
                    Objetivo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CombinacionesEvaluadas = table.Column<int>(type: "int", nullable: false),
                    EscenarioElegidoId = table.Column<int>(type: "int", nullable: true),
                    Explicacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Optimizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Optimizaciones_Escenarios_EscenarioElegidoId",
                        column: x => x.EscenarioElegidoId,
                        principalTable: "Escenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Optimizaciones_Simulaciones_SimulacionBaseId",
                        column: x => x.SimulacionBaseId,
                        principalTable: "Simulaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParametrosEscenario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EscenarioId = table.Column<int>(type: "int", nullable: false),
                    ParametroEtapaId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParametrosEscenario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParametrosEscenario_Escenarios_EscenarioId",
                        column: x => x.EscenarioId,
                        principalTable: "Escenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParametrosEscenario_ParametrosEtapa_ParametroEtapaId",
                        column: x => x.ParametroEtapaId,
                        principalTable: "ParametrosEtapa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RestriccionesOptimizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptimizacionId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Operador = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Limite = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestriccionesOptimizacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RestriccionesOptimizacion_Optimizaciones_OptimizacionId",
                        column: x => x.OptimizacionId,
                        principalTable: "Optimizaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdvertenciasSimulacion_SimulacionId",
                table: "AdvertenciasSimulacion",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Caracterizaciones_LoteId",
                table: "Caracterizaciones",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasificacionesLote_LoteId",
                table: "ClasificacionesLote",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasificacionesLote_ReglaClasificacionId",
                table: "ClasificacionesLote",
                column: "ReglaClasificacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClasificacionesLote_RutaProcesoId",
                table: "ClasificacionesLote",
                column: "RutaProcesoId");

            migrationBuilder.CreateIndex(
                name: "IX_ComparacionesEscenario_EscenarioBaseId",
                table: "ComparacionesEscenario",
                column: "EscenarioBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_ComparacionesEscenario_EscenarioComparadoId",
                table: "ComparacionesEscenario",
                column: "EscenarioComparadoId");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesEntrega_RecepcionId",
                table: "ComprobantesEntrega",
                column: "RecepcionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumosRecurso_SimulacionId",
                table: "ConsumosRecurso",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumosRecurso_TipoRecursoId",
                table: "ConsumosRecurso",
                column: "TipoRecursoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactosProveedor_ProveedorId",
                table: "ContactosProveedor",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlesCalidad_SimulacionId",
                table: "ControlesCalidad",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ControlesCalidad_UsuarioValidaId",
                table: "ControlesCalidad",
                column: "UsuarioValidaId");

            migrationBuilder.CreateIndex(
                name: "IX_CriteriosCalidad_ProductoId",
                table: "CriteriosCalidad",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_DefectosEstimados_ControlCalidadId",
                table: "DefectosEstimados",
                column: "ControlCalidadId");

            migrationBuilder.CreateIndex(
                name: "IX_DefectosEstimados_TipoDefectoId",
                table: "DefectosEstimados",
                column: "TipoDefectoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCaracterizacion_CaracterizacionId",
                table: "DetallesCaracterizacion",
                column: "CaracterizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCaracterizacion_TipoContaminanteId",
                table: "DetallesCaracterizacion",
                column: "TipoContaminanteId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesRecepcion_MateriaPrimaId",
                table: "DetallesRecepcion",
                column: "MateriaPrimaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesRecepcion_RecepcionId",
                table: "DetallesRecepcion",
                column: "RecepcionId");

            migrationBuilder.CreateIndex(
                name: "IX_Escenarios_OptimizacionId",
                table: "Escenarios",
                column: "OptimizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Escenarios_SimulacionId",
                table: "Escenarios",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EtapasReceta_VersionRecetaId",
                table: "EtapasReceta",
                column: "VersionRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_EvidenciasLote_LoteId",
                table: "EvidenciasLote",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadosOrden_OrdenProduccionId",
                table: "HistorialEstadosOrden",
                column: "OrdenProduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstadosOrden_UsuarioId",
                table: "HistorialEstadosOrden",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Insumos_UnidadMedidaId",
                table: "Insumos",
                column: "UnidadMedidaId");

            migrationBuilder.CreateIndex(
                name: "IX_InsumosReceta_InsumoId",
                table: "InsumosReceta",
                column: "InsumoId");

            migrationBuilder.CreateIndex(
                name: "IX_InsumosReceta_MateriaPrimaId",
                table: "InsumosReceta",
                column: "MateriaPrimaId");

            migrationBuilder.CreateIndex(
                name: "IX_InsumosReceta_VersionRecetaId",
                table: "InsumosReceta",
                column: "VersionRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_AlmacenId",
                table: "Lotes",
                column: "AlmacenId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_Codigo",
                table: "Lotes",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_DetalleRecepcionId",
                table: "Lotes",
                column: "DetalleRecepcionId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_MateriaPrimaId",
                table: "Lotes",
                column: "MateriaPrimaId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesSimulacion_LoteId",
                table: "LotesSimulacion",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesSimulacion_SimulacionId",
                table: "LotesSimulacion",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicionesProceso_SimulacionId",
                table: "MedicionesProceso",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicionesProceso_VariableProcesoId",
                table: "MedicionesProceso",
                column: "VariableProcesoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_LoteId",
                table: "MovimientosInventario",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_TipoMovimientoId",
                table: "MovimientosInventario",
                column: "TipoMovimientoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_UsuarioId",
                table: "MovimientosInventario",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Optimizaciones_EscenarioElegidoId",
                table: "Optimizaciones",
                column: "EscenarioElegidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Optimizaciones_SimulacionBaseId",
                table: "Optimizaciones",
                column: "SimulacionBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_EquipoId",
                table: "OrdenesProduccion",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_Numero",
                table: "OrdenesProduccion",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_UsuarioId",
                table: "OrdenesProduccion",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_VersionRecetaId",
                table: "OrdenesProduccion",
                column: "VersionRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_ParametrosEscenario_EscenarioId",
                table: "ParametrosEscenario",
                column: "EscenarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ParametrosEscenario_ParametroEtapaId",
                table: "ParametrosEscenario",
                column: "ParametroEtapaId");

            migrationBuilder.CreateIndex(
                name: "IX_ParametrosEtapa_EtapaRecetaId",
                table: "ParametrosEtapa",
                column: "EtapaRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_ParametrosSistema_Clave",
                table: "ParametrosSistema",
                column: "Clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerdidasMaterial_LoteId",
                table: "PerdidasMaterial",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Permisos_Codigo",
                table: "Permisos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recepciones_ProveedorId",
                table: "Recepciones",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Recepciones_UsuarioId",
                table: "Recepciones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_ProductoId",
                table: "Recetas",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosCosto_SimulacionId",
                table: "RegistrosCosto",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reportes_UsuarioId",
                table: "Reportes",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_RequisitosFabricacion_ProductoId",
                table: "RequisitosFabricacion",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasMaterial_LoteId",
                table: "ReservasMaterial",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasMaterial_OrdenProduccionId",
                table: "ReservasMaterial",
                column: "OrdenProduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_RestriccionesOptimizacion_OptimizacionId",
                table: "RestriccionesOptimizacion",
                column: "OptimizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosEtapa_EtapaRecetaId",
                table: "ResultadosEtapa",
                column: "EtapaRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosEtapa_SimulacionId",
                table: "ResultadosEtapa",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosImpacto_IndicadorAmbientalId",
                table: "ResultadosImpacto",
                column: "IndicadorAmbientalId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosImpacto_SimulacionId",
                table: "ResultadosImpacto",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosIndicador_ControlCalidadId",
                table: "ResultadosIndicador",
                column: "ControlCalidadId");

            migrationBuilder.CreateIndex(
                name: "IX_ResultadosIndicador_CriterioCalidadId",
                table: "ResultadosIndicador",
                column: "CriterioCalidadId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesPermisos_PermisoId",
                table: "RolesPermisos",
                column: "PermisoId");

            migrationBuilder.CreateIndex(
                name: "IX_RolesPermisos_RolId",
                table: "RolesPermisos",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Simulaciones_OrdenProduccionId",
                table: "Simulaciones",
                column: "OrdenProduccionId");

            migrationBuilder.CreateIndex(
                name: "IX_Simulaciones_UsuarioId",
                table: "Simulaciones",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Simulaciones_VersionRecetaId",
                table: "Simulaciones",
                column: "VersionRecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Subproductos_SimulacionId",
                table: "Subproductos",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_TarifasRecurso_TipoRecursoId",
                table: "TarifasRecurso",
                column: "TipoRecursoId");

            migrationBuilder.CreateIndex(
                name: "IX_TrazasLote_LoteId",
                table: "TrazasLote",
                column: "LoteId");

            migrationBuilder.CreateIndex(
                name: "IX_TrazasLote_SimulacionId",
                table: "TrazasLote",
                column: "SimulacionId");

            migrationBuilder.CreateIndex(
                name: "IX_ValoresIndicador_IndicadorAnaliticoId",
                table: "ValoresIndicador",
                column: "IndicadorAnaliticoId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionesReceta_RecetaId",
                table: "VersionesReceta",
                column: "RecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionesReceta_UsuarioId",
                table: "VersionesReceta",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_CodigosRecuperacion_Usuarios_UsuarioId",
                table: "CodigosRecuperacion",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ComparacionesEscenario_Escenarios_EscenarioBaseId",
                table: "ComparacionesEscenario",
                column: "EscenarioBaseId",
                principalTable: "Escenarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ComparacionesEscenario_Escenarios_EscenarioComparadoId",
                table: "ComparacionesEscenario",
                column: "EscenarioComparadoId",
                principalTable: "Escenarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Escenarios_Optimizaciones_OptimizacionId",
                table: "Escenarios",
                column: "OptimizacionId",
                principalTable: "Optimizaciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CodigosRecuperacion_Usuarios_UsuarioId",
                table: "CodigosRecuperacion");

            migrationBuilder.DropForeignKey(
                name: "FK_Escenarios_Simulaciones_SimulacionId",
                table: "Escenarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Optimizaciones_Simulaciones_SimulacionBaseId",
                table: "Optimizaciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Optimizaciones_Escenarios_EscenarioElegidoId",
                table: "Optimizaciones");

            migrationBuilder.DropTable(
                name: "AdvertenciasSimulacion");

            migrationBuilder.DropTable(
                name: "CategoriasProducto");

            migrationBuilder.DropTable(
                name: "ClasificacionesLote");

            migrationBuilder.DropTable(
                name: "ComparacionesEscenario");

            migrationBuilder.DropTable(
                name: "ComprobantesEntrega");

            migrationBuilder.DropTable(
                name: "ConsumosRecurso");

            migrationBuilder.DropTable(
                name: "ContactosProveedor");

            migrationBuilder.DropTable(
                name: "DefectosEstimados");

            migrationBuilder.DropTable(
                name: "DetallesCaracterizacion");

            migrationBuilder.DropTable(
                name: "EvidenciasLote");

            migrationBuilder.DropTable(
                name: "HistorialEstadosOrden");

            migrationBuilder.DropTable(
                name: "InsumosReceta");

            migrationBuilder.DropTable(
                name: "LotesSimulacion");

            migrationBuilder.DropTable(
                name: "MedicionesProceso");

            migrationBuilder.DropTable(
                name: "MovimientosInventario");

            migrationBuilder.DropTable(
                name: "ParametrosEscenario");

            migrationBuilder.DropTable(
                name: "ParametrosSistema");

            migrationBuilder.DropTable(
                name: "PerdidasMaterial");

            migrationBuilder.DropTable(
                name: "RegistrosCosto");

            migrationBuilder.DropTable(
                name: "Reportes");

            migrationBuilder.DropTable(
                name: "RequisitosFabricacion");

            migrationBuilder.DropTable(
                name: "ReservasMaterial");

            migrationBuilder.DropTable(
                name: "RestriccionesOptimizacion");

            migrationBuilder.DropTable(
                name: "ResultadosEtapa");

            migrationBuilder.DropTable(
                name: "ResultadosImpacto");

            migrationBuilder.DropTable(
                name: "ResultadosIndicador");

            migrationBuilder.DropTable(
                name: "RolesPermisos");

            migrationBuilder.DropTable(
                name: "Subproductos");

            migrationBuilder.DropTable(
                name: "TarifasRecurso");

            migrationBuilder.DropTable(
                name: "TrazasLote");

            migrationBuilder.DropTable(
                name: "ValoresIndicador");

            migrationBuilder.DropTable(
                name: "RutasProceso");

            migrationBuilder.DropTable(
                name: "TiposDefecto");

            migrationBuilder.DropTable(
                name: "Caracterizaciones");

            migrationBuilder.DropTable(
                name: "TiposContaminante");

            migrationBuilder.DropTable(
                name: "Insumos");

            migrationBuilder.DropTable(
                name: "VariablesProceso");

            migrationBuilder.DropTable(
                name: "TiposMovimiento");

            migrationBuilder.DropTable(
                name: "ParametrosEtapa");

            migrationBuilder.DropTable(
                name: "IndicadoresAmbientales");

            migrationBuilder.DropTable(
                name: "ControlesCalidad");

            migrationBuilder.DropTable(
                name: "CriteriosCalidad");

            migrationBuilder.DropTable(
                name: "Permisos");

            migrationBuilder.DropTable(
                name: "TiposRecurso");

            migrationBuilder.DropTable(
                name: "IndicadoresAnaliticos");

            migrationBuilder.DropTable(
                name: "Lotes");

            migrationBuilder.DropTable(
                name: "UnidadesMedida");

            migrationBuilder.DropTable(
                name: "EtapasReceta");

            migrationBuilder.DropTable(
                name: "Almacenes");

            migrationBuilder.DropTable(
                name: "DetallesRecepcion");

            migrationBuilder.DropTable(
                name: "Recepciones");

            migrationBuilder.DropTable(
                name: "Simulaciones");

            migrationBuilder.DropTable(
                name: "OrdenesProduccion");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "VersionesReceta");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropTable(
                name: "Escenarios");

            migrationBuilder.DropTable(
                name: "Optimizaciones");

            migrationBuilder.AddForeignKey(
                name: "FK_CodigosRecuperacion_Usuarios_UsuarioId",
                table: "CodigosRecuperacion",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
