using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for bank account-to-account transfers (e_MovimientoCuentaCuenta).
/// Corresponds to legacy screen abcMovimientoCuentaaCuenta.aspx.
/// </summary>
public class AccountToAccountTransferRecord
{
    public int Id { get; set; }
    public string? Folio { get; set; }
    public string? ReferenciaEgreso { get; set; }
    public string? ReferenciaIngreso { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal Monto { get; set; }
    public int IdBancoA { get; set; }
    public int IdBancoB { get; set; }
    public decimal TipoCambio { get; set; }
    public int? IdPolizaContable { get; set; }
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
/// Legacy entity for bank account-to-account transfer V2 with currency exchange (e_MovimientoCuentaCuenta_v2).
/// Corresponds to legacy screen abcMovimientoCuentaaCuenta_v2.aspx.
/// </summary>
public class AccountToAccountTransferV2Record
{
    public int Id { get; set; }
    public string? FolioMovimientoEgreso { get; set; }
    public string? ReferenciaEgreso { get; set; }
    public DateTime? FechaEgreso { get; set; }
    public decimal MontoEgreso { get; set; }
    public decimal TipoCambioEgreso { get; set; } = 1.0m;
    public string? FolioMovimientoIngreso { get; set; }
    public string? ReferenciaIngreso { get; set; }
    public DateTime? FechaIngreso { get; set; }
    public decimal MontoIngreso { get; set; }
    public decimal TipoCambioIngreso { get; set; } = 1.0m;
    public bool EsCompraVentaDolar { get; set; }
    public int IdBancoA { get; set; }
    public int IdBancoB { get; set; }
    public int? IdDepositoEgreso { get; set; }
    public int? IdDepositoIngreso { get; set; }
    public int? IdPolizaDiario { get; set; }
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
/// Legacy entity for border crossing / transfer deadhead movements (e_MovimientoTransferFalso).
/// Corresponds to legacy screen abcmovimientoenfalso.aspx.
/// </summary>
public class BorderCrossingDeadheadMovementRecord
{
    public int Id { get; set; }
    public int IdMovimientoTransfer { get; set; }
    public int? IdViaje { get; set; }
    public int? IdTracto { get; set; }
    public int? IdOperador { get; set; }
    public bool EsFalso { get; set; } = true;
    public DateTime FechaMovimientoEnFalso { get; set; } = DateTime.UtcNow;
    public string UserMovimientoEnFalso { get; set; } = "SYSTEM";
    public string? Motivo { get; set; }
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
/// Legacy entity for yard tractor/trailer movements (e_MovimientoPatio).
/// Corresponds to legacy screen abcMovimientoPatio.aspx.
/// </summary>
public class YardMovementRecord
{
    public int Id { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public DateTime FechaMovimiento { get; set; }
    public string? HoraMovimiento { get; set; }
    public string? MinutosMovimiento { get; set; }
    public int IdTracto { get; set; }
    public int? IdOperador { get; set; }
    public string? NombreOperador { get; set; }
    public int? IdRemolque { get; set; }
    public string? Linea { get; set; }
    public string TipoCarga { get; set; } = "CARGADA";
    public int IdOrigen { get; set; }
    public int IdDestino { get; set; }
    public int? IdPedido { get; set; }
    public int? IdCliente { get; set; }
    public bool EsMovimientoEnFalso { get; set; }
    public DateTime? FechaMovimientoEnFalso { get; set; }
    public string? UserMovimientoEnFalso { get; set; }
    public string? Observaciones { get; set; }
    public int? IdSolicitudServicio { get; set; }
    public string EstatusMovimiento { get; set; } = "ACTIVO";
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
/// Legacy entity for petty cash movements (e_MovimientosCajaChica).
/// Corresponds to legacy screen AbcMovimientosCajaChica.aspx.
/// </summary>
public class PettyCashMovementHeaderRecord
{
    public int Id { get; set; }
    public int IdCajaChica { get; set; }
    public int? IdProveedor { get; set; }
    public int? IdTrabajador { get; set; }
    public string? Folio { get; set; }
    public DateTime Fecha { get; set; }
    public int? IdConcepto { get; set; }
    public string? TipoComprobante { get; set; }
    public string? Observaciones { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Neto { get; set; }
    public int? IdXml { get; set; }
    public int? IdPdf { get; set; }
    public bool ConDepositoATesoreria { get; set; }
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
/// Legacy entity for petty cash movement taxes (e_CajaChica_Movimiento_impuestos).
/// Corresponds to tax breakdown in AbcMovimientosCajaChica.aspx.
/// </summary>
public class PettyCashMovementTaxRecord
{
    public int Id { get; set; }
    public int IdMovimiento { get; set; }
    public string TipoImpuesto { get; set; } = string.Empty;
    public decimal Cargo { get; set; }
    public decimal Porcentaje { get; set; }
    public decimal Importe { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
