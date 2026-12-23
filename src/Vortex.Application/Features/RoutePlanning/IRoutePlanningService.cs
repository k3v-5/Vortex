using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.RoutePlanning;

public interface IRoutePlanningService
{

    Task<Result<List<MasterRouteDto>>> GetAllRoutesAsync(CancellationToken ct = default);
    Task<Result<MasterRouteDto>> GetRouteByIdAsync(int id, CancellationToken ct = default);
    Task<Result<MasterRouteDto>> CreateRouteAsync(CreateMasterRouteCommand command, CancellationToken ct = default);
    Task<Result<MasterRouteDto>> UpdateRouteAsync(UpdateMasterRouteCommand command, CancellationToken ct = default);
    Task<Result<MasterRouteDto>> ApproveRouteAsync(ApproveRouteCommand command, CancellationToken ct = default);

    Task<Result<List<RouteLegDto>>> GetAllLegsAsync(CancellationToken ct = default);
    Task<Result<RouteLegDto>> GetLegByIdAsync(int id, CancellationToken ct = default);
    Task<Result<RouteLegDto>> CreateLegAsync(CreateRouteLegCommand command, CancellationToken ct = default);
    Task<Result<RouteLegDto>> UpdateLegAsync(UpdateRouteLegCommand command, CancellationToken ct = default);

    Task<Result<List<RouteLegSequenceDto>>> GetRouteLegsSequenceAsync(int masterRouteId, CancellationToken ct = default);
    Task<Result<List<RouteLegSequenceDto>>> ConfigureRouteLegsSequenceAsync(ConfigureRouteLegsSequenceCommand command, CancellationToken ct = default);

    Task<Result<List<ClientCommercialRouteDto>>> GetClientCommercialRoutesAsync(int? customerId = null, CancellationToken ct = default);
    Task<Result<ClientCommercialRouteDto>> CreateClientCommercialRouteAsync(CreateClientCommercialRouteCommand command, CancellationToken ct = default);
    Task<Result<ClientCommercialRouteDto>> UpdateClientCommercialRouteAsync(UpdateClientCommercialRouteCommand command, CancellationToken ct = default);

    Task<Result<RouteOperationalParameterDto>> GetRouteParametersAsync(int masterRouteId, CancellationToken ct = default);
    Task<Result<RouteOperationalParameterDto>> UpdateRouteParametersAsync(SaveRouteOperationalParametersCommand command, CancellationToken ct = default);

    Task<Result<List<RouteLegExecutionLogDto>>> GetLegExecutionLogsAsync(int? tripAssignmentId = null, CancellationToken ct = default);
    Task<Result<RouteLegExecutionLogDto>> CreateLegExecutionAsync(RecordRouteLegExecutionCommand command, CancellationToken ct = default);

    Task<Result<RoutePlanningKpisDto>> GetKpisAsync(CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CompanyRouteParameterLegacyDto>>> ListCompanyRouteParametersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanyRouteParameterLegacyDto>> GetCompanyRouteParameterByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.CompanyRouteParameterLegacyDto Data)>> SaveCompanyRouteParameterLegacyAsync(Vortex.Application.Dtos.SaveCompanyRouteParameterLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanyRouteParameterLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SpecialRouteBaseOptionLegacyDto>>> ListMasterRouteBasesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MasterRouteLegacyDto>> GetMasterRouteLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MasterRouteSaveLegacyResultDto>> SaveMasterRouteLegacyAsync(int companyId, Vortex.Application.Dtos.SaveMasterRouteLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMasterRouteLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<string>> AddMasterRouteSegmentLegacyAsync(int companyId, Vortex.Application.Dtos.AddMasterRouteSegmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteMasterRouteSegmentLegacyAsync(int companyId, int routeId, int segmentLinkId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MasterRouteSegmentsDetailSummaryDto>> GetMasterRouteSegmentsDetailLegacyAsync(int companyId, int routeId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizeMasterRouteLegacyResultDto>> AuthorizeMasterRouteLegacyAsync(int companyId, int routeId, int autorizado, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.ClientRouteTariffConfigLegacyDto>> GetClientRouteTariffConfigLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ClientRouteTariffLegacyDto>>> ListClientRouteTariffsLegacyAsync(int companyId, int? customerId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClientRouteTariffLegacyDto>> GetClientRouteTariffByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClientRouteTariffSaveLegacyResultDto>> SaveClientRouteTariffLegacyAsync(int companyId, Vortex.Application.Dtos.SaveClientRouteTariffLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientRouteTariffRateLegacyAsync(int companyId, int tariffId, int rateDetailId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientRouteTariffLegacyAsync(int companyId, int tariffId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ClientRouteTariffBrandLegacyDto>>> AddClientRouteTariffBrandLegacyAsync(int companyId, int tariffId, Vortex.Application.Dtos.AddClientRouteTariffBrandLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientRouteTariffBrandLegacyAsync(int companyId, int tariffId, int brandLinkId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClientRouteTariffConceptsSummaryDto>> ListClientRouteTariffConceptsLegacyAsync(int companyId, int tariffId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClientRouteTariffConceptsSummaryDto>> SaveClientRouteTariffConceptLegacyAsync(int companyId, int tariffId, Vortex.Application.Dtos.SaveClientRouteTariffConceptLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ClientRouteDistributorRateLegacyDto>>> SaveClientRouteDistributorRateLegacyAsync(int companyId, int tariffId, Vortex.Application.Dtos.SaveClientRouteDistributorRateLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClientRouteDistributorRateLegacyAsync(int companyId, int tariffId, int distributorRateId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.RouteLegCompleteLegacyDto>> GetRouteLegCompleteLegacyByIdAsync(int companyId, int legId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RouteLegCompleteLegacyDto>> SaveRouteLegCompleteLegacyAsync(int companyId, Vortex.Application.Dtos.SaveRouteLegCompleteLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteRouteLegSafeLegacyAsync(int companyId, int legId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RouteLegCompleteLegacyDto>> CloneRouteLegLegacyAsync(int companyId, int legId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RouteLegCompleteLegacyDto>> CreateReturnRouteLegLegacyAsync(int companyId, int legId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorLegSalaryResultDto>> CalculateOperatorLegSalaryLegacyAsync(Vortex.Application.Dtos.CalculateOperatorLegSalaryRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RouteLegOperatorPayRateLegacyDto>>> ListRouteLegOperatorPayRatesLegacyAsync(int companyId, int legId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RouteLegOperatorPayRateLegacyDto>> SaveRouteLegOperatorPayRateLegacyAsync(int companyId, Vortex.Application.Dtos.SaveRouteLegOperatorPayRateRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteRouteLegOperatorPayRateLegacyAsync(int companyId, int legId, int payRateId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RouteLegTollBoothLegacyDto>>> ListRouteLegTollBoothsLegacyAsync(int companyId, int legId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RouteLegTollBoothLegacyDto>> AddRouteLegTollBoothLegacyAsync(int companyId, Vortex.Application.Dtos.SaveRouteLegTollBoothRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RouteLegTollBoothLegacyDto>>> SyncRouteLegTollBoothsBatchLegacyAsync(int companyId, Vortex.Application.Dtos.SyncRouteLegTollBoothsBatchRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.RouteLegTollBoothLegacyDto>>> ReorderRouteLegTollBoothLegacyAsync(int companyId, int legId, int tollBoothLinkId, string direction, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteRouteLegTollBoothLegacyAsync(int companyId, int legId, int tollBoothLinkId, string user, CancellationToken ct = default);
}
