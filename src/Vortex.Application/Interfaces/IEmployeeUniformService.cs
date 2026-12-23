using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IEmployeeUniformService
{

    Task<Result<IReadOnlyList<UniformPpeItemDto>>> GetCatalogItemsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformPpeItemDto>> GetCatalogItemByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformPpeItemDto>> CreateCatalogItemAsync(CreateUniformPpeItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<UniformPpeItemDto>> UpdateCatalogItemAsync(UpdateUniformPpeItemRequest request, int companyId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCatalogItemAsync(int id, int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmployeeUniformProfileDto>>> GetEmployeeProfilesAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeUniformProfileDto>> GetEmployeeProfileByEmployeeIdAsync(int employeeId, int companyId, CancellationToken cancellationToken = default);
    Task<Result<EmployeeUniformProfileDto>> UpdateEmployeeProfileAsync(SaveEmployeeUniformProfileRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<UniformIssuanceOrderDto>>> GetIssuanceOrdersAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformIssuanceOrderDto>> GetIssuanceOrderByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformIssuanceOrderDto>> CreateIssuanceOrderAsync(CreateUniformIssuanceOrderRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<UniformReturnRecordDto>>> GetReturnRecordsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformReturnRecordDto>> CreateReturnRecordAsync(CreateUniformReturnRecordRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<UniformInventoryItemDto>>> GetYardInventoryAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<UniformPayrollChargeReportDto>>> GetPayrollChargesReportAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<UniformMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<UniformIssuanceLegacyDto>> SaveUniformIssuanceLegacyAsync(SaveUniformIssuanceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUniformIssuanceLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<UniformIssuanceLegacyDto>> GetUniformIssuanceByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);

    Task<Result<UniformSizePolicySummaryDto>> GetUniformSizeConfigCatalogLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<UniformSizeConfigurationItemDto>> SaveUniformSizeConfigCatalogLegacyAsync(SaveUniformSizeConfigurationRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteUniformSizeConfigCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<EmployeeUniformProfileDto>> SaveUniformProfileConfigLegacyAsync(SaveEmployeeUniformProfileRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteUniformProfileConfigLegacyAsync(int companyId, int employeeId, string user, CancellationToken ct = default);

    // Sub-lot D-01.156: L821 brwdotacionesoperadores.aspx
    Task<Result<OperatorUniformEndowmentSummaryLegacyDto>> QueryOperatorUniformEndowmentsLegacyAsync(int companyId, string? operatorEmployeeNumber = null, string? operatorName = null, string? status = null, CancellationToken ct = default);
    Task<Result<OperatorUniformEndowmentLegacyDto>> UpsertOperatorUniformEndowmentLegacyAsync(UpsertOperatorUniformEndowmentLegacyRequest request, CancellationToken ct = default);
}
