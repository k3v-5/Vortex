using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryReconciliationService
{
    public async Task<Result<List<TreasuryLayOutBatchDto>>> GetTreasuryLayoutsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var layouts = await _dbContext.TreasuryLayOutBatches
                .Where(l => l.CompanyId == companyId && !l.IsDeleted)
                .OrderByDescending(l => l.ExecutionDate)
                .ThenByDescending(l => l.Id)
                .Select(l => MapToLayoutDto(l))
                .ToListAsync(ct);

            return Result<List<TreasuryLayOutBatchDto>>.Success(layouts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar layouts de tesorería para empresa {CompanyId}", companyId);
            return Result<List<TreasuryLayOutBatchDto>>.Failure("No fue posible consultar los layouts de tesorería.");
        }
    }

    public async Task<Result<TreasuryLayOutBatchDto>> GenerateTreasuryLayoutAsync(int companyId, GenerateTreasuryDispersalLayoutRequest request, CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.CorporateBankAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CorporateBankAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<TreasuryLayOutBatchDto>.Failure("La cuenta bancaria de dispersión no existe.");

            var movements = await _dbContext.BankMovementTransactions
                .Where(m => request.MovementIds.Contains(m.Id) && m.CompanyId == companyId && !m.IsDeleted)
                .ToListAsync(ct);

            var totalAmount = movements.Sum(m => m.Amount);
            var transactionsCount = movements.Count;

            var rawPayload = $"{account.AccountNumber}|{request.BankDestinationProtocol}|{request.ExecutionDate:yyyyMMdd}|{transactionsCount}|{totalAmount:F2}";
            var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawPayload).ToUpperInvariant();

            var layoutFolio = $"LAY-{request.BankDestinationProtocol}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

            var layout = new TreasuryLayOutBatch
            {
                CompanyId = companyId,
                LayoutFolio = layoutFolio,
                CorporateBankAccountId = account.Id,
                BankDestinationProtocol = request.BankDestinationProtocol.Trim().ToUpperInvariant(),
                ExecutionDate = request.ExecutionDate,
                TotalTransactionsCount = transactionsCount,
                TotalBatchAmount = totalAmount,
                PayloadSha256Hash = hash,
                IsDispersed = false,
                Status = "GENERADO"
            };

            _dbContext.TreasuryLayOutBatches.Add(layout);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TreasuryLayOutBatchDto>.Success(MapToLayoutDto(layout));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar layout de dispersión bancaria para empresa {CompanyId}", companyId);
            return Result<TreasuryLayOutBatchDto>.Failure("Ocurrió un error al generar el archivo layout de tesorería.");
        }
    }

    public async Task<Result<TreasuryLayOutBatchDto>> DisperseTreasuryLayoutAsync(int companyId, DisperseTreasuryLayoutRequest request, CancellationToken ct = default)
    {
        try
        {
            var layout = await _dbContext.TreasuryLayOutBatches
                .FirstOrDefaultAsync(l => l.Id == request.LayoutBatchId && l.CompanyId == companyId && !l.IsDeleted, ct);

            if (layout == null)
                return Result<TreasuryLayOutBatchDto>.Failure("El lote de layout no existe.");

            layout.IsDispersed = true;
            layout.DispersedAtUtc = DateTime.UtcNow;
            layout.DispersedBy = request.DispersedBy.Trim();
            layout.BankDispersalTrackingCode = request.BankTrackingCode.Trim();
            layout.Status = "DISPERSADO";

            await _dbContext.SaveChangesAsync(ct);
            return Result<TreasuryLayOutBatchDto>.Success(MapToLayoutDto(layout));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al confirmar dispersión del layout {LayoutId} para empresa {CompanyId}", request.LayoutBatchId, companyId);
            return Result<TreasuryLayOutBatchDto>.Failure("Ocurrió un error al confirmar la dispersión del layout.");
        }
    }

    public async Task<Result<List<WorkerMedicalDisabilityDto>>> GetWorkerDisabilitiesAsync(int companyId, int? employeeId, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.WorkerMedicalDisabilities
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (employeeId.HasValue && employeeId.Value > 0)
                query = query.Where(d => d.EmployeeId == employeeId.Value);

            var list = await query
                .OrderByDescending(d => d.StartDate)
                .ThenByDescending(d => d.Id)
                .Select(d => MapToDisabilityDto(d))
                .ToListAsync(ct);

            return Result<List<WorkerMedicalDisabilityDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incapacidades de trabajadores para empresa {CompanyId}", companyId);
            return Result<List<WorkerMedicalDisabilityDto>>.Failure("No fue posible consultar las incapacidades médicas.");
        }
    }

    public async Task<Result<WorkerMedicalDisabilityDto>> CreateWorkerDisabilityAsync(int companyId, RegisterWorkerDisabilityRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITreasuryReconciliationPolicy>(companyId);

            if (policy.RequireImssCertificateAttachment(request.DaysAuthorized))
            {
                if (string.IsNullOrWhiteSpace(request.EvidenceDocumentUrl) || string.IsNullOrWhiteSpace(request.EvidenceSha256))
                {
                    return Result<WorkerMedicalDisabilityDto>.Failure($"La política corporativa exige certificado médico IMSS digitalizado y hash Integridad para incapacidades de {request.DaysAuthorized} días.");
                }
            }

            var exists = await _dbContext.WorkerMedicalDisabilities
                .AnyAsync(d => d.CompanyId == companyId && d.CertificateFolioImss == request.CertificateFolioImss && !d.IsDeleted, ct);

            if (exists)
                return Result<WorkerMedicalDisabilityDto>.Failure($"El folio de certificado IMSS {request.CertificateFolioImss} ya se encuentra registrado en el sistema.");

            var estimatedSubsidy = request.DaysAuthorized * request.BaseDailySalary * (request.SubsidyPercentage / 100m);

            var disability = new WorkerMedicalDisability
            {
                CompanyId = companyId,
                CertificateFolioImss = request.CertificateFolioImss.Trim().ToUpperInvariant(),
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber?.Trim() ?? string.Empty,
                EmployeeName = request.EmployeeName.Trim(),
                Nss = request.Nss.Trim(),
                RiskBranch = request.RiskBranch,
                CertificateStatus = request.CertificateStatus,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                DaysAuthorized = request.DaysAuthorized,
                SubsidyPercentage = request.SubsidyPercentage,
                BaseDailySalary = request.BaseDailySalary,
                TotalEstimatedSubsidyAmount = estimatedSubsidy,
                DiagnosisCodeCie10 = request.DiagnosisCodeCie10?.Trim() ?? string.Empty,
                DiagnosisDescription = request.DiagnosisDescription?.Trim() ?? string.Empty,
                MedicalUnitClinicNumber = request.MedicalUnitClinicNumber?.Trim() ?? string.Empty,
                AttendingPhysicianName = request.AttendingPhysicianName?.Trim() ?? string.Empty,
                HasDigitalEvidenceAttached = !string.IsNullOrWhiteSpace(request.EvidenceDocumentUrl),
                EvidenceDocumentUrl = request.EvidenceDocumentUrl?.Trim(),
                EvidenceSha256 = request.EvidenceSha256?.Trim(),
                IsSubsidizedByCompanyDirectly = request.IsSubsidizedByCompanyDirectly,
                IsRegisteredInSuaIdse = false
            };

            _dbContext.WorkerMedicalDisabilities.Add(disability);
            await _dbContext.SaveChangesAsync(ct);

            return Result<WorkerMedicalDisabilityDto>.Success(MapToDisabilityDto(disability));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar incapacidad médica para empresa {CompanyId}", companyId);
            return Result<WorkerMedicalDisabilityDto>.Failure("Ocurrió un error al registrar la incapacidad médica.");
        }
    }

    public async Task<Result<WorkerMedicalDisabilityDto>> CreateSuaDisabilityIncidentAsync(int companyId, RegisterSuaDisabilityIncidentRequest request, CancellationToken ct = default)
    {
        try
        {
            var disability = await _dbContext.WorkerMedicalDisabilities
                .FirstOrDefaultAsync(d => d.Id == request.DisabilityId && d.CompanyId == companyId && !d.IsDeleted, ct);

            if (disability == null)
                return Result<WorkerMedicalDisabilityDto>.Failure("El registro de incapacidad médica no existe.");

            disability.IsRegisteredInSuaIdse = true;
            disability.SuaIncidentRegistrationFolio = request.SuaIncidentRegistrationFolio.Trim();

            await _dbContext.SaveChangesAsync(ct);
            return Result<WorkerMedicalDisabilityDto>.Success(MapToDisabilityDto(disability));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar folio SUA para incapacidad {DisabilityId} en empresa {CompanyId}", request.DisabilityId, companyId);
            return Result<WorkerMedicalDisabilityDto>.Failure("Ocurrió un error al actualizar la incidencia SUA.");
        }
    }

    private static TreasuryLayOutBatchDto MapToLayoutDto(TreasuryLayOutBatch l) => new(
        l.Id,
        l.CompanyId,
        l.LayoutFolio,
        l.CorporateBankAccountId,
        l.BankDestinationProtocol,
        l.ExecutionDate,
        l.TotalTransactionsCount,
        l.TotalBatchAmount,
        l.PayloadSha256Hash,
        l.IsDispersed,
        l.DispersedAtUtc,
        l.DispersedBy,
        l.BankDispersalTrackingCode,
        l.Status
    );

    private static WorkerMedicalDisabilityDto MapToDisabilityDto(WorkerMedicalDisability d) => new(
        d.Id,
        d.CompanyId,
        d.CertificateFolioImss,
        d.EmployeeId,
        d.EmployeeNumber,
        d.EmployeeName,
        d.Nss,
        d.RiskBranch.ToString(),
        d.CertificateStatus.ToString(),
        d.StartDate,
        d.EndDate,
        d.DaysAuthorized,
        d.SubsidyPercentage,
        d.BaseDailySalary,
        d.TotalEstimatedSubsidyAmount,
        d.DiagnosisCodeCie10,
        d.DiagnosisDescription,
        d.MedicalUnitClinicNumber,
        d.AttendingPhysicianName,
        d.HasDigitalEvidenceAttached,
        d.EvidenceDocumentUrl,
        d.EvidenceSha256,
        d.IsSubsidizedByCompanyDirectly,
        d.IsRegisteredInSuaIdse,
        d.SuaIncidentRegistrationFolio
    );
}
