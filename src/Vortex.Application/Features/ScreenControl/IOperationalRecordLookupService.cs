using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenControl;

public sealed record OperationalRecordLookupRequest(
    string Domain,
    string? SearchTerm = null,
    string? StatusFilter = null,
    int MaxRows = 10);

public sealed record OperationalRecordItemDto(
    string Domain,
    string Identifier,
    string PrimaryLabel,
    string Status,
    IReadOnlyDictionary<string, string?> Fields);

public sealed record OperationalRecordLookupResultDto(
    string Domain,
    string ScreenKey,
    string CallerSensitivityLevel,
    int TotalReturned,
    int RedactionCount,
    IReadOnlyList<OperationalRecordItemDto> Records);

/// <summary>
/// Read-only operational record lookup service enforcing tenant isolation, RBAC screen/node permissions,
/// field-level sensitivity masking, PII redaction, and quota/audit logging.
/// </summary>
public interface IOperationalRecordLookupService
{
    Task<Result<OperationalRecordLookupResultDto>> QueryRecordsAsync(
        int userId,
        int companyId,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        OperationalRecordLookupRequest request,
        CancellationToken ct = default,
        bool recordAuditAndQuota = true);
}
