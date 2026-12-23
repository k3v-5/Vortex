using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class HumanResourcesService
{
    public async Task<Result<PagedResult<EmployeeMedicalDisabilityResponseDto>>> GetMedicalDisabilitiesAsync(int? companyId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var query = _context.EmployeeMedicalDisabilities
                .Where(d => d.CompanyId == effectiveCompanyId && !d.IsDeleted)
                .OrderByDescending(d => d.StartDateUtc);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new EmployeeMedicalDisabilityResponseDto(
                    d.Id,
                    d.CompanyId,
                    d.EmployeeId,
                    d.EmployeeFullName,
                    d.NssNumber,
                    d.ImssCertificateFolio,
                    d.DisabilityType.ToString(),
                    d.StartDateUtc,
                    d.EndDateUtc,
                    d.DaysAuthorized,
                    d.SubsidizedPercentage,
                    d.MedicalDiagnostic,
                    d.ClinicOrHospital,
                    d.Status.ToString(),
                    d.IsExtendedCertificate,
                    d.ValidatedByHR,
                    d.ValidatedAtUtc,
                    d.Notes,
                    d.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<EmployeeMedicalDisabilityResponseDto>>.Success(new PagedResult<EmployeeMedicalDisabilityResponseDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incapacidades médicas");
            return Result<PagedResult<EmployeeMedicalDisabilityResponseDto>>.Failure($"Error al consultar incapacidades: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeMedicalDisabilityResponseDto>> CreateMedicalDisabilityAsync(RegisterMedicalDisabilityDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            if (!Enum.TryParse<MedicalDisabilityType>(dto.DisabilityType, true, out var disType))
                disType = MedicalDisabilityType.EnfermedadGeneral;

            decimal subsidy = disType switch
            {
                MedicalDisabilityType.RiesgoTrabajo => 100.0m,
                MedicalDisabilityType.Maternidad => 100.0m,
                _ => 60.0m
            };

            var disability = new EmployeeMedicalDisability
            {
                CompanyId = dto.CompanyId,
                EmployeeId = dto.EmployeeId,
                EmployeeFullName = dto.EmployeeFullName,
                NssNumber = dto.NssNumber,
                ImssCertificateFolio = dto.ImssCertificateFolio,
                DisabilityType = disType,
                StartDateUtc = dto.StartDateUtc,
                EndDateUtc = dto.EndDateUtc,
                DaysAuthorized = dto.DaysAuthorized,
                SubsidizedPercentage = subsidy,
                MedicalDiagnostic = dto.MedicalDiagnostic,
                ClinicOrHospital = dto.ClinicOrHospital,
                Status = policy.RequiresImssDigitalValidation() ? MedicalDisabilityStatus.Registrada : MedicalDisabilityStatus.ValidadaIMSS,
                IsExtendedCertificate = dto.IsExtendedCertificate,
                Notes = dto.Notes ?? string.Empty
            };

            _context.EmployeeMedicalDisabilities.Add(disability);
            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeMedicalDisabilityResponseDto(
                disability.Id,
                disability.CompanyId,
                disability.EmployeeId,
                disability.EmployeeFullName,
                disability.NssNumber,
                disability.ImssCertificateFolio,
                disability.DisabilityType.ToString(),
                disability.StartDateUtc,
                disability.EndDateUtc,
                disability.DaysAuthorized,
                disability.SubsidizedPercentage,
                disability.MedicalDiagnostic,
                disability.ClinicOrHospital,
                disability.Status.ToString(),
                disability.IsExtendedCertificate,
                disability.ValidatedByHR,
                disability.ValidatedAtUtc,
                disability.Notes,
                disability.CreatedAtUtc
            );

            return Result<EmployeeMedicalDisabilityResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar incapacidad médica");
            return Result<EmployeeMedicalDisabilityResponseDto>.Failure($"Error al registrar incapacidad: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeMedicalDisabilityResponseDto>> ValidateMedicalDisabilityAsync(ValidateMedicalDisabilityDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var disability = await _context.EmployeeMedicalDisabilities
                .FirstOrDefaultAsync(d => d.Id == dto.DisabilityId && d.CompanyId == effectiveCompanyId && !d.IsDeleted, cancellationToken);

            if (disability == null)
                return Result<EmployeeMedicalDisabilityResponseDto>.Failure("Incapacidad no encontrada.");

            disability.Status = dto.Action == "VALIDAR" ? MedicalDisabilityStatus.ValidadaIMSS : MedicalDisabilityStatus.Rechazada;
            disability.ValidatedByHR = dto.ValidatedByHR;
            disability.ValidatedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(dto.Notes))
                disability.Notes = $"{disability.Notes} | {dto.Notes}".Trim();

            disability.UpdatedAtUtc = DateTime.UtcNow;
            disability.UpdatedBy = dto.ValidatedByHR;

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeMedicalDisabilityResponseDto(
                disability.Id,
                disability.CompanyId,
                disability.EmployeeId,
                disability.EmployeeFullName,
                disability.NssNumber,
                disability.ImssCertificateFolio,
                disability.DisabilityType.ToString(),
                disability.StartDateUtc,
                disability.EndDateUtc,
                disability.DaysAuthorized,
                disability.SubsidizedPercentage,
                disability.MedicalDiagnostic,
                disability.ClinicOrHospital,
                disability.Status.ToString(),
                disability.IsExtendedCertificate,
                disability.ValidatedByHR,
                disability.ValidatedAtUtc,
                disability.Notes,
                disability.CreatedAtUtc
            );

            return Result<EmployeeMedicalDisabilityResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar incapacidad");
            return Result<EmployeeMedicalDisabilityResponseDto>.Failure($"Error al validar incapacidad: {ex.Message}");
        }
    }
}
