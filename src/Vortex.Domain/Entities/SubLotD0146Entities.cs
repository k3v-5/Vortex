using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo canónico de documentos de viaje requeridos para la operación de flota y despacho (e_DocumentosViaje).
/// Paridad 1:1 con abcDocumentosViaje.aspx y stp_DocumentosViaje_Guarda / stp_DocumentosViaje_Select / stp_DocumentosViaje_Elimina.
/// </summary>
public class TripDocumentCatalogItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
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
/// Unidades sin motor de arrastre: Dollys y Remolques (e_DollyRemolque).
/// Paridad 1:1 con abcDollyRemolque.aspx y stp_DollyRemolque_Guarda / stp_DollyRemolque_seleccionar / stp_dollyremolque_eliminar.
/// </summary>
public class UnpoweredTrailerDollyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string NoEconomico { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public int NoSerie { get; set; }
    public string AnioModelo { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string NoEjes { get; set; } = string.Empty;
    public string Rodado1 { get; set; } = string.Empty;
    public string Rodado2 { get; set; } = string.Empty;
    public int NoLLantas { get; set; }
    public string Placas { get; set; } = string.Empty;
    public string NoFactura { get; set; } = string.Empty;
    public decimal ValorFactura { get; set; }
    public string PedimentoImportacion { get; set; } = string.Empty;
    public string SuspensionEje1 { get; set; } = string.Empty;
    public string SuspensionEje2 { get; set; } = string.Empty;
    public int Subtipo { get; set; }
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
/// Categorías de egresos presupuestales para proyección de flujo de efectivo (e_EgresosFlujoEfectivo).
/// Paridad 1:1 con abcEgresosFlujoEfectivo.aspx y stp_EgresosFlujoEfectivo_Guarda / stp_EgresosFlujoEfectivo_Select / stp_EgresosFlujoEfectivo_Elimina.
/// </summary>
public class CashFlowDisbursementCategoryRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
