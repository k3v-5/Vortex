using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de sub-líneas de negocio asociadas a una línea y propietario
/// (<c>abcSubLineasDeNegocio.aspx</c>, tabla <c>e_SubLineasNegocio</c>).
/// </summary>
public class BusinessSubLineLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TelecomBusinessLineId { get; set; }
    public TelecomBusinessLine? TelecomBusinessLine { get; set; }
    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string BusinessLineName { get; set; } = string.Empty;
    public string SubLineName { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public string SystemComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Extensión 1:1 de domicilio fiscal y país normalizado para <see cref="BeneficiaryBranch"/>
/// (<c>abcSucursalesBeneficiario.aspx</c>, <c>stp_BeneficiarioSucursal_Guarda</c>).
/// </summary>
public class BeneficiaryBranchLegacyProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BeneficiaryBranchId { get; set; }
    public BeneficiaryBranch? BeneficiaryBranch { get; set; }
    public string TaxId { get; set; } = string.Empty;
    public string Country { get; set; } = "MEXICO";
    public string Municipality { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string ExternalNumber { get; set; } = string.Empty;
    public string? InternalNumber { get; set; }
    public string PostalCode { get; set; } = string.Empty;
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
/// Asignación de cuentas contables por sucursal de beneficiario, tipo de operación y moneda
/// (<c>e_BeneficiarioSucursal_CuentaContable</c>, <c>stp_BeneficiarioSucursal_CtaContable_Guarda</c>).
/// </summary>
public class BeneficiaryBranchAccountingAccount : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BeneficiaryBranchId { get; set; }
    public BeneficiaryBranch? BeneficiaryBranch { get; set; }
    public int AccountingAccountId { get; set; }
    public AccountingAccount? AccountingAccount { get; set; }
    public int AccountTypeId { get; set; }
    public string AccountTypeName { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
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
/// Registro temporal por token para captura previa de números de serie al surtir requisición
/// (<c>tmp_RequisicionDetalleMarcaSurtir</c>, <c>stp_TemporalSalidaAlmacen_Insert</c>).
/// </summary>
public class RequisitionFulfillmentStagingRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public int RequisitionItemId { get; set; }
    public long WarehouseId { get; set; }
    public string StagingToken { get; set; } = string.Empty;
    public decimal QuantityToDispatch { get; set; }
    public bool RequiresSerialCapture { get; set; }
    public string SerialNumbersCsv { get; set; } = string.Empty;
    public bool IsConsumed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Histórico de salidas de almacén ejecutadas desde el surtido de requisiciones
/// (<c>abcSurtirRequisicion.aspx</c>, <c>stp_Producto_Surtir_Articulos_Insert_v9</c>).
/// </summary>
public class RequisitionFulfillmentDispatchRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public int RequisitionItemId { get; set; }
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int SupplyItemId { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
    public decimal QuantityDispatched { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string SerialNumbersCsv { get; set; } = string.Empty;
    public string DispatchedBy { get; set; } = string.Empty;
    public DateTime DispatchedAtUtc { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "SURTIDO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
