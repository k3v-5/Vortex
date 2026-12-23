using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwEDISRecibidos.aspx (L824) - Pedidos EDI externos recibidos con autorización/rechazo y convenio.
/// </summary>
public class ExternalEdiOrderLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EdiReference { get; set; } = string.Empty;
    public int? ExternalPickupId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "PENDIENTE";
    public bool RequiresAgreementLink { get; set; }
    public int? LinkedClientId { get; set; }
    public int? LinkedAgreementId { get; set; }
    public string? RateCategoryName { get; set; }
    public string? RejectionReason { get; set; }
    public string? MerchandiseSummary { get; set; }
    public string? StopsSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwEdoCtaCajaChica.aspx (L825) - Movimientos y cálculo de saldo corrido de estado de cuenta de caja chica.
/// </summary>
public class PettyCashStatementMovementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PettyCashBoxId { get; set; }
    public string PettyCashBoxName { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string MovementStatus { get; set; } = "APLICADO";
    public string Concept { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public decimal ChargeAmount { get; set; }
    public decimal CreditAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwejecutivoscrm.aspx (L826) - Catálogo de ejecutivos CRM.
/// </summary>
public class CrmExecutiveDirectoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ExecutiveName { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwejecutivoscrm.aspx (L826) - Empresas CRM asignadas a ejecutivos (candado de integridad al eliminar).
/// </summary>
public class CrmExecutiveCompanyLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CrmExecutiveId { get; set; }
    public string CommercialName { get; set; } = string.Empty;
    public string TaxRfc { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwEliminaGastosSinDeposito.aspx (L827) - Gastos comprobados sin anticipo depositado para depuración.
/// </summary>
public class UnlinkedAuditedTravelExpenseRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ExpenseFolio { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string ExpenseConcept { get; set; } = string.Empty;
    public decimal AuditedAmount { get; set; }
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public bool HasLinkedDeposit { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwEliminaPedidosMasivamente.aspx (L828) - Pedidos pendientes elegibles para baja masiva.
/// </summary>
public class PendingFreightOrderMassDeleteRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public int AgreementId { get; set; }
    public string AgreementName { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
    public string OrderStatus { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwempresas.aspx (L829) - Expediente fiscal multiempresa, CSD y series de facturación / Carta Porte.
/// </summary>
public class CompanyFiscalProfileLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LegalBusinessName { get; set; } = string.Empty;
    public string TaxRfc { get; set; } = string.Empty;
    public string FiscalRegimeCode { get; set; } = string.Empty;
    public string CsdCertificateNumber { get; set; } = string.Empty;
    public DateTime CsdValidUntilUtc { get; set; } = DateTime.UtcNow;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string CartaPorteSeries { get; set; } = string.Empty;
    public string ProfileStatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
