using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Application.Features.ImssIdse.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ImssIdseAndUserSecurityService : IImssIdseAndUserSecurityService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public ImssIdseAndUserSecurityService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
    }

    public async Task<Result<ImssIdseSummaryKpiDto>> GetImssIdseSummaryKpiAsync(int companyId, CancellationToken ct = default)
    {
        var altas = await _dbContext.ImssAfiliatoryMovements
            .CountAsync(m => (companyId == 0 || m.CompanyId == companyId) && m.MovementType == "08" && m.Status == "PENDIENTE", ct);

        var bajas = await _dbContext.ImssAfiliatoryMovements
            .CountAsync(m => (companyId == 0 || m.CompanyId == companyId) && m.MovementType == "02" && m.Status == "PENDIENTE", ct);

        var mods = await _dbContext.ImssAfiliatoryMovements
            .CountAsync(m => (companyId == 0 || m.CompanyId == companyId) && m.MovementType == "07" && m.Status == "PENDIENTE", ct);

        var lotes = await _dbContext.ImssIdseBatchHeaders
            .CountAsync(b => (companyId == 0 || b.CompanyId == companyId), ct);

        var usuarios = await _dbContext.AppUserSecurityProfiles
            .CountAsync(u => (companyId == 0 || u.CompanyId == companyId) && u.IsActive, ct);

        var reportes = await _dbContext.UserAutomaticReportSchedules
            .CountAsync(r => (companyId == 0 || r.CompanyId == companyId) && r.IsActive, ct);

        var summary = new ImssIdseSummaryKpiDto(
            TotalAltasPendientes: altas,
            TotalBajasPendientes: bajas,
            TotalModificacionesPendientes: mods,
            TotalLotesGenerados: lotes,
            TotalUsuariosActivos: usuarios,
            TotalReportesProgramados: reportes
        );

        return summary;
    }

    public async Task<Result<PagedResult<ImssAfiliatoryMovementDto>>> GetAfiliatoryMovementsPagedAsync(
        int companyId,
        string? movementType,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _dbContext.ImssAfiliatoryMovements
            .AsNoTracking()
            .Where(m => companyId == 0 || m.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(movementType))
            query = query.Where(m => m.MovementType == movementType);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(m => m.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(m => m.MovementDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new ImssAfiliatoryMovementDto(
                m.Id,
                m.CompanyId,
                m.WorkerId,
                m.WorkerFullName,
                m.EmployerRegistrationNumber,
                m.EmployerRegistrationCheckDigit,
                m.SocialSecurityNumber,
                m.NssCheckDigit,
                m.Curp,
                m.Rfc,
                m.MovementType,
                m.IntegratedDailySalary,
                m.MovementDate,
                m.MedicalUnitClinic,
                m.SubdelegationGuide,
                m.WorkerTypeCode,
                m.SalaryTypeCode,
                m.WorkingDayTypeCode,
                m.Status,
                m.BatchHeaderId,
                m.DispmagFormattedLine,
                m.DigitalSignatureHash,
                m.IdseReceiptFolio,
                m.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<ImssAfiliatoryMovementDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<ImssAfiliatoryMovementDto>> CreateAfiliatoryMovementAsync(
        RegisterAfiliatoryMovementRequest request,
        string user,
        CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IImssIdseAndUserSecurityPolicy>(request.CompanyId);
        if (!policy.ValidateAfiliatoryMovementEligibility(request.MovementDate, request.MovementType))
        {
            return Result<ImssAfiliatoryMovementDto>.Failure(
                "La fecha del movimiento excede los plazos normativos permitidos por la política de la empresa.",
                "INVALID_MOVEMENT_DATE");
        }

        var rp10 = request.EmployerRegistrationNumber.Length >= 10 ? request.EmployerRegistrationNumber[..10] : request.EmployerRegistrationNumber.PadRight(10);
        var rpDv = request.EmployerRegistrationNumber.Length > 10 ? request.EmployerRegistrationNumber.Substring(10, 1) : "2";

        var nss10 = request.SocialSecurityNumber.Length >= 10 ? request.SocialSecurityNumber[..10] : request.SocialSecurityNumber.PadRight(10);
        var nssDv = request.SocialSecurityNumber.Length > 10 ? request.SocialSecurityNumber.Substring(10, 1) : "1";

        var formattedLine = BuildDispmagLine(
            rp10,
            rpDv,
            nss10,
            nssDv,
            request.WorkerFullName,
            request.IntegratedDailySalary,
            request.WorkerTypeCode,
            request.SalaryTypeCode,
            request.WorkingDayTypeCode,
            request.MovementDate,
            request.MedicalUnitClinic,
            request.MovementType,
            request.SubdelegationGuide,
            request.WorkerId,
            request.Curp
        );

        var hash = SecurityHelper.ComputeSha256Hash($"{rp10}{nss10}{request.Curp}{request.MovementType}{request.IntegratedDailySalary:F2}{request.MovementDate:yyyyMMdd}");

        var movement = new ImssAfiliatoryMovement
        {
            CompanyId = request.CompanyId,
            WorkerId = request.WorkerId,
            WorkerFullName = request.WorkerFullName,
            EmployerRegistrationNumber = rp10,
            EmployerRegistrationCheckDigit = rpDv,
            SocialSecurityNumber = nss10,
            NssCheckDigit = nssDv,
            Curp = request.Curp,
            Rfc = request.Rfc,
            MovementType = request.MovementType,
            IntegratedDailySalary = request.IntegratedDailySalary,
            MovementDate = request.MovementDate,
            MedicalUnitClinic = request.MedicalUnitClinic,
            SubdelegationGuide = request.SubdelegationGuide,
            WorkerTypeCode = request.WorkerTypeCode,
            SalaryTypeCode = request.SalaryTypeCode,
            WorkingDayTypeCode = request.WorkingDayTypeCode,
            Status = "PENDIENTE",
            DispmagFormattedLine = formattedLine,
            DigitalSignatureHash = hash,
            CreatedBy = user,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ImssAfiliatoryMovements.Add(movement);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new ImssAfiliatoryMovementDto(
            movement.Id,
            movement.CompanyId,
            movement.WorkerId,
            movement.WorkerFullName,
            movement.EmployerRegistrationNumber,
            movement.EmployerRegistrationCheckDigit,
            movement.SocialSecurityNumber,
            movement.NssCheckDigit,
            movement.Curp,
            movement.Rfc,
            movement.MovementType,
            movement.IntegratedDailySalary,
            movement.MovementDate,
            movement.MedicalUnitClinic,
            movement.SubdelegationGuide,
            movement.WorkerTypeCode,
            movement.SalaryTypeCode,
            movement.WorkingDayTypeCode,
            movement.Status,
            movement.BatchHeaderId,
            movement.DispmagFormattedLine,
            movement.DigitalSignatureHash,
            movement.IdseReceiptFolio,
            movement.CreatedAtUtc
        );

        return dto;
    }
}
