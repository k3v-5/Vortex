using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSocialSecurityService
{
    public async Task<Result<SocialSecurityMovementDto>> CreateMovementAsync(CreateSocialSecurityMovementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISocialSecurityPolicy>(request.CompanyId);
            var folio = $"MOV-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000, 99999)}";

            var movement = new SocialSecurityMovement
            {
                CompanyId = request.CompanyId,
                MovementFolio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Curp = request.Curp.Trim().ToUpperInvariant(),
                Nss = request.Nss.Trim(),
                EmployerRegistrationNumber = request.EmployerRegistrationNumber.Trim(),
                MovementType = request.MovementType,
                MovementDateUtc = request.MovementDateUtc,
                PreviousBaseContributionSalarySbc = request.PreviousBaseContributionSalarySbc,
                NewBaseContributionSalarySbc = request.NewBaseContributionSalarySbc,
                SeparationCauseCode = request.SeparationCauseCode,
                SeparationCauseDescription = request.SeparationCauseDescription,
                TransmittedByUserId = request.TransmittedByUserId,
                TransmissionStatus = policy.RequiresImmediateIdseTransmission()
                    ? SocialSecurityMovementTransmissionStatus.TransmitidoIdse
                    : SocialSecurityMovementTransmissionStatus.PendienteEnvio,
                TransmissionDateUtc = policy.RequiresImmediateIdseTransmission() ? DateTime.UtcNow : null,
                IdseBatchLotFolio = policy.RequiresImmediateIdseTransmission() ? $"IDSE-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}" : null,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.TransmittedByUserId
            };

            var profile = await _dbContext.EmployeeSocialSecurityProfiles
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && (p.EmployeeId == request.EmployeeId || p.Nss == request.Nss), cancellationToken);

            if (profile != null)
            {
                if (request.MovementType == SocialSecurityMovementType.BajaDefinitiva)
                {
                    profile.Status = SocialSecurityEmployeeStatus.Baja;
                    profile.UpdatedAtUtc = DateTime.UtcNow;
                }
                else if (request.MovementType == SocialSecurityMovementType.ModificacionSalarioSbc)
                {
                    profile.BaseContributionSalarySbc = request.NewBaseContributionSalarySbc;
                    profile.LastSbcModificationDateUtc = request.MovementDateUtc;
                    profile.UpdatedAtUtc = DateTime.UtcNow;
                }
                else if (request.MovementType == SocialSecurityMovementType.AltaReingreso)
                {
                    profile.Status = SocialSecurityEmployeeStatus.Activo;
                    profile.AffiliationDateUtc = request.MovementDateUtc;
                    profile.BaseContributionSalarySbc = request.NewBaseContributionSalarySbc;
                    profile.UpdatedAtUtc = DateTime.UtcNow;
                }
            }

            _dbContext.SocialSecurityMovements.Add(movement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<SocialSecurityMovementDto>.Success(MapMovementToDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar movimiento afiliatorio IMSS para {EmployeeNumber}", request.EmployeeNumber);
            return Result<SocialSecurityMovementDto>.Failure($"Error al registrar movimiento IMSS: {ex.Message}");
        }
    }

    public async Task<Result<SocialSecurityMovementDto>> TransmitMovementIdseAsync(TransmitMovementIdseRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var movement = await _dbContext.SocialSecurityMovements
                .FirstOrDefaultAsync(m => m.Id == request.MovementId && m.CompanyId == companyId, cancellationToken);

            if (movement == null)
            {
                return Result<SocialSecurityMovementDto>.Failure("Movimiento afiliatorio no encontrado.");
            }

            var hashRaw = $"{movement.MovementFolio}|{movement.Nss}|{movement.EmployerRegistrationNumber}|{DateTime.UtcNow:yyyyMMddHHmmss}";
                        var acknowledgmentReceiptHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(hashRaw);

            movement.IdseBatchLotFolio = $"IDSE-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            movement.IdseAcknowledgmentReceiptHash = acknowledgmentReceiptHash;
            movement.TransmissionStatus = SocialSecurityMovementTransmissionStatus.AceptadoImss;
            movement.TransmissionDateUtc = DateTime.UtcNow;
            movement.ImssApprovalDateUtc = DateTime.UtcNow;
            movement.TransmittedByUserId = request.TransmittedByUserId;
            movement.UpdatedAtUtc = DateTime.UtcNow;
            movement.UpdatedBy = request.TransmittedByUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<SocialSecurityMovementDto>.Success(MapMovementToDto(movement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al transmitir lote IDSE para movimiento ID {MovementId}", request.MovementId);
            return Result<SocialSecurityMovementDto>.Failure($"Error al transmitir a IDSE: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<SocialSecurityMovementDto>>> GetMovementsAsync(int companyId, SocialSecurityMovementTransmissionStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SocialSecurityMovements
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId);

        if (status.HasValue)
        {
            query = query.Where(m => m.TransmissionStatus == status.Value);
        }

        var list = await query.OrderByDescending(m => m.MovementDateUtc).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<SocialSecurityMovementDto>>.Success(list.Select(MapMovementToDto).ToList());
    }

    public async Task<Result<ImssMedicalDisabilityDto>> CreateDisabilityAsync(CreateImssMedicalDisabilityRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var duplicate = await _dbContext.ImssMedicalDisabilities
                .AnyAsync(d => d.CompanyId == request.CompanyId && d.CertificateFolio == request.CertificateFolio.Trim(), cancellationToken);

            if (duplicate)
            {
                return Result<ImssMedicalDisabilityDto>.Failure("Ya existe un certificado de incapacidad registrado con este folio.");
            }

            var profile = await _dbContext.EmployeeSocialSecurityProfiles
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && (p.EmployeeId == request.EmployeeId || p.Nss == request.Nss), cancellationToken);

            var dailySalary = profile?.DailySalary ?? 500m;
            var policy = _policyProvider.GetPolicy<ISocialSecurityPolicy>(request.CompanyId);
            var absorbedAmount = policy.CalculateImssDisabilityCompanyAbsorption(dailySalary, request.AuthorizedDaysCount, request.DisabilityBranch);

            decimal subsidizedPct = request.DisabilityBranch switch
            {
                ImssDisabilityBranchType.RiesgoDeTrabajoRT => 100.0m,
                ImssDisabilityBranchType.MaternidadPrenatal => 100.0m,
                ImssDisabilityBranchType.MaternidadPostnatal => 100.0m,
                _ => 60.0m 
            };

            var disability = new ImssMedicalDisability
            {
                CompanyId = request.CompanyId,
                CertificateFolio = request.CertificateFolio.Trim().ToUpperInvariant(),
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Nss = request.Nss.Trim(),
                DisabilityBranch = request.DisabilityBranch,
                AuthorizedDaysCount = request.AuthorizedDaysCount,
                StartDateUtc = request.StartDateUtc,
                EndDateUtc = request.EndDateUtc,
                SubsidizedPercentageByImss = subsidizedPct,
                IsInitialDisability = request.IsInitialDisability,
                CompanySubsidizesFirstThreeDays = absorbedAmount > 0,
                CompanyAbsorbedAmount = absorbedAmount,
                HasPermanentSequelaeDischarge = false,
                StFormatNumber = request.StFormatNumber?.Trim(),
                AttendingDoctorName = request.AttendingDoctorName.Trim(),
                MedicalClinicUmf = request.MedicalClinicUmf.Trim(),
                Status = "Vigente",
                DiagnosisSummary = request.DiagnosisSummary?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "IMSS_SERVICE"
            };

            if (profile != null)
            {
                profile.Status = SocialSecurityEmployeeStatus.Incapacitado;
                profile.UpdatedAtUtc = DateTime.UtcNow;
            }

            _dbContext.ImssMedicalDisabilities.Add(disability);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<ImssMedicalDisabilityDto>.Success(MapDisabilityToDto(disability));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar incapacidad médica {Folio}", request.CertificateFolio);
            return Result<ImssMedicalDisabilityDto>.Failure($"Error al registrar certificado de incapacidad: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ImssMedicalDisabilityDto>>> GetDisabilitiesAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ImssMedicalDisabilities
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId);

        if (employeeId.HasValue)
        {
            query = query.Where(d => d.EmployeeId == employeeId.Value);
        }

        var list = await query.OrderByDescending(d => d.StartDateUtc).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<ImssMedicalDisabilityDto>>.Success(list.Select(MapDisabilityToDto).ToList());
    }


    private static SocialSecurityMovementDto MapMovementToDto(SocialSecurityMovement m) => new(
        m.Id,
        m.MovementFolio,
        m.EmployeeId,
        m.EmployeeNumber,
        m.EmployeeName,
        m.Curp,
        m.Nss,
        m.EmployerRegistrationNumber,
        m.MovementType,
        m.MovementDateUtc,
        m.PreviousBaseContributionSalarySbc,
        m.NewBaseContributionSalarySbc,
        m.SeparationCauseCode,
        m.SeparationCauseDescription,
        m.IdseBatchLotFolio,
        m.IdseAcknowledgmentReceiptHash,
        m.TransmissionStatus,
        m.TransmissionDateUtc,
        m.ImssApprovalDateUtc,
        m.TransmissionErrorMessage,
        m.TransmittedByUserId,
        m.CompanyId
    );

    private static ImssMedicalDisabilityDto MapDisabilityToDto(ImssMedicalDisability d) => new(
        d.Id,
        d.CertificateFolio,
        d.EmployeeId,
        d.EmployeeNumber,
        d.EmployeeName,
        d.Nss,
        d.DisabilityBranch,
        d.AuthorizedDaysCount,
        d.StartDateUtc,
        d.EndDateUtc,
        d.SubsidizedPercentageByImss,
        d.IsInitialDisability,
        d.CompanySubsidizesFirstThreeDays,
        d.CompanyAbsorbedAmount,
        d.HasPermanentSequelaeDischarge,
        d.StFormatNumber,
        d.AttendingDoctorName,
        d.MedicalClinicUmf,
        d.Status,
        d.DiagnosisSummary,
        d.CompanyId
    );


}
