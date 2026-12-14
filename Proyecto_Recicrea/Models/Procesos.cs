using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Proyecto_Recicrea.Models;

// Tablas de los módulos 01–13 que aún no tienen pantallas (se implementan en bimestres 2 y 3).

// ===== 01 · Acceso y configuración =====
public class Permiso
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Codigo { get; set; } = "";   // ej.: proveedores.crear
    [Required, StringLength(120)] public string Descripcion { get; set; } = "";
    [StringLength(40)] public string Modulo { get; set; } = "";
}

public class RolPermiso
{
    public int Id { get; set; }
    public int RolId { get; set; }
    [ValidateNever] public Rol Rol { get; set; } = null!;
    public int PermisoId { get; set; }
    [ValidateNever] public Permiso Permiso { get; set; } = null!;
}

public class ParametroSistema
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Clave { get; set; } = "";
    [Required, StringLength(250)] public string Valor { get; set; } = "";
    [StringLength(250)] public string? Descripcion { get; set; }
}

// ===== 02 · Proveedores y recepción =====
public class ContactoProveedor
{
    public int Id { get; set; }
    public int ProveedorId { get; set; }
    [ValidateNever] public Proveedor Proveedor { get; set; } = null!;
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [StringLength(60)] public string? Cargo { get; set; }
    [StringLength(20)] public string? Telefono { get; set; }
    [StringLength(120)] public string? Email { get; set; }
}

public class Recepcion
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Numero { get; set; } = "";
    public int ProveedorId { get; set; }
    [ValidateNever] public Proveedor Proveedor { get; set; } = null!;
    public int UsuarioId { get; set; }                 // REC que recibe
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal PesoTotalKg { get; set; }
    [StringLength(300)] public string? Observacion { get; set; }
}

public class DetalleRecepcion
{
    public int Id { get; set; }
    public int RecepcionId { get; set; }
    [ValidateNever] public Recepcion Recepcion { get; set; } = null!;
    public int MateriaPrimaId { get; set; }
    [ValidateNever] public MateriaPrima MateriaPrima { get; set; } = null!;
    [Range(0.001, 9999999)] public decimal PesoKg { get; set; }
}

public class ComprobanteEntrega
{
    public int Id { get; set; }
    public int RecepcionId { get; set; }
    [ValidateNever] public Recepcion Recepcion { get; set; } = null!;
    [Required, StringLength(30)] public string Numero { get; set; } = "";
    [StringLength(250)] public string? ArchivoUrl { get; set; }
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
}

// ===== 03 · Catálogo y clasificación =====
public class TipoContaminante
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";   // tierra, etiquetas, metales...
    public LineaMaterial Linea { get; set; }
}

public class RutaProceso
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    public LineaMaterial Linea { get; set; }
    [StringLength(300)] public string? Descripcion { get; set; }
}

public class Caracterizacion            // 300 registros mínimos (100 por línea)
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    [Range(0, 100)] public decimal PurezaPct { get; set; }
    [Range(0, 100)] public decimal HumedadPct { get; set; }
    [Range(0, 100)] public decimal ContaminacionPct { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

public class DetalleCaracterizacion
{
    public int Id { get; set; }
    public int CaracterizacionId { get; set; }
    [ValidateNever] public Caracterizacion Caracterizacion { get; set; } = null!;
    public int TipoContaminanteId { get; set; }
    [ValidateNever] public TipoContaminante TipoContaminante { get; set; } = null!;
    [Range(0, 100)] public decimal Porcentaje { get; set; }
}

public class ClasificacionLote
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    public int ReglaClasificacionId { get; set; }
    [ValidateNever] public ReglaClasificacion ReglaClasificacion { get; set; } = null!;
    public int? RutaProcesoId { get; set; }
    [ValidateNever] public RutaProceso? RutaProceso { get; set; }
    [StringLength(15)] public string Decision { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

// ===== 04 · Inventario =====
public class Almacen
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";
    [Range(0.001, 9999999)] public decimal CapacidadKg { get; set; }
    [StringLength(200)] public string? Ubicacion { get; set; }
}

public class Lote                       // 400 registros mínimos
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Codigo { get; set; } = "";
    public int DetalleRecepcionId { get; set; }
    [ValidateNever] public DetalleRecepcion DetalleRecepcion { get; set; } = null!;
    public int MateriaPrimaId { get; set; }
    [ValidateNever] public MateriaPrima MateriaPrima { get; set; } = null!;
    public int? AlmacenId { get; set; }
    [ValidateNever] public Almacen? Almacen { get; set; }
    [StringLength(80)] public string? Origen { get; set; }
    [Range(0.001, 9999999)] public decimal PesoInicialKg { get; set; }
    [Range(0, 9999999)] public decimal PesoDisponibleKg { get; set; }
    [StringLength(20)] public string Estado { get; set; } = "Recibido";   // Recibido, Aceptado, Rechazado, Consumido
    public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
}

public class EvidenciaLote
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    [Required, StringLength(250)] public string ArchivoUrl { get; set; } = "";
    [StringLength(200)] public string? Descripcion { get; set; }
}

public class TipoMovimiento
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Nombre { get; set; } = "";   // Entrada, Salida, Reserva, Pérdida, Ajuste
    public int Signo { get; set; }                                          // +1 suma, -1 resta
}

public class MovimientoInventario       // 1.000 registros mínimos
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    public int TipoMovimientoId { get; set; }
    [ValidateNever] public TipoMovimiento TipoMovimiento { get; set; } = null!;
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    [Range(0, 9999999)] public decimal CantidadKg { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    [StringLength(250)] public string? Motivo { get; set; }
}

public class ReservaMaterial
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    public int OrdenProduccionId { get; set; }
    [ValidateNever] public OrdenProduccion OrdenProduccion { get; set; } = null!;
    [Range(0, 9999999)] public decimal CantidadKg { get; set; }
    public bool Liberada { get; set; }
}

public class PerdidaMaterial
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    [Range(0, 9999999)] public decimal CantidadKg { get; set; }
    [StringLength(80)] public string Causa { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

// ===== 05 · Productos y recetas =====
public class CategoriaProducto
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Nombre { get; set; } = "";
}

public class UnidadMedida
{
    public int Id { get; set; }
    [Required, StringLength(15)] public string Simbolo { get; set; } = "";
    [Required, StringLength(40)] public string Nombre { get; set; } = "";
}

public class Insumo                     // aglutinantes, agua, aditivos
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";
    public int UnidadMedidaId { get; set; }
    [ValidateNever] public UnidadMedida UnidadMedida { get; set; } = null!;
    [Range(0, 9999999)] public decimal CostoUnitario { get; set; }
}

public class Receta                     // 100 registros mínimos
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    [ValidateNever] public Producto Producto { get; set; } = null!;
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [StringLength(20)] public string Estado { get; set; } = "Borrador";
    [ValidateNever] public List<VersionReceta> Versiones { get; set; } = [];
}

public class VersionReceta
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    [ValidateNever] public Receta Receta { get; set; } = null!;
    [Range(1, 100000)] public int Numero { get; set; }
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    [StringLength(300)] public string? CambiosRealizados { get; set; }
    public bool Vigente { get; set; }
    [ValidateNever] public List<InsumoReceta> Insumos { get; set; } = [];
    [ValidateNever] public List<EtapaReceta> Etapas { get; set; } = [];
}

public class InsumoReceta
{
    public int Id { get; set; }
    public int VersionRecetaId { get; set; }
    [ValidateNever] public VersionReceta VersionReceta { get; set; } = null!;
    public int? MateriaPrimaId { get; set; }
    [ValidateNever] public MateriaPrima? MateriaPrima { get; set; }
    public int? InsumoId { get; set; }
    [ValidateNever] public Insumo? Insumo { get; set; }
    [Range(0.0001, 1)] public decimal Proporcion { get; set; }                                  // fracción de la mezcla
}

public class EtapaReceta
{
    public int Id { get; set; }
    public int VersionRecetaId { get; set; }
    [ValidateNever] public VersionReceta VersionReceta { get; set; } = null!;
    [Range(1, 100000)] public int Orden { get; set; }
    [Required, StringLength(60)] public string Nombre { get; set; } = "";   // triturar, lavar, moldear...
    [Range(0, 100)] public decimal MermaEsperadaPct { get; set; }
    [Range(0, 9999999)] public decimal DuracionHoras { get; set; }
    [ValidateNever] public List<ParametroEtapa> Parametros { get; set; } = [];
}

public class ParametroEtapa
{
    public int Id { get; set; }
    public int EtapaRecetaId { get; set; }
    [ValidateNever] public EtapaReceta EtapaReceta { get; set; } = null!;
    [Required, StringLength(60)] public string Nombre { get; set; } = "";   // temperatura, presión, humedad...
    [StringLength(15)] public string Unidad { get; set; } = "";
    public decimal ValorMin { get; set; }
    public decimal ValorMax { get; set; }
    public decimal ValorDefecto { get; set; }
    [StringLength(200)] public string? Fuente { get; set; }                  // cita o "supuesto educativo"
}

public class CriterioCalidad
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    [ValidateNever] public Producto Producto { get; set; } = null!;
    [Required, StringLength(60)] public string Indicador { get; set; } = "";
    [StringLength(15)] public string Unidad { get; set; } = "";
    public decimal RangoMin { get; set; }
    public decimal RangoMax { get; set; }
    [StringLength(200)] public string? Fuente { get; set; }
}

public class RequisitoFabricacion
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    [ValidateNever] public Producto Producto { get; set; } = null!;
    [Required, StringLength(200)] public string Descripcion { get; set; } = "";
}

// ===== 06 · Simulación de transformación =====
public class Simulacion                 // 75 mínimas (25 por línea)
{
    public int Id { get; set; }
    public int VersionRecetaId { get; set; }
    [ValidateNever] public VersionReceta VersionReceta { get; set; } = null!;
    public int? OrdenProduccionId { get; set; }
    [ValidateNever] public OrdenProduccion? OrdenProduccion { get; set; }
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public decimal MasaEntradaKg { get; set; }
    public decimal MasaUtilKg { get; set; }
    public int UnidadesEstimadas { get; set; }
    [StringLength(20)] public string Estado { get; set; } = "Pendiente";
}

public class LoteSimulacion
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    [Range(0, 9999999)] public decimal CantidadKg { get; set; }
}

public class ResultadoEtapa             // balance de masa por etapa
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int EtapaRecetaId { get; set; }
    [ValidateNever] public EtapaReceta EtapaReceta { get; set; } = null!;
    public decimal MasaEntradaKg { get; set; }
    public decimal MasaSalidaKg { get; set; }
    public decimal MermaKg { get; set; }
    public decimal PerdidaHumedadKg { get; set; }                            // compostaje: humedad/gases, no rechazo sólido
}

public class Subproducto
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    [Required, StringLength(60)] public string Nombre { get; set; } = "";   // acero, fibras, lixiviado...
    [Range(0, 9999999)] public decimal CantidadKg { get; set; }
}

public class AdvertenciaSimulacion
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    [StringLength(15)] public string Nivel { get; set; } = "Info";
    [Required, StringLength(300)] public string Mensaje { get; set; } = "";
}

public class VariableProceso
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Nombre { get; set; } = "";   // temperatura, humedad, pH...
    [StringLength(15)] public string Unidad { get; set; } = "";
    public LineaMaterial Linea { get; set; }
}

public class MedicionProceso            // 1.000 registros mínimos
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int VariableProcesoId { get; set; }
    [ValidateNever] public VariableProceso VariableProceso { get; set; } = null!;
    public decimal Valor { get; set; }
    public int DiaOEtapa { get; set; }
}

// ===== 07 · Laboratorio de calidad =====
public class TipoDefecto
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";
    [StringLength(250)] public string? CausaProbable { get; set; }
}

public class ControlCalidad             // 500 registros mínimos
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int? UsuarioValidaId { get; set; }                                // GES
    [ValidateNever] public Usuario? UsuarioValida { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public bool Cumple { get; set; }
    public decimal? IndiceGlobal { get; set; }                               // educativo, no sustituye indicadores
}

public class ResultadoIndicador
{
    public int Id { get; set; }
    public int ControlCalidadId { get; set; }
    [ValidateNever] public ControlCalidad ControlCalidad { get; set; } = null!;
    public int CriterioCalidadId { get; set; }
    [ValidateNever] public CriterioCalidad CriterioCalidad { get; set; } = null!;
    public decimal Valor { get; set; }
    [StringLength(10)] public string Semaforo { get; set; } = "Verde";
    [StringLength(250)] public string? Explicacion { get; set; }
}

public class DefectoEstimado
{
    public int Id { get; set; }
    public int ControlCalidadId { get; set; }
    [ValidateNever] public ControlCalidad ControlCalidad { get; set; } = null!;
    public int TipoDefectoId { get; set; }
    [ValidateNever] public TipoDefecto TipoDefecto { get; set; } = null!;
    public int UnidadesAfectadas { get; set; }
}

// ===== 08 · Costos y recursos =====
public class TipoRecurso
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Nombre { get; set; } = "";   // agua, energía, mano de obra
    [StringLength(15)] public string Unidad { get; set; } = "";              // m³, kWh, h
}

public class TarifaRecurso
{
    public int Id { get; set; }
    public int TipoRecursoId { get; set; }
    [ValidateNever] public TipoRecurso TipoRecurso { get; set; } = null!;
    [Range(0, 9999999)] public decimal CostoUnitario { get; set; }
    public DateTime VigenteDesde { get; set; } = DateTime.UtcNow;
}

public class ConsumoRecurso
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int TipoRecursoId { get; set; }
    [ValidateNever] public TipoRecurso TipoRecurso { get; set; } = null!;
    [Range(0, 9999999)] public decimal Cantidad { get; set; }
}

public class RegistroCosto              // 300 registros mínimos
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    [StringLength(40)] public string Concepto { get; set; } = "";
    [Range(0, 9999999)] public decimal Monto { get; set; }
    public decimal CostoPorUnidadAceptable { get; set; }
}

// ===== 09 · Planificación y órdenes =====
public class Equipo
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";   // trituradora, prensa, compostera
    public LineaMaterial Linea { get; set; }
    [Range(0.001, 9999999)] [Display(Name = "Capacidad (kg/h)")] public decimal CapacidadKgHora { get; set; }
}

public class OrdenProduccion            // 150 registros mínimos
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string Numero { get; set; } = "";
    public int VersionRecetaId { get; set; }
    [ValidateNever] public VersionReceta VersionReceta { get; set; } = null!;
    public int? EquipoId { get; set; }
    [ValidateNever] public Equipo? Equipo { get; set; }
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    [Range(1, 100000)] public int UnidadesObjetivo { get; set; }
    [StringLength(20)] public string Estado { get; set; } = "Planificada";
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}

public class HistorialEstadoOrden
{
    public int Id { get; set; }
    public int OrdenProduccionId { get; set; }
    [ValidateNever] public OrdenProduccion OrdenProduccion { get; set; } = null!;
    [StringLength(20)] public string Estado { get; set; } = "";
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

// ===== 10 · Optimizador =====
public class Optimizacion               // 75 registros mínimos
{
    public int Id { get; set; }
    public int SimulacionBaseId { get; set; }
    [ValidateNever] public Simulacion SimulacionBase { get; set; } = null!;
    [StringLength(30)] public string Objetivo { get; set; } = "MaxUnidades"; // MaxUnidades, MinCosto, MinEnergia
    public int CombinacionesEvaluadas { get; set; }
    public int? EscenarioElegidoId { get; set; }
    [ValidateNever] public Escenario? EscenarioElegido { get; set; }
    [StringLength(500)] public string? Explicacion { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

public class RestriccionOptimizacion
{
    public int Id { get; set; }
    public int OptimizacionId { get; set; }
    [ValidateNever] public Optimizacion Optimizacion { get; set; } = null!;
    [Required, StringLength(80)] public string Descripcion { get; set; } = "";
    [StringLength(5)] public string Operador { get; set; } = "<=";
    public decimal Limite { get; set; }
    public bool Activa { get; set; } = true;
}

// ===== 11 · Escenarios =====
public class Escenario                  // 375 registros mínimos
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int? OptimizacionId { get; set; }
    [ValidateNever] public Optimizacion? Optimizacion { get; set; }
    [StringLength(80)] public string Nombre { get; set; } = "";
    public bool EsBase { get; set; }
    public bool Viable { get; set; }
    public int UnidadesAceptables { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal EnergiaKwh { get; set; }
    [StringLength(300)] public string? Hipotesis { get; set; }
}

public class ParametroEscenario
{
    public int Id { get; set; }
    public int EscenarioId { get; set; }
    [ValidateNever] public Escenario Escenario { get; set; } = null!;
    public int ParametroEtapaId { get; set; }
    [ValidateNever] public ParametroEtapa ParametroEtapa { get; set; } = null!;
    public decimal Valor { get; set; }
}

public class ComparacionEscenario
{
    public int Id { get; set; }
    public int EscenarioBaseId { get; set; }
    [ValidateNever] public Escenario EscenarioBase { get; set; } = null!;
    public int EscenarioComparadoId { get; set; }
    [ValidateNever] public Escenario EscenarioComparado { get; set; } = null!;
    [Range(0, 100)] public decimal DiferenciaUnidadesPct { get; set; }
    [Range(0, 100)] public decimal DiferenciaCostoPct { get; set; }
    [StringLength(300)] public string? Conclusion { get; set; }
}

// ===== 12 · Impacto y trazabilidad =====
public class TrazaLote
{
    public int Id { get; set; }
    public int LoteId { get; set; }
    [ValidateNever] public Lote Lote { get; set; } = null!;
    public int? SimulacionId { get; set; }
    [ValidateNever] public Simulacion? Simulacion { get; set; }
    [StringLength(60)] public string Evento { get; set; } = "";              // recibido, clasificado, transformado...
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
}

public class IndicadorAmbiental
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";   // kg desviados de relleno, CO2e evitado
    [StringLength(15)] public string Unidad { get; set; } = "";
    [StringLength(200)] public string? Supuesto { get; set; }
}

public class ResultadoImpacto
{
    public int Id { get; set; }
    public int SimulacionId { get; set; }
    [ValidateNever] public Simulacion Simulacion { get; set; } = null!;
    public int IndicadorAmbientalId { get; set; }
    [ValidateNever] public IndicadorAmbiental IndicadorAmbiental { get; set; } = null!;
    public decimal Valor { get; set; }
}

// ===== 13 · Reportes y estadísticas =====
public class IndicadorAnalitico         // 10 mínimos
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nombre { get; set; } = "";
    [StringLength(250)] public string? Formula { get; set; }
}

public class ValorIndicador
{
    public int Id { get; set; }
    public int IndicadorAnaliticoId { get; set; }
    [ValidateNever] public IndicadorAnalitico IndicadorAnalitico { get; set; } = null!;
    public DateTime Periodo { get; set; }
    public decimal Valor { get; set; }
}

public class Reporte                    // 5 comparativos mínimos
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Titulo { get; set; } = "";
    [StringLength(40)] public string Tipo { get; set; } = "";
    public int UsuarioId { get; set; }
    [ValidateNever] public Usuario Usuario { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public DateTime? PeriodoDesde { get; set; }
    public DateTime? PeriodoHasta { get; set; }
    [StringLength(250)] public string? ArchivoUrl { get; set; }
}
