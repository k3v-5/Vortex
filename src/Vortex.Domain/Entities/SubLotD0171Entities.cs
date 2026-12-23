using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for petty cash voucher details (e_CajaChica_Movimiento_Detalle).
/// Corresponds to legacy screen AbcMovimientosCajaChicaDetalle.aspx.
/// </summary>
public class PettyCashMovementDetailRecord
{
    public int Id { get; set; }
    public int IdMovimiento { get; set; }
    public int? IdProveedor { get; set; }
    public string? Proveedor { get; set; }
    public string? Folio { get; set; }
    public DateTime? Fecha { get; set; }
    public string? Concepto { get; set; }
    public string TipoComprobante { get; set; } = "FACTURA";
    public string? Observaciones { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Neto { get; set; }
    public int? IdXml { get; set; }
    public int? IdPdf { get; set; }
    public int? IdFactura { get; set; }
    public int? IdFacturaCxp { get; set; }
    public bool ConDeposito { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for petty cash cash in/out movements (e_CajaChica_Movimientos_Efectivo).
/// Corresponds to legacy screen AbcMovimientosCajaChicaEntradasSalidas.aspx.
/// </summary>
public class PettyCashCashMovementRecord
{
    public int Id { get; set; }
    public int IdCajaChica { get; set; }
    public int? IdProveedor { get; set; }
    public int? IdTrabajador { get; set; }
    public string? Folio { get; set; }
    public DateTime? Fecha { get; set; }
    public string TipoComprobante { get; set; } = "SIN COMPROBANTE";
    public string? Observaciones { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Neto { get; set; }
    public int? IdXml { get; set; }
    public int? IdPdf { get; set; }
    public int IdConcepto { get; set; }
    public int TipoMov { get; set; } // 0 = Entrada, 1 = Salida
    public string? Concepto { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public bool ConDeposito { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for foreign trailer interchange movements (e_MovimientosCajasExtranjeras).
/// Corresponds to legacy screen abcMovimientosCajaExtranjera.aspx.
/// </summary>
public class ForeignTrailerInterchangeMovementRecord
{
    public int Id { get; set; }
    public int IdUnidad { get; set; }
    public int IdBodega { get; set; }
    public int IdCliente { get; set; }
    public int TipoMovimientoCaja { get; set; }
    public string? TipoMovimiento { get; set; }
    public string? SubtipoMovimiento { get; set; }
    public decimal ImporteMovimiento { get; set; }
    public string Moneda { get; set; } = "PESOS";
    public decimal TipoDeCambio { get; set; } = 1.0m;
    public int IdProveedor { get; set; }
    public DateTime? FechaMovimiento { get; set; }
    public DateTime? FechaProgramada { get; set; }
    public int IdLinea { get; set; }
    public string? Observaciones { get; set; }
    public int? IdPedido { get; set; }
    public string? SubCliente { get; set; }
    public string? Agencia { get; set; }
    public string? Destino { get; set; }
    public string? Ruta { get; set; }
    public bool PendienteEnviarDatos { get; set; }
    public int? IdSubCliente { get; set; }
    public int? IdAgencia { get; set; }
    public int? IdOrigen { get; set; }
    public int? IdDestino { get; set; }
    public int? IdUnidadMovimiento { get; set; }
    public int? IdTrabajadorMovimiento { get; set; }
    public bool EstatusCaja { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for LARMONT foreign trailer movements (e_MovimientosCajasExtranjerasLarmont).
/// Corresponds to legacy screen abcMovimientosCajaExtranjeraLARMONT.aspx.
/// </summary>
public class ForeignTrailerLarmontMovementRecord
{
    public int Id { get; set; }
    public int? IdMovimientoMaster { get; set; }
    public int IdUnidad { get; set; }
    public int IdBodega { get; set; }
    public int IdCliente { get; set; }
    public string? SubtipoMovimiento { get; set; }
    public decimal ImporteMovimiento { get; set; }
    public string Moneda { get; set; } = "PESOS";
    public decimal TipoDeCambio { get; set; } = 1.0m;
    public int IdProveedor { get; set; }
    public DateTime? FechaColocador { get; set; }
    public string? Colocador { get; set; }
    public DateTime? FechaRecoleccion { get; set; }
    public DateTime? FechaCruce { get; set; }
    public int IdLinea { get; set; }
    public string? Observaciones { get; set; }
    public int? IdPedido { get; set; }
    public string? SubCliente { get; set; }
    public string? Agencia { get; set; }
    public string? Destino { get; set; }
    public string? Ruta { get; set; }
    public string? TipoRuta { get; set; }
    public bool PendienteEnviarDatos { get; set; }
    public bool PendienteCruce { get; set; }
    public int? IdSubCliente { get; set; }
    public int? IdAgencia { get; set; }
    public int? IdOrigen { get; set; }
    public int? IdDestino { get; set; }
    public int? IdUnidadMovimiento { get; set; }
    public bool EstatusCaja { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy entity for container yard movements (e_MovimientosPatioContenedor).
/// Corresponds to legacy screen AbcMovimientosPatio.aspx.
/// </summary>
public class AdvancedYardContainerMovementRecord
{
    public int Id { get; set; }
    public DateTime? Fecha { get; set; }
    public int OperadorId { get; set; }
    public int UnidadId { get; set; }
    public decimal KmInicial { get; set; }
    public decimal KmFinal { get; set; }
    public int TipoMovimientoId { get; set; }
    public string? Observaciones { get; set; }
    public string? NoContenedor { get; set; }
    public string? Booking { get; set; }
    public int ClienteId { get; set; }
    public int? SubClienteId { get; set; }
    public string? Sello { get; set; }
    public int LocalidadOrigenId { get; set; }
    public int LocalidadPosicionamientoId { get; set; }
    public int LocalidadDestinoId { get; set; }
    public int TamanoId { get; set; }
    public int EstatusContenedorId { get; set; }
    public int SubEstatusContenedorId { get; set; }
    public string? CodigoPostal { get; set; }
    public DateTime? FechaSalidaRuta { get; set; }
    public DateTime? FechaLlegadaCliente { get; set; }
    public DateTime? FechaSalidaCliente { get; set; }
    public DateTime? FechaLlegadaPuerto { get; set; }
    public DateTime? FechaIngresoContenedor { get; set; }
    public int? TipoGastoId { get; set; }
    public decimal Importe { get; set; }
    public int UnidadNegocioId { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
