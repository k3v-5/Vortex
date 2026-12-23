using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.DistributionNetwork.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DistributionNetworkService
{
    public async Task<Result<ProximityValidationResult>> ValidateDeliveryProximityAsync(
        ProximityValidationRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            var policy = _policyProvider.GetPolicy<IDistributionNetworkPolicy>(companyId);

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == request.DistributionCenterId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<ProximityValidationResult>.Failure("El distribuidor especificado no existe.");

            var address = await _dbContext.DistributionFacilityAddresses
                .FirstOrDefaultAsync(a => a.DistributionCenterId == request.DistributionCenterId && a.CompanyId == companyId, cancellationToken);

            if (address == null || (address.Latitude == 0 && address.Longitude == 0))
            {
                return Result<ProximityValidationResult>.Success(new ProximityValidationResult(
                    IsWithinGeofence: true,
                    DistanceMeters: 0,
                    AllowedToleranceMeters: policy.GetMaxGeofenceToleranceMeters(),
                    FacilityName: center.CommercialName,
                    Message: "El distribuidor no tiene coordenadas registradas; se aprueba por defecto comercial."
                ));
            }

            double tolerance = address.CoordinateToleranceMeters > 0 ? address.CoordinateToleranceMeters : policy.GetMaxGeofenceToleranceMeters();
            bool isWithin = policy.ValidateDeliveryProximity(
                address.Latitude, address.Longitude,
                request.DeliveryLatitude, request.DeliveryLongitude,
                tolerance);

            double distance = CalculateDistanceMeters(
                (double)address.Latitude, (double)address.Longitude,
                (double)request.DeliveryLatitude, (double)request.DeliveryLongitude);

            string message = isWithin
                ? $"Unidad dentro de la geocerca permitida ({Math.Round(distance, 1)} m <= {tolerance} m)."
                : $"Alerta de entrega fuera de geocerca: La unidad se encuentra a {Math.Round(distance, 1)} m de {center.CommercialName} (tolerancia: {tolerance} m).";

            return Result<ProximityValidationResult>.Success(new ProximityValidationResult(
                IsWithinGeofence: isWithin,
                DistanceMeters: Math.Round(distance, 2),
                AllowedToleranceMeters: tolerance,
                FacilityName: center.CommercialName,
                Message: message
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar proximidad geográfica a distribuidor.");
            return Result<ProximityValidationResult>.Failure($"Error al validar geocerca: {ex.Message}");
        }
    }

    private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000;
        double dLat = (lat2 - lat1) * Math.PI / 180.0;
        double dLon = (lon2 - lon1) * Math.PI / 180.0;

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static DistributionCenterDto MapToDto(DistributionCenter center) =>
        new(
            center.Id,
            center.CompanyId,
            center.Code,
            center.CommercialName,
            center.LegalName,
            center.TaxId,
            center.ForeignTaxId,
            center.FiscalResidence,
            center.FacilityType.ToString(),
            center.BrandManufacturer,
            center.Zone,
            center.IsActive,
            center.IsBorderCrossing,
            center.IsSeaport,
            center.IsWarehouse,
            center.RequiresSatCartaPorteValidation,
            center.CreatedAtUtc
        );

    private static DistributionFacilityAddressDto MapToDto(DistributionFacilityAddress a) =>
        new(
            a.Id,
            a.CompanyId,
            a.DistributionCenterId,
            a.StreetAndNumber,
            a.ExteriorNumber,
            a.InteriorNumber,
            a.Neighborhood,
            a.ZipCode,
            a.City,
            a.State,
            a.Country,
            a.Municipality,
            a.Latitude,
            a.Longitude,
            a.GeofenceRadiusMeters,
            a.ValidateDeliveryCoordinates,
            a.CoordinateToleranceMeters
        );

    private static DistributionOperatingScheduleDto MapToDto(DistributionOperatingSchedule s) =>
        new(
            s.Id,
            s.CompanyId,
            s.DistributionCenterId,
            s.ReceptionHours,
            s.ContactPerson,
            s.PhoneNumber,
            s.ManagerEmail,
            s.SecondaryEmail,
            s.NotificationAlertsEnabled,
            s.AutomaticDocDeliveryEnabled,
            s.Remarks
        );

    private static DistributionClientAssignmentDto MapToDto(DistributionClientAssignment a) =>
        new(
            a.Id,
            a.CompanyId,
            a.DistributionCenterId,
            a.ClientId,
            a.ClientCode,
            a.ClientName,
            a.AgreementCode,
            a.GroupingCode,
            a.IsActive
        );

    private static DistributionSlaAgreementDto MapToDto(DistributionSlaAgreement s) =>
        new(
            s.Id,
            s.CompanyId,
            s.DistributionCenterId,
            s.AgreementFolio,
            s.ServiceLevelName,
            s.MaxUnloadingWindowMinutes,
            s.MaxDamageClaimHours,
            s.StrictCoordinateValidation,
            s.RequiresSatCartaPorteValidation,
            s.IsActive
        );

    private static DistributionPortalUserDto MapToDto(DistributionPortalUser u) =>
        new(
            u.Id,
            u.CompanyId,
            u.DistributionCenterId,
            u.Username,
            u.Email,
            u.FullName,
            u.Role,
            u.IsPortalAccessEnabled,
            u.LastAccessUtc,
            u.IsActive
        );
}
