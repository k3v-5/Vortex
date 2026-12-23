using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy catalog entity for contributor / beneficiary tax operation types
/// (abcTipoOperacionBeneficiairo.aspx -> stp_PrestadoresSeviciosContribuyentes_*).
/// </summary>
public class TaxContributorOperationTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RegimeTypeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRecord { get; set; }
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
/// 1:1 satellite profile for LoanAgreementType holding legacy configuration flags
/// (abcTipoPrestamoConvenio.aspx -> e_TipoPrestamos / Stp_TipoPrestamosInsert_v4).
/// </summary>
public class LoanAgreementTypeLegacyProfile : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LoanAgreementTypeId { get; set; }
    public LoanAgreementType? LoanAgreementType { get; set; }
    public bool HasBreakdown { get; set; }
    public int AuthorizedEmployeeId { get; set; }
    public string AuthorizedEmployeeName { get; set; } = string.Empty;
    public bool GeneratePolicy { get; set; }
    public bool DebtorAccountFlag { get; set; }
    public bool ForTimbrado { get; set; }
    public string? CfdiReportKey { get; set; }
    public bool OperatorAccountingAccountFlag { get; set; }
    public int AccountTypeId { get; set; }
    public bool IsFiscal { get; set; }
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
/// Legacy catalog entity for supplier classification types
/// (abcTipoProveedor.aspx -> stp_TipoProveedor_*).
/// </summary>
public class SupplierTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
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
/// Legacy/canonical SAT CFDI relationship type catalog
/// (AbcTipoRelacion.aspx / usp_Billing_AgregarTipoRelacionSAT_List -> Billing.SatRelationTypes).
/// </summary>
public class SatRelationTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CodigoSat { get; set; } = string.Empty;
    public string DescripcionSat { get; set; } = string.Empty;
    public DateTime? FechaInicioVigencia { get; set; }
    public DateTime? FechaFinVigencia { get; set; }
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
/// Legacy catalog entity for document attachment types
/// (abcTiposAdjuntos.aspx -> e_TipoAdjuntos).
/// </summary>
public class DocumentAttachmentTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public int CatalogId { get; set; }
    public int? GroupId { get; set; }
    public int DaysLimit { get; set; }
    public int DisplayOrder { get; set; }
    public bool ShowInDispatch { get; set; }
    public bool ShowInOperations { get; set; }
    public string? Comments { get; set; }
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
/// Per-company validation or warning rule link for document attachment types
/// (abcTiposAdjuntos.aspx -> stp_ReglaValidacionTipoDocumentos_Guarda, stp_ReglaAdvertenciasTipoDocumentos_Guarda).
/// </summary>
public class DocumentAttachmentValidationRuleLink : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DocumentAttachmentTypeId { get; set; }
    public int ValidationRuleId { get; set; }
    public string RuleKind { get; set; } = "VALIDATION";
    public bool IsEnabled { get; set; }
    public string ParameterDataType { get; set; } = "STRING";
    public string ParameterValue { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Legacy catalog entity for petty cash / yard / transfer movement types
/// (abcTiposDeMovimiento.aspx -> e_TipoMovimientoCaja).
/// </summary>
public class PettyCashMovementTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DefaultAmount { get; set; }
    public string DefaultCurrency { get; set; } = "PESOS";
    public bool HideInLists { get; set; }
    public bool ShowInYardMovement { get; set; }
    public bool ShowInTransferMovement { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
