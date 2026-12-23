using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IFiscalAuditService
{

    Task<Result<SatDownloadRequestDto>> CreateDownloadRequestAsync(CreateSatDownloadRequestCommand command, CancellationToken ct = default);
    Task<Result<List<SatDownloadRequestDto>>> GetDownloadRequestsAsync(int companyId, CancellationToken ct = default);

    Task<Result<int>> ImportMetadataPackageAsync(ImportMetadataPackageCommand command, CancellationToken ct = default);
    Task<Result<List<SatMetadataRecordDto>>> GetMetadataRecordsAsync(int companyId, int? year, int? month, string? rfc, string? satStatus, CancellationToken ct = default);

    Task<Result<FiscalReconciliationDto>> ProcessReconciliationAsync(RunFiscalReconciliationCommand command, CancellationToken ct = default);
    Task<Result<FiscalReconciliationDto>> GetReconciliationByIdAsync(int id, CancellationToken ct = default);
    Task<Result<List<FiscalReconciliationDto>>> GetReconciliationsAsync(int companyId, CancellationToken ct = default);
    Task<Result<FiscalReconciliationDto>> EvaluateReconciliationWithPolicyAsync(int id, CancellationToken ct = default);

    Task<Result<SatBlacklistRecordDto>> CreateBlacklistRecordAsync(RegisterBlacklistRecordCommand command, CancellationToken ct = default);
    Task<Result<List<SatBlacklistRecordDto>>> GetBlacklistRecordsAsync(string? rfc, string? listType, string? taxpayerSituation, CancellationToken ct = default);
    Task<Result<SatBlacklistRecordDto?>> CheckBlacklistByRfcAsync(string rfc, CancellationToken ct = default);

    Task<Result<FiscalRiskAssessmentDto>> AuditVendorRiskAsync(AuditVendorRequestDto request, CancellationToken ct = default);
}
