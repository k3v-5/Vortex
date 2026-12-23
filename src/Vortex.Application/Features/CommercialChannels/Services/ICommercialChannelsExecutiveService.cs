using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CommercialChannels.Services;

public interface ICommercialChannelsExecutiveService
{
    Task<Result<IReadOnlyList<CommercialSalesChannelDto>>> GetSalesChannelsAsync(CancellationToken cancellationToken = default);
    Task<Result<CommercialSalesChannelDto>> CreateSalesChannelAsync(CreateCommercialSalesChannelRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CommercialReturnReasonDto>>> GetReturnReasonsAsync(CancellationToken cancellationToken = default);
    Task<Result<CommercialReturnReasonDto>> CreateReturnReasonAsync(CreateCommercialReturnReasonRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AccountExecutiveRelationshipDto>>> GetAccountExecutivesAsync(CancellationToken cancellationToken = default);
    Task<Result<AccountExecutiveRelationshipDto>> AssignAccountExecutiveAsync(AssignAccountExecutiveRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ExternalCommissionAgentRecordDto>>> GetCommissionAgentsAsync(CancellationToken cancellationToken = default);
    Task<Result<ExternalCommissionAgentRecordDto>> CreateCommissionAgentAsync(RegisterCommissionAgentRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OperationalRemittanceAuditDto>>> GetRemittancesAsync(CancellationToken cancellationToken = default);
    Task<Result<OperationalRemittanceAuditDto>> CreateRemittanceAsync(CreateRemittanceRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FleetFuelElectronicCardDto>>> GetFuelCardsAsync(CancellationToken cancellationToken = default);
    Task<Result<FleetFuelElectronicCardDto>> AssignFuelCardAsync(AssignFuelCardRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<WeeklyKilometerLogDto>>> GetWeeklyKilometersAsync(CancellationToken cancellationToken = default);
    Task<Result<WeeklyKilometerLogDto>> LogWeeklyKilometersAsync(LogWeeklyKilometersRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<OperatorDailySalesSummaryDto>>> GetOperatorDailySalesAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BusinessUnitPerformanceSummaryDto>>> GetBusinessUnitPerformanceAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TraineeOperatorPayrollPeriodDto>>> GetTraineePayrollPeriodsAsync(CancellationToken cancellationToken = default);
    Task<Result<TraineeOperatorPayrollPeriodDto>> CreateTraineePayrollPeriodAsync(CreateTraineePayrollPeriodRequest request, CancellationToken cancellationToken = default);

    Task<Result<CommercialChannelsKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WeeklyCalendarWeekOptionDto>>> GetWeeklyKilometerWeeksLegacyAsync(int companyId, int? year, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WeeklyKilometerLegacyDto>>> ListWeeklyKilometersLegacyAsync(int companyId, DateTime? startDate, DateTime? endDate, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SaveWeeklyKilometerLegacyResultDto>> SaveWeeklyKilometerLegacyAsync(int companyId, Vortex.Application.Dtos.SaveWeeklyKilometerLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteWeeklyKilometerLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountExecutiveStretchOptionDto>>> GetExecutiveStretchOptionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountExecutiveRelationshipLegacyDto>>> ListExecutiveRelationshipsLegacyAsync(int companyId, string? filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountExecutiveRelationshipLegacyDto>> GetExecutiveRelationshipLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountExecutiveRelationshipLegacyDto>> SaveExecutiveRelationshipLegacyAsync(int companyId, Vortex.Application.Dtos.SaveAccountExecutiveLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteExecutiveRelationshipLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ReturnTypeCatalogLegacyDto>>> ListReturnTypesCatalogLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReturnTypeCatalogLegacyDto>> GetReturnTypeCatalogLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReturnTypeCatalogLegacyDto>> SaveReturnTypeCatalogLegacyAsync(int companyId, Vortex.Application.Dtos.SaveReturnTypeCatalogLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteReturnTypeCatalogLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Sub-lot D-01.195: L1057 brwReporteComisionistas.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CommissionAgentOptionLegacyDto>>> GetCommissionAgentOptionsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CommissionAgentReportResultLegacyDto>> QueryCommissionAgentReportLegacyAsync(int companyId, int? commissionAgentId, string? currency, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateCommissionPayableResultLegacyDto>> GenerateCommissionAgentPayableLegacyAsync(Vortex.Application.Dtos.GenerateCommissionPayableLegacyRequest request, CancellationToken ct = default);
}
