namespace Vortex.Domain.Entities;

public class SystemCutover
{
    public int Id { get; set; }
    public int CompanyId { get; set; } 
    public string Status { get; set; } = "DUAL_RUN_YARP_ACTIVE"; 
    public bool IsCutoverComplete { get; set; }
    public bool IsYarpDecommissioned { get; set; }
    public bool IsLegacyMonolithShutdown { get; set; }
    public DateTime? CutoverExecutedAtUtc { get; set; }
    public string? ExecutedBy { get; set; }
    public string? Notes { get; set; }

    public int MigratedScreensCount { get; set; } = 36;
    public int DecomposedGodTablesCount { get; set; } = 6;
    public int NormalizedColumnsCount { get; set; } = 1290;
    public string ActiveArchitecture { get; set; } = "Clean Architecture .NET 10 + React 18 SPA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public SystemCutover() { }

    public SystemCutover(int companyId, string createdBy)
    {
        CompanyId = companyId;
        CreatedBy = createdBy;
        CreatedAtUtc = DateTime.UtcNow;
        Status = "DUAL_RUN_YARP_ACTIVE";
        IsCutoverComplete = false;
        IsYarpDecommissioned = false;
        IsLegacyMonolithShutdown = false;
    }

    public void ExecuteCutover(string executedBy, string notes)
    {
        IsCutoverComplete = true;
        IsYarpDecommissioned = true;
        IsLegacyMonolithShutdown = true;
        Status = "STANDALONE_MODERN_ACTIVE";
        CutoverExecutedAtUtc = DateTime.UtcNow;
        ExecutedBy = executedBy;
        Notes = notes;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = executedBy;
    }

    public void RollbackToDualRun(string executedBy, string reason)
    {
        IsCutoverComplete = false;
        IsYarpDecommissioned = false;
        IsLegacyMonolithShutdown = false;
        Status = "ROLLBACK_LEGACY";
        Notes = $"Rollback ejecutado: {reason}";
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = executedBy;
    }
}
