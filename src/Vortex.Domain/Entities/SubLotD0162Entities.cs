using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión 1:1 sobre TelecomBusinessLine para paridad con abcLineasDeNegocio.aspx.cs
/// (stp_List_Propietarios, stp_GuardaActualizaLineasNegocio_v1, stp_EliminaLineasNegocio_v1).
/// </summary>
public class BusinessLineLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TelecomBusinessLineId { get; set; }
    public TelecomBusinessLine? TelecomBusinessLine { get; set; }

    public int OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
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
/// Extensión 1:1 sobre CargoLasherConceptCatalog para paridad con abcLiquidacionAmarradores.aspx.cs
/// (stp_AmarradoresLiquidacion_Select, stp_AmarradoresLiquidacion_Insert, stp_AmarradoresLiquidacion_Delete).
/// Preserva la cuenta contable alfanumérica relacionada (VarChar 50), su descripción y bandera GASTOEXT.
/// </summary>
public class CargoLasherConceptLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CargoLasherConceptCatalogId { get; set; }
    public CargoLasherConceptCatalog? CargoLasherConceptCatalog { get; set; }

    public string RelatedAccountCode { get; set; } = string.Empty;
    public string RelatedAccountName { get; set; } = string.Empty;
    public bool IsExternalExpense { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
