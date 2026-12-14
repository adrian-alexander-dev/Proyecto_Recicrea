using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_Recicrea.Models;

namespace Proyecto_Recicrea.Data;

public class RecicreaContext(DbContextOptions<RecicreaContext> options) : DbContext(options)
{
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Organizacion> Organizaciones => Set<Organizacion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<CodigoRecuperacion> CodigosRecuperacion => Set<CodigoRecuperacion>();
    public DbSet<RegistroAcceso> RegistrosAcceso => Set<RegistroAcceso>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<MateriaPrima> MateriasPrimas => Set<MateriaPrima>();
    public DbSet<ReglaClasificacion> ReglasClasificacion => Set<ReglaClasificacion>();
    public DbSet<Producto> Productos => Set<Producto>();

    // Módulos 01–13 aún sin pantallas (Models/Procesos.cs)
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();
    public DbSet<ParametroSistema> ParametrosSistema => Set<ParametroSistema>();
    public DbSet<ContactoProveedor> ContactosProveedor => Set<ContactoProveedor>();
    public DbSet<Recepcion> Recepciones => Set<Recepcion>();
    public DbSet<DetalleRecepcion> DetallesRecepcion => Set<DetalleRecepcion>();
    public DbSet<ComprobanteEntrega> ComprobantesEntrega => Set<ComprobanteEntrega>();
    public DbSet<TipoContaminante> TiposContaminante => Set<TipoContaminante>();
    public DbSet<RutaProceso> RutasProceso => Set<RutaProceso>();
    public DbSet<Caracterizacion> Caracterizaciones => Set<Caracterizacion>();
    public DbSet<DetalleCaracterizacion> DetallesCaracterizacion => Set<DetalleCaracterizacion>();
    public DbSet<ClasificacionLote> ClasificacionesLote => Set<ClasificacionLote>();
    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<EvidenciaLote> EvidenciasLote => Set<EvidenciaLote>();
    public DbSet<TipoMovimiento> TiposMovimiento => Set<TipoMovimiento>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<ReservaMaterial> ReservasMaterial => Set<ReservaMaterial>();
    public DbSet<PerdidaMaterial> PerdidasMaterial => Set<PerdidaMaterial>();
    public DbSet<CategoriaProducto> CategoriasProducto => Set<CategoriaProducto>();
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<Insumo> Insumos => Set<Insumo>();
    public DbSet<Receta> Recetas => Set<Receta>();
    public DbSet<VersionReceta> VersionesReceta => Set<VersionReceta>();
    public DbSet<InsumoReceta> InsumosReceta => Set<InsumoReceta>();
    public DbSet<EtapaReceta> EtapasReceta => Set<EtapaReceta>();
    public DbSet<ParametroEtapa> ParametrosEtapa => Set<ParametroEtapa>();
    public DbSet<CriterioCalidad> CriteriosCalidad => Set<CriterioCalidad>();
    public DbSet<RequisitoFabricacion> RequisitosFabricacion => Set<RequisitoFabricacion>();
    public DbSet<Simulacion> Simulaciones => Set<Simulacion>();
    public DbSet<LoteSimulacion> LotesSimulacion => Set<LoteSimulacion>();
    public DbSet<ResultadoEtapa> ResultadosEtapa => Set<ResultadoEtapa>();
    public DbSet<Subproducto> Subproductos => Set<Subproducto>();
    public DbSet<AdvertenciaSimulacion> AdvertenciasSimulacion => Set<AdvertenciaSimulacion>();
    public DbSet<VariableProceso> VariablesProceso => Set<VariableProceso>();
    public DbSet<MedicionProceso> MedicionesProceso => Set<MedicionProceso>();
    public DbSet<TipoDefecto> TiposDefecto => Set<TipoDefecto>();
    public DbSet<ControlCalidad> ControlesCalidad => Set<ControlCalidad>();
    public DbSet<ResultadoIndicador> ResultadosIndicador => Set<ResultadoIndicador>();
    public DbSet<DefectoEstimado> DefectosEstimados => Set<DefectoEstimado>();
    public DbSet<TipoRecurso> TiposRecurso => Set<TipoRecurso>();
    public DbSet<TarifaRecurso> TarifasRecurso => Set<TarifaRecurso>();
    public DbSet<ConsumoRecurso> ConsumosRecurso => Set<ConsumoRecurso>();
    public DbSet<RegistroCosto> RegistrosCosto => Set<RegistroCosto>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<OrdenProduccion> OrdenesProduccion => Set<OrdenProduccion>();
    public DbSet<HistorialEstadoOrden> HistorialEstadosOrden => Set<HistorialEstadoOrden>();
    public DbSet<Optimizacion> Optimizaciones => Set<Optimizacion>();
    public DbSet<RestriccionOptimizacion> RestriccionesOptimizacion => Set<RestriccionOptimizacion>();
    public DbSet<Escenario> Escenarios => Set<Escenario>();
    public DbSet<ParametroEscenario> ParametrosEscenario => Set<ParametroEscenario>();
    public DbSet<ComparacionEscenario> ComparacionesEscenario => Set<ComparacionEscenario>();
    public DbSet<TrazaLote> TrazasLote => Set<TrazaLote>();
    public DbSet<IndicadorAmbiental> IndicadoresAmbientales => Set<IndicadorAmbiental>();
    public DbSet<ResultadoImpacto> ResultadosImpacto => Set<ResultadoImpacto>();
    public DbSet<IndicadorAnalitico> IndicadoresAnaliticos => Set<IndicadorAnalitico>();
    public DbSet<ValorIndicador> ValoresIndicador => Set<ValorIndicador>();
    public DbSet<Reporte> Reportes => Set<Reporte>();

    static readonly Dictionary<Type, string> Esquemas = new (string Esquema, Type[] Tipos)[]
    {
        ("seguridad", [typeof(Usuario), typeof(Rol), typeof(CodigoRecuperacion), typeof(RegistroAcceso), typeof(Permiso), typeof(RolPermiso)]),
        ("admin", [typeof(Organizacion), typeof(ParametroSistema)]),
        ("proveedores", [typeof(Proveedor), typeof(ContactoProveedor), typeof(Recepcion), typeof(DetalleRecepcion), typeof(ComprobanteEntrega)]),
        ("clasificacion", [typeof(MateriaPrima), typeof(ReglaClasificacion), typeof(TipoContaminante), typeof(RutaProceso), typeof(Caracterizacion), typeof(DetalleCaracterizacion), typeof(ClasificacionLote)]),
        ("inventario", [typeof(Almacen), typeof(Lote), typeof(EvidenciaLote), typeof(TipoMovimiento), typeof(MovimientoInventario), typeof(ReservaMaterial), typeof(PerdidaMaterial)]),
        ("productos", [typeof(Producto), typeof(CategoriaProducto), typeof(UnidadMedida), typeof(Insumo), typeof(Receta), typeof(VersionReceta), typeof(InsumoReceta), typeof(EtapaReceta), typeof(ParametroEtapa), typeof(CriterioCalidad), typeof(RequisitoFabricacion)]),
        ("simulacion", [typeof(Simulacion), typeof(LoteSimulacion), typeof(ResultadoEtapa), typeof(Subproducto), typeof(AdvertenciaSimulacion), typeof(VariableProceso), typeof(MedicionProceso)]),
        ("calidad", [typeof(TipoDefecto), typeof(ControlCalidad), typeof(ResultadoIndicador), typeof(DefectoEstimado)]),
        ("costos", [typeof(TipoRecurso), typeof(TarifaRecurso), typeof(ConsumoRecurso), typeof(RegistroCosto)]),
        ("produccion", [typeof(Equipo), typeof(OrdenProduccion), typeof(HistorialEstadoOrden)]),
        ("optimizacion", [typeof(Optimizacion), typeof(RestriccionOptimizacion), typeof(Escenario), typeof(ParametroEscenario), typeof(ComparacionEscenario)]),
        ("trazabilidad", [typeof(TrazaLote), typeof(IndicadorAmbiental), typeof(ResultadoImpacto)]),
        ("reportes", [typeof(IndicadorAnalitico), typeof(ValorIndicador), typeof(Reporte)]),
    }.SelectMany(g => g.Tipos.Select(t => (t, g.Esquema))).ToDictionary(x => x.t, x => x.Esquema);

    protected override void ConfigureConventions(ModelConfigurationBuilder c) =>
        c.Properties<LineaMaterial>().HaveConversion<string>().HaveMaxLength(15);

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Optimización ↔ Escenario son dos relaciones distintas, no una 1:1.
        b.Entity<Escenario>().HasOne(e => e.Optimizacion).WithMany().HasForeignKey(e => e.OptimizacionId);
        b.Entity<Optimizacion>().HasOne(o => o.EscenarioElegido).WithMany().HasForeignKey(o => o.EscenarioElegidoId);
        b.Entity<Permiso>().HasIndex(p => p.Codigo).IsUnique();
        b.Entity<Lote>().HasIndex(l => l.Codigo).IsUnique();
        b.Entity<OrdenProduccion>().HasIndex(o => o.Numero).IsUnique();
        b.Entity<ParametroSistema>().HasIndex(p => p.Clave).IsUnique();

        b.Entity<Rol>().HasIndex(r => r.Codigo).IsUnique();
        b.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
        b.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Usuario>().Property(u => u.Estado).HasConversion<string>().HasMaxLength(15);
        b.Entity<Usuario>().HasOne(u => u.Rol).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Usuario>().HasOne(u => u.Organizacion).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<Proveedor>().HasIndex(p => p.Identificacion).IsUnique();
        b.Entity<Proveedor>().HasOne(p => p.Organizacion).WithMany().OnDelete(DeleteBehavior.Restrict);
        b.Entity<MateriaPrima>().HasIndex(m => m.Codigo).IsUnique();
        b.Entity<ReglaClasificacion>().HasOne(r => r.MateriaPrima).WithMany().OnDelete(DeleteBehavior.Restrict);

        // Enums como texto: la BD queda legible para el diccionario de datos.
        b.Entity<MateriaPrima>().Property(m => m.Linea).HasConversion<string>().HasMaxLength(15);
        b.Entity<ReglaClasificacion>().Property(r => r.Decision).HasConversion<string>().HasMaxLength(15);
        b.Entity<Producto>().Property(p => p.Linea).HasConversion<string>().HasMaxLength(15);
        b.Entity<Producto>().Property(p => p.Estado).HasConversion<string>().HasMaxLength(15);

        foreach (var p in b.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        { p.SetPrecision(10); p.SetScale(3); }

        // Sin borrados en cascada: SQL Server rechaza rutas múltiples y la trazabilidad no debe perderse.
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        // Un esquema de SQL Server por módulo (seguridad.Usuarios, inventario.Lotes...).
        foreach (var t in b.Model.GetEntityTypes())
            t.SetSchema(Esquemas.TryGetValue(t.ClrType, out var s) ? s
                : throw new InvalidOperationException($"La entidad {t.ClrType.Name} no tiene esquema asignado en RecicreaContext.Esquemas."));

        b.Entity<Rol>().HasData(
            new Rol { Id = 1, Codigo = Models.Roles.ADM, Nombre = "Administrador", Descripcion = "Usuarios, organizaciones, permisos y configuración general" },
            new Rol { Id = 2, Codigo = Models.Roles.REC, Nombre = "Recepción", Descripcion = "Proveedores, lotes, clasificación y movimientos" },
            new Rol { Id = 3, Codigo = Models.Roles.ING, Nombre = "Analista de procesos", Descripcion = "Recetas, simulaciones y optimización" },
            new Rol { Id = 4, Codigo = Models.Roles.GES, Nombre = "Gestor ambiental/calidad", Descripcion = "Revisa supuestos, criterios y resultados" },
            new Rol { Id = 5, Codigo = Models.Roles.CLI, Nombre = "Cliente/aliado", Descripcion = "Consulta fichas y resultados aprobados" });

        b.Entity<CategoriaProducto>().HasIndex(c => c.Nombre).IsUnique();
        b.Entity<CategoriaProducto>().HasData(
            new CategoriaProducto { Id = 1, Nombre = "Mobiliario" },
            new CategoriaProducto { Id = 2, Nombre = "Jardinería" },
            new CategoriaProducto { Id = 3, Nombre = "Pisos y revestimientos" },
            new CategoriaProducto { Id = 4, Nombre = "Abono" },
            new CategoriaProducto { Id = 5, Nombre = "Construcción" });

        // Id 1 (Entrada) lo usa solo la recepción; los demás se registran a mano en Movimientos.
        b.Entity<TipoMovimiento>().HasData(
            new TipoMovimiento { Id = 1, Nombre = "Entrada", Signo = 1 },
            new TipoMovimiento { Id = 2, Nombre = "Salida", Signo = -1 },
            new TipoMovimiento { Id = 3, Nombre = "Pérdida", Signo = -1 },
            new TipoMovimiento { Id = 4, Nombre = "Ajuste positivo", Signo = 1 },
            new TipoMovimiento { Id = 5, Nombre = "Ajuste negativo", Signo = -1 });

        // Reglas base por materia prima: A acepta, B acepta con limpieza, C rechaza (cubre cualquier valor).
        var materias = new (int Id, decimal Pureza, decimal Contaminacion, string Ruta)[]
        {
            (1, 90, 5, "Lavado → trituración → extrusión/moldeo"), (2, 88, 6, "Lavado → trituración → moldeo"),
            (3, 88, 6, "Lavado → trituración → moldeo"), (4, 70, 10, "Trituración → separación de acero y fibras → prensado"),
            (5, 85, 3, "Mezcla → compostaje → maduración"), (6, 85, 3, "Mezcla → compostaje → maduración"),
        };
        b.Entity<ReglaClasificacion>().HasData(materias.SelectMany((m, i) => new[]
        {
            new ReglaClasificacion { Id = i * 3 + 1, MateriaPrimaId = m.Id, Grado = "A", PurezaDesde = m.Pureza, ContaminacionHasta = m.Contaminacion, Decision = DecisionClasificacion.Aceptar, RutaProceso = m.Ruta },
            new ReglaClasificacion { Id = i * 3 + 2, MateriaPrimaId = m.Id, Grado = "B", PurezaDesde = m.Pureza - 10, ContaminacionHasta = m.Contaminacion + 5, Decision = DecisionClasificacion.Condicional, RutaProceso = "Limpieza adicional → " + m.Ruta },
            new ReglaClasificacion { Id = i * 3 + 3, MateriaPrimaId = m.Id, Grado = "C", PurezaDesde = 0, ContaminacionHasta = 100, Decision = DecisionClasificacion.Rechazar },
        }).ToArray());

        b.Entity<MateriaPrima>().HasData(
            new MateriaPrima { Id = 1, Codigo = "PET", Nombre = "Tereftalato de polietileno", Linea = LineaMaterial.Plastico, PurezaMinima = 90, ContaminacionMaxima = 5, Descripcion = "Botellas y envases transparentes" },
            new MateriaPrima { Id = 2, Codigo = "HDPE", Nombre = "Polietileno de alta densidad", Linea = LineaMaterial.Plastico, PurezaMinima = 88, ContaminacionMaxima = 6, Descripcion = "Envases de detergente, tapas" },
            new MateriaPrima { Id = 3, Codigo = "PP", Nombre = "Polipropileno", Linea = LineaMaterial.Plastico, PurezaMinima = 88, ContaminacionMaxima = 6, Descripcion = "Sillas, baldes, tapas" },
            new MateriaPrima { Id = 4, Codigo = "NFU", Nombre = "Neumático fuera de uso", Linea = LineaMaterial.Caucho, PurezaMinima = 70, ContaminacionMaxima = 10, Descripcion = "Caucho con acero y fibras" },
            new MateriaPrima { Id = 5, Codigo = "ORG-H", Nombre = "Orgánico húmedo (verde)", Linea = LineaMaterial.Organico, PurezaMinima = 85, ContaminacionMaxima = 3, Descripcion = "Restos de frutas, verduras, césped" },
            new MateriaPrima { Id = 6, Codigo = "ORG-S", Nombre = "Orgánico seco (marrón)", Linea = LineaMaterial.Organico, PurezaMinima = 85, ContaminacionMaxima = 3, Descripcion = "Hojas secas, aserrín, cartón" });
    }

    // Crea el administrador inicial si no existe ningún usuario.
    public static void SembrarAdmin(RecicreaContext db, IConfiguration cfg)
    {
        var hasher = new PasswordHasher<Usuario>();
        var pass = cfg["Seed:AdminPassword"];
        if (!db.Usuarios.Any() && !string.IsNullOrWhiteSpace(pass))
        {
            var admin = new Usuario
            {
                NombreUsuario = cfg["Seed:AdminUsuario"] ?? "admin",
                NombreCompleto = "Administrador Recicrea",
                Email = cfg["Seed:AdminEmail"] ?? "admin@recicrea.local",
                RolId = 1
            };
            admin.PasswordHash = hasher.HashPassword(admin, pass);
            db.Usuarios.Add(admin);
        }

        // Cuentas de prueba por rol (solo existen en appsettings.Development.json). Se crean si aún no existen.
        foreach (var s in cfg.GetSection("Seed:Usuarios").GetChildren())
        {
            string usuario = s["Usuario"] ?? "", clave = s["Password"] ?? "", rol = s["Rol"] ?? "";
            if (usuario == "" || clave == "" || db.Usuarios.Any(u => u.NombreUsuario == usuario)) continue;
            var r = db.Roles.FirstOrDefault(x => x.Codigo == rol);
            if (r == null) continue;
            var u = new Usuario { NombreUsuario = usuario, NombreCompleto = s["Nombre"] ?? usuario, Email = s["Email"] ?? $"{usuario}@recicrea.local", RolId = r.Id };
            u.PasswordHash = hasher.HashPassword(u, clave);
            db.Usuarios.Add(u);
        }
        db.SaveChanges();
    }
}
