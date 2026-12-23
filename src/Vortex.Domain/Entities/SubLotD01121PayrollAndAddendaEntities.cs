using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de nóminas por empresa para filtros de Lista de Raya acumulada.
/// </summary>
public class PayrollCatalogLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CatalogCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? PeriodTypeId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de cuentas bancarias/pago de nómina (fiscal y no fiscal) por empresa.
/// </summary>
public class PayrollPaymentAccountLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public bool IsFiscalAccount { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro acumulado de Lista de Raya y Lista de Raya Timbrada por período, cuenta y trabajador.
/// </summary>
public class PayrollListaRayaAccumulatedRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? PayrollCatalogId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PeriodNumber { get; set; }
    public int PeriodTypeId { get; set; }
    public DateTime PeriodDate { get; set; } = DateTime.UtcNow;
    public string OperatorName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Status { get; set; } = "TIMBRADO";
    public bool IsFiscal { get; set; } = true;
    public string? FiscalAccountCode { get; set; }
    public string? NonFiscalAccountCode { get; set; }
    public bool IsStamped { get; set; }
    public string? StampUuid { get; set; }
    public decimal BaseSalaryAmount { get; set; }
    public decimal OtherPerceptionsAmount { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPayAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Configuración maestra de addendas habilitadas para carga masiva y su layout Excel.
/// </summary>
public class MassiveAddendaTemplateConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AddendaCode { get; set; } = string.Empty;
    public string AddendaName { get; set; } = string.Empty;
    public string TemplateFileName { get; set; } = string.Empty;
    public string LayoutProcedureName { get; set; } = string.Empty;
    public bool IsInterfactura { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Regla individual por columna del layout de carga masiva de addendas.
/// </summary>
public class MassiveAddendaColumnRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TemplateConfigId { get; set; }
    public string ColumnLetter { get; set; } = string.Empty;
    public string ColumnHeader { get; set; } = string.Empty;
    public string DataTypeRule { get; set; } = "TEXTO";
    public bool IsRequired { get; set; }
    public int ColumnOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public MassiveAddendaTemplateConfig? TemplateConfig { get; set; }
}

/// <summary>
/// Encabezado de bitácora de ejecución de carga masiva de addendas.
/// </summary>
public class MassiveAddendaBatchExecution : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TemplateConfigId { get; set; }
    public int ClientId { get; set; }
    public string ExecutedByUser { get; set; } = "SYSTEM";
    public DateTime ExecutedAtUtc { get; set; } = DateTime.UtcNow;
    public int TotalRows { get; set; }
    public int AppliedRows { get; set; }
    public string Status { get; set; } = "PROCESADO";
    public string ExecutionMessage { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public MassiveAddendaTemplateConfig? TemplateConfig { get; set; }
}

/// <summary>
/// Detalle de factura procesada o pendiente en carga masiva de addendas e Interfactura.
/// </summary>
public class MassiveAddendaBatchLineRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? BatchExecutionId { get; set; }
    public int ClientId { get; set; }
    public int? InvoiceId { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string? LineItemCode { get; set; }
    public string? BusinessUnit { get; set; }
    public string? ContraRecibo { get; set; }
    public string? PurchaseOrder { get; set; }
    public string ValidationStatus { get; set; } = "PENDIENTE";
    public string? ValidationMessage { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public MassiveAddendaBatchExecution? BatchExecution { get; set; }
}
