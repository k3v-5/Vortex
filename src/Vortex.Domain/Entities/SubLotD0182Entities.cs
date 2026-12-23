using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// abcNominaUMA.aspx (L376) - Catálogo histórico de valor diario de la UMA.
/// </summary>
public class PayrollUmaLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime FechaInicio { get; set; }
    public decimal Valor { get; set; }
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
/// abcNominaUMIInfonavit.aspx (L377) - Catálogo histórico de valor diario de la UMI Infonavit.
/// </summary>
public class PayrollUmiInfonavitLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime FechaInicio { get; set; }
    public decimal Valor { get; set; }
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
/// abcNominaTipoPeriodo.aspx (L375) - Catálogo de tipos de periodo de nómina.
/// </summary>
public class PayrollPeriodTypeCatalogLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaEjercicio { get; set; }
    public int Diasperiodo { get; set; }
    public int Diaspago { get; set; }
    public int PeriodoDeTrabajo { get; set; }
    public int Proporciondelos7Dias { get; set; }
    public int DiaDePago { get; set; }
    public int IdNominaPeriodicidadDePago { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
