using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Perfil satélite 1:1 de parámetros operativos y fiscales de empresa (<c>abcParametroEmpresa.aspx</c>).
/// Mantiene separadas las configuraciones extendidas para evitar crecimiento monolítico en <c>Company</c>.
/// </summary>
public class CompanyOperationalParameterProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LegalRepresentative { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public string BackupEmail { get; set; } = string.Empty;
    public string Slogan { get; set; } = string.Empty;
    public string SettlementPolicyNote { get; set; } = string.Empty;
    public bool EnableNotifications { get; set; }
    public string NotificationContact1 { get; set; } = string.Empty;
    public string NotificationContact2 { get; set; } = string.Empty;
    public string NotificationContact3 { get; set; } = string.Empty;
    public bool StampOnePesoMode { get; set; }
    public decimal TaxPercentage { get; set; } = 16m;
    public string SettlementLogoPath { get; set; } = string.Empty;
    public string InternalAccountCode { get; set; } = string.Empty;
    public string InvoiceLogoPath { get; set; } = string.Empty;
    public string InvoiceLogo2Path { get; set; } = string.Empty;
    public string InvoiceLogo3Path { get; set; } = string.Empty;
    public bool IsSuspended { get; set; }
    public bool AllowMultiBranchBilling { get; set; }
    public string DefaultCurrency { get; set; } = "MXN";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Directorio normalizado 1:N de contactos departamentales de empresa (LEGAL, COBRO, VENTA, TECNICO).
/// </summary>
public class CompanyDepartmentContactRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ContactRole { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email1 { get; set; } = string.Empty;
    public string Email2 { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string Nextel { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
