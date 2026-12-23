using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.DriverTravelExpenses.Services;

public interface IDriverTravelExpenseService
{
    Task<DriverTravelAdvanceDto> CreateAdvanceAsync(CreateDriverAdvancePayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDto> AuthorizeAdvanceAsync(int advanceId, AuthorizeDriverAdvancePayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDto> DisburseAdvanceAsync(int advanceId, DisburseDriverAdvancePayload payload, int companyId, CancellationToken ct = default);
    Task<TravelExpenseProofDto> RegisterExpenseProofAsync(int advanceId, RegisterExpenseProofPayload payload, int companyId, CancellationToken ct = default);
    Task<TravelExpenseProofDto> AuditExpenseProofAsync(int proofId, AuditExpenseProofPayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDto> LiquidateAdvanceAsync(int advanceId, LiquidateAdvancePayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDto> CancelAdvanceAsync(int advanceId, CancelAdvancePayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDto> ConsolidateAdvancesAsync(ConsolidateAdvancesPayload payload, int companyId, CancellationToken ct = default);
    Task<PartnerExpenseDeductionDto> CreatePartnerDeductionAsync(int advanceId, CreatePartnerDeductionPayload payload, int companyId, CancellationToken ct = default);
    Task<DriverTravelAdvanceDetailDto?> GetAdvanceDetailAsync(int advanceId, int companyId, CancellationToken ct = default);
    Task<List<DriverTravelAdvanceDto>> GetAdvancesAsync(string? status, int? operatorId, int companyId, CancellationToken ct = default);
    Task<List<TravelExpenseProofDto>> GetPendingExpenseProofsAsync(int companyId, CancellationToken ct = default);
    Task<DriverTravelExpenseSummaryDto> GetSummaryAsync(int companyId, CancellationToken ct = default);
    Task<List<DriverTravelExpenseLookupItem>> GetLookupsAsync(string catalogType, int companyId, CancellationToken ct = default);

    Task<TeamAdvanceSplitDetailDto> GetTeamAdvanceSplitDetailsAsync(int conceptId, int operator1Id, int? operator2Id, string? tripLogIds, int companyId, CancellationToken ct = default);
    Task<SplitTeamAdvanceResultDto> SplitTeamAdvanceAsync(SplitTeamAdvancePayload payload, int companyId, CancellationToken ct = default);

    Task<ExpenseProofLegacyResultDto> SaveExpenseProofLegacyAsync(SaveExpenseProofLegacyRequest request, int companyId, CancellationToken ct = default);
    Task<string> DeleteExpenseProofLegacyAsync(int proofId, bool isWithoutTrip, string? user, int companyId, CancellationToken ct = default);
    Task<string> UnlinkCfdiFromExpenseProofAsync(int proofId, string? user, int companyId, CancellationToken ct = default);
    Task<(bool Success, string Message, ExpenseProofTaxLineDto? TaxLine)> AddExpenseProofTaxLineAsync(AddExpenseProofTaxRequest request, int companyId, CancellationToken ct = default);
    Task<(bool Success, string Message)> DeleteExpenseProofTaxLineAsync(int taxLineId, string? user, int companyId, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.ExpenseConceptCapCatalogDto>>> GetExpenseConceptCapsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ExpenseConceptCapCatalogDto>> SaveExpenseConceptCapLegacyAsync(Vortex.Application.Dtos.SaveExpenseConceptCapCatalogRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.TravelExpenseComplementsSummaryDto>> GetTravelExpenseComplementsLegacyAsync(int companyId, int? operatorId = null, int? assignmentOrderId = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.TravelExpenseComplementLegacyDto>> SaveTravelExpenseComplementLegacyAsync(Vortex.Application.Dtos.SaveTravelExpenseComplementLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> CancelTravelExpenseComplementLegacyAsync(int proofId, int companyId, string user = "SYSTEM", CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.TravelExpenseComplementLegacyDto>> SetTravelExpenseComplementStatusLegacyAsync(int proofId, int companyId, string newStatus, decimal? paidAmountMxn = null, string user = "SYSTEM", CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.TravelAllowanceRateScheduleDto>> SaveTravelAllowanceRateScheduleLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTravelAllowanceRateScheduleRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.TravelAllowanceRateScheduleDto>>> ListTravelAllowanceRateSchedulesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.RecalculatedViaticoBalanceResultDto>> RecalculateViaticoRequestedBalanceLegacyAsync(int companyId, Vortex.Application.Dtos.RecalculateViaticoBalanceRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.GenerateReimbursementOrViaticoResultDto>> GenerateReimbursementOrViaticoRequestV3LegacyAsync(int companyId, Vortex.Application.Dtos.GenerateReimbursementOrViaticoRequestV3 request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.PendingViaticoForUnionDto>>> ListPendingViaticosForUnionLegacyAsync(int companyId, int? employeeId = null, string? filter = null, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.JoinedViaticoUnionItemDto>>> ListJoinedViaticoUnionLinksLegacyAsync(int companyId, int masterAdvanceId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.ViaticosUnionResultDto>> SaveViaticosUnionLegacyAsync(int companyId, Vortex.Application.Dtos.SaveViaticosUnionRequest request, string user, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.WorkerTravelExpensePolicyDto>>> ListWorkerExpensePoliciesLegacyAsync(int companyId, string? filter = null, bool onlyEligible = false, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkerTravelExpensePolicyDto>> GetWorkerExpensePolicyByEmployeeLegacyAsync(int companyId, int employeeId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.WorkerTravelExpensePolicyDto>> SaveWorkerExpensePolicyLegacyAsync(int companyId, Vortex.Application.Dtos.SaveWorkerTravelExpensePolicyRequest request, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteWorkerExpensePolicyLegacyAsync(int companyId, int policyId, string user, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> AttachCompanionToAdvanceLegacyAsync(Vortex.Application.Dtos.AttachWorkerCompanionRequest request, string user, CancellationToken ct = default);
}
