using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Common;

namespace Vortex.Application.Interfaces;

public interface IEnvironmentalEmissionsService
{
    Task<Result<VehicleEnvironmentalVerificationDto>> CreateVerificationAsync(
        int companyId, CreateEnvironmentalVerificationDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<VehicleEnvironmentalVerificationDto>>> GetVerificationsAsync(
        int companyId, int? vehicleId = null, string? period = null, CancellationToken cancellationToken = default);

    Task<Result<CleanTransportationSmartWayAssessmentDto>> CreateSmartWayAssessmentAsync(
        int companyId, CreateSmartWayAssessmentDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<CleanTransportationSmartWayAssessmentDto>>> GetSmartWayAssessmentsAsync(
        int companyId, int? year = null, CancellationToken cancellationToken = default);

    Task<Result<TripCarbonFootprintEmissionDto>> CalculateTripCarbonFootprintAsync(
        int companyId, CalculateTripCarbonFootprintDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<TripCarbonFootprintEmissionDto>>> GetTripCarbonFootprintAsync(
        int companyId, int? vehicleId = null, CancellationToken cancellationToken = default);

    Task<Result<EnvironmentalInsuranceAndCarbonOffsetDto>> CreateInsuranceAndOffsetAsync(
        int companyId, CreateEnvironmentalInsuranceOffsetDto dto, CancellationToken cancellationToken = default);

    Task<Result<IEnumerable<EnvironmentalInsuranceAndCarbonOffsetDto>>> GetInsuranceAndOffsetsAsync(
        int companyId, CancellationToken cancellationToken = default);

    Task<Result<EnvironmentalEmissionsSummaryDto>> GetDashboardSummaryAsync(
        int companyId, CancellationToken cancellationToken = default);
}
