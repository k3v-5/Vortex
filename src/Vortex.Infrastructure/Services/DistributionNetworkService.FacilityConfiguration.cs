using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.DistributionNetwork.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DistributionNetworkService
{
    public async Task<Result<DistributionFacilityAddressDto>> ConfigureAddressAsync(
        int centerId,
        ConfigureFacilityAddressPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionFacilityAddressDto>.Failure("El distribuidor o centro de distribución especificado no existe.");

            var address = await _dbContext.DistributionFacilityAddresses
                .FirstOrDefaultAsync(a => a.DistributionCenterId == centerId && a.CompanyId == companyId, cancellationToken);

            if (address == null)
            {
                address = new DistributionFacilityAddress
                {
                    CompanyId = companyId,
                    DistributionCenterId = centerId,
                    StreetAndNumber = payload.StreetAndNumber.Trim(),
                    ExteriorNumber = payload.ExteriorNumber.Trim(),
                    InteriorNumber = payload.InteriorNumber.Trim(),
                    Neighborhood = payload.Neighborhood.Trim(),
                    ZipCode = payload.ZipCode.Trim(),
                    City = payload.City.Trim(),
                    State = payload.State.Trim(),
                    Country = string.IsNullOrWhiteSpace(payload.Country) ? "MEX" : payload.Country.Trim(),
                    Municipality = payload.Municipality.Trim(),
                    Latitude = payload.Latitude,
                    Longitude = payload.Longitude,
                    GeofenceRadiusMeters = payload.GeofenceRadiusMeters > 0 ? payload.GeofenceRadiusMeters : 250,
                    ValidateDeliveryCoordinates = payload.ValidateDeliveryCoordinates,
                    CoordinateToleranceMeters = payload.CoordinateToleranceMeters > 0 ? payload.CoordinateToleranceMeters : 100,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _dbContext.DistributionFacilityAddresses.Add(address);
            }
            else
            {
                address.StreetAndNumber = payload.StreetAndNumber.Trim();
                address.ExteriorNumber = payload.ExteriorNumber.Trim();
                address.InteriorNumber = payload.InteriorNumber.Trim();
                address.Neighborhood = payload.Neighborhood.Trim();
                address.ZipCode = payload.ZipCode.Trim();
                address.City = payload.City.Trim();
                address.State = payload.State.Trim();
                address.Country = string.IsNullOrWhiteSpace(payload.Country) ? "MEX" : payload.Country.Trim();
                address.Municipality = payload.Municipality.Trim();
                address.Latitude = payload.Latitude;
                address.Longitude = payload.Longitude;
                address.GeofenceRadiusMeters = payload.GeofenceRadiusMeters > 0 ? payload.GeofenceRadiusMeters : 250;
                address.ValidateDeliveryCoordinates = payload.ValidateDeliveryCoordinates;
                address.CoordinateToleranceMeters = payload.CoordinateToleranceMeters > 0 ? payload.CoordinateToleranceMeters : 100;
                address.UpdatedAtUtc = DateTime.UtcNow;
                address.UpdatedBy = user;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DistributionFacilityAddressDto>.Success(MapToDto(address));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar domicilio para centro de distribución {CenterId}", centerId);
            return Result<DistributionFacilityAddressDto>.Failure($"Error al guardar dirección: {ex.Message}");
        }
    }

    public async Task<Result<DistributionOperatingScheduleDto>> ConfigureScheduleAsync(
        int centerId,
        ConfigureOperatingSchedulePayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionOperatingScheduleDto>.Failure("El distribuidor especificado no existe.");

            var schedule = await _dbContext.DistributionOperatingSchedules
                .FirstOrDefaultAsync(s => s.DistributionCenterId == centerId && s.CompanyId == companyId, cancellationToken);

            if (schedule == null)
            {
                schedule = new DistributionOperatingSchedule
                {
                    CompanyId = companyId,
                    DistributionCenterId = centerId,
                    ReceptionHours = payload.ReceptionHours.Trim(),
                    ContactPerson = payload.ContactPerson.Trim(),
                    PhoneNumber = payload.PhoneNumber.Trim(),
                    ManagerEmail = payload.ManagerEmail.Trim(),
                    SecondaryEmail = payload.SecondaryEmail.Trim(),
                    NotificationAlertsEnabled = payload.NotificationAlertsEnabled,
                    AutomaticDocDeliveryEnabled = payload.AutomaticDocDeliveryEnabled,
                    Remarks = payload.Remarks.Trim(),
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _dbContext.DistributionOperatingSchedules.Add(schedule);
            }
            else
            {
                schedule.ReceptionHours = payload.ReceptionHours.Trim();
                schedule.ContactPerson = payload.ContactPerson.Trim();
                schedule.PhoneNumber = payload.PhoneNumber.Trim();
                schedule.ManagerEmail = payload.ManagerEmail.Trim();
                schedule.SecondaryEmail = payload.SecondaryEmail.Trim();
                schedule.NotificationAlertsEnabled = payload.NotificationAlertsEnabled;
                schedule.AutomaticDocDeliveryEnabled = payload.AutomaticDocDeliveryEnabled;
                schedule.Remarks = payload.Remarks.Trim();
                schedule.UpdatedAtUtc = DateTime.UtcNow;
                schedule.UpdatedBy = user;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<DistributionOperatingScheduleDto>.Success(MapToDto(schedule));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar horarios para distribuidor {CenterId}", centerId);
            return Result<DistributionOperatingScheduleDto>.Failure($"Error al guardar horario: {ex.Message}");
        }
    }

    public async Task<Result<DistributionClientAssignmentDto>> AssignClientAsync(
        int centerId,
        AssignClientPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionClientAssignmentDto>.Failure("El distribuidor especificado no existe.");

            var assignment = new DistributionClientAssignment
            {
                CompanyId = companyId,
                DistributionCenterId = centerId,
                ClientId = payload.ClientId,
                ClientCode = payload.ClientCode.Trim(),
                ClientName = payload.ClientName.Trim(),
                AgreementCode = payload.AgreementCode.Trim(),
                GroupingCode = payload.GroupingCode.Trim(),
                IsActive = true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DistributionClientAssignments.Add(assignment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DistributionClientAssignmentDto>.Success(MapToDto(assignment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar cliente a distribuidor {CenterId}", centerId);
            return Result<DistributionClientAssignmentDto>.Failure($"Error al asignar cliente: {ex.Message}");
        }
    }

    public async Task<Result<DistributionSlaAgreementDto>> ConfigureSlaAsync(
        int centerId,
        ConfigureSlaAgreementPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionSlaAgreementDto>.Failure("El distribuidor especificado no existe.");

            var sla = new DistributionSlaAgreement
            {
                CompanyId = companyId,
                DistributionCenterId = centerId,
                AgreementFolio = payload.AgreementFolio.Trim(),
                ServiceLevelName = payload.ServiceLevelName.Trim(),
                MaxUnloadingWindowMinutes = payload.MaxUnloadingWindowMinutes,
                MaxDamageClaimHours = payload.MaxDamageClaimHours,
                StrictCoordinateValidation = payload.StrictCoordinateValidation,
                RequiresSatCartaPorteValidation = payload.RequiresSatCartaPorteValidation,
                IsActive = true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DistributionSlaAgreements.Add(sla);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DistributionSlaAgreementDto>.Success(MapToDto(sla));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar acuerdo SLA para distribuidor {CenterId}", centerId);
            return Result<DistributionSlaAgreementDto>.Failure($"Error al guardar SLA: {ex.Message}");
        }
    }

    public async Task<Result<DistributionPortalUserDto>> CreatePortalUserAsync(
        int centerId,
        RegisterPortalUserPayload payload,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var center = await _dbContext.DistributionCenters
                .FirstOrDefaultAsync(c => c.Id == centerId && c.CompanyId == companyId, cancellationToken);

            if (center == null)
                return Result<DistributionPortalUserDto>.Failure("El distribuidor especificado no existe.");

            var portalUser = new DistributionPortalUser
            {
                CompanyId = companyId,
                DistributionCenterId = centerId,
                Username = payload.Username.Trim().ToLower(),
                Email = payload.Email.Trim().ToLower(),
                FullName = payload.FullName.Trim(),
                Role = payload.Role.Trim(),
                IsPortalAccessEnabled = true,
                IsActive = true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DistributionPortalUsers.Add(portalUser);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DistributionPortalUserDto>.Success(MapToDto(portalUser));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear usuario de portal para distribuidor {CenterId}", centerId);
            return Result<DistributionPortalUserDto>.Failure($"Error al registrar usuario: {ex.Message}");
        }
    }
}
