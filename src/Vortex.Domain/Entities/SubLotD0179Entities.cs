using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Parametros y factores calculados de reparto PTU por periodo y empresa.
/// Cubre stp_InformacionPTU_Select en abcNominaReciboPtu.aspx.
/// </summary>
public class PayrollPtuPeriodSummaryRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int IdPeriodo { get; set; }
    public int FiscalYear { get; set; }
    public decimal RentaNetaPtu { get; set; }
    public decimal PorcentajeParticipacionPtu { get; set; } = 10m;
    public decimal MontoParticipacion { get; set; }
    public decimal TotalRemuneracionPagada { get; set; }
    public decimal TotalDiasTrabajados { get; set; }
    public decimal FactorIngresos { get; set; }
    public decimal FactorDias { get; set; }
    public bool IsAutorizado { get; set; }
    public string Observaciones { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Insumo operativo de bitacoras de viaje por operador y periodo para integracion de recibos.
/// Cubre stp_NominaReciboOperadorBitacoras_Guarda_v1 en abcNominaReciboOpeBitacora.aspx.
/// </summary>
public class PayrollOperativeLogbookSourceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int IdPeriodo { get; set; }
    public string NoNomina { get; set; } = string.Empty;
    public int IdTrabajador { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public string TrabajadorRfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string Contrato { get; set; } = string.Empty;
    public int IdNomina { get; set; }
    public int IdCategoria { get; set; }
    public int IdBase { get; set; }
    public string LogbookFolio { get; set; } = string.Empty;
    public int TotalViajes { get; set; }
    public decimal KilometrosRecorridos { get; set; }
    public decimal SueldoBaseImporte { get; set; }
    public decimal ComisionViajeImporte { get; set; }
    public decimal BonosBitacoraImporte { get; set; }
    public decimal DeduccionIsrImporte { get; set; }
    public bool IsIntegrated { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Insumo de liquidaciones operativas por operador y periodo para integracion de recibos.
/// Cubre stp_NominaReciboOperador_IntegraLiquidacion_Guarda_v1 en abcNominaReciboOpeLiq.aspx.
/// </summary>
public class PayrollOperativeLiquidationSourceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int IdPeriodo { get; set; }
    public string NoNomina { get; set; } = string.Empty;
    public int IdTrabajador { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public string TrabajadorRfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string Contrato { get; set; } = string.Empty;
    public int IdNomina { get; set; }
    public int IdCategoria { get; set; }
    public int IdBase { get; set; }
    public string LiquidationFolio { get; set; } = string.Empty;
    public decimal FleteBrutoImporte { get; set; }
    public decimal ComisionOperadorImporte { get; set; }
    public decimal GastosComprobadosImporte { get; set; }
    public decimal AnticiposDeduccionImporte { get; set; }
    public decimal DeduccionIsrImporte { get; set; }
    public bool IsIntegrated { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
