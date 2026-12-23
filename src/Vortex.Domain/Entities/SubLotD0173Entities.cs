using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for preventive maintenance tasks catalog (e_Mtto_Tarea_Preventivo).
/// Corresponds to legacy screen abcMttoTareaPreventivo.aspx.
/// </summary>
public class WorkshopPreventiveTaskLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public int PrimerServicioKm { get; set; }
    public int PrimerServicioHs { get; set; }
    public int CadaKm { get; set; }
    public int CadaHs { get; set; }
    public int AvisoKm1 { get; set; }
    public int AvisoHs1 { get; set; }
    public int AvisoKm2 { get; set; }
    public int AvisoHs2 { get; set; }
    public bool EsPreventivo { get; set; } = true;
    public bool ReportePreventivos { get; set; }
    public int IdMttoSistema { get; set; }
    public int IdMttoAccion { get; set; }
    public string? Codigo { get; set; }
    public int IdClasificacionPreventivo { get; set; }
    public string TipoUnidadMedida { get; set; } = "KM";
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
/// Legacy entity for preventive maintenance task action details (e_Mtto_TareasAccionesDetalle).
/// Corresponds to legacy screen abcMttoTareaPreventivo.aspx.
/// </summary>
public class WorkshopPreventiveTaskActionDetailLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdMttoTarea { get; set; }
    public int IdMttoSistema { get; set; }
    public int IdMttoAccion { get; set; }
    public string? Observaciones { get; set; }
    public decimal HorasManoObra { get; set; }
    public decimal HorasTotales { get; set; }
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
/// Legacy entity for year-end bonus (Aguinaldo) treasury deposits (fiscal and non-fiscal).
/// Corresponds to legacy screens abcNominaAguinaldoTesoreriaFiscal.aspx and abcNominaAguinaldoTesoreriaNoFiscal.aspx.
/// </summary>
public class PayrollAguinaldoTreasuryDepositLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdRecibo { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public int IdBanco { get; set; }
    public string BancoNombre { get; set; } = string.Empty;
    public int IdCuentaRetiro { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public int NoNomina { get; set; }
    public decimal ImporteNeto { get; set; }
    public DateTime FechaAplicacion { get; set; }
    public string? ConsecutivoBajio { get; set; }
    public string? Referencia { get; set; }
    public int? IdPoliza { get; set; }
    public bool EsFiniquito { get; set; }
    public bool EsTimbrado { get; set; }
    public bool EsFiscal { get; set; }
    public string Estatus { get; set; } = "PENDIENTE";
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
/// Legacy entity for treasury bank layout history archive (e_HistoricoLayout_Tesoreria).
/// Corresponds to stp_HistoricoLayout_Guarda_V1.
/// </summary>
public class PayrollTreasuryLayoutHistoryLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdDeposito { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public string ContenidoLayout { get; set; } = string.Empty;
    public string TipoTesoreria { get; set; } = "AGUINALDO";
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
/// Legacy entity for payroll position categories catalog (e_Nomina_Categorias).
/// Corresponds to legacy screen abcNominaBono.aspx.
/// </summary>
public class PayrollCategoryCatalogLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdNominaAsociada { get; set; }
    public decimal Sdi { get; set; }
    public decimal SueldoSemanal { get; set; }
    public decimal SueldoMensual { get; set; }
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
/// Legacy entity for payroll position category bonuses (e_Nomina_BonosPuestoCategoria).
/// Corresponds to legacy screen abcNominaBono.aspx.
/// </summary>
public class PayrollCategoryBonusLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdCategoria { get; set; }
    public int IdConceptoPercepcion { get; set; }
    public string ConceptoNombre { get; set; } = string.Empty;
    public decimal Importe { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
