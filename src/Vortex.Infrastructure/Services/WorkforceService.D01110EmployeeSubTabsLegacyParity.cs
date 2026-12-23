using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<IReadOnlyList<EmployeePhoneContactLegacyDto>>> ListEmployeePhonesLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeePhoneContactLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _dbContext.EmployeePhoneContacts
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.EmployeeId == employeeId && !p.IsDeleted && p.Status == "ACTIVO")
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeePhoneContactLegacyDto>>.Success(items.Select(MapPhoneDto).ToList());
    }

    public async Task<Result<EmployeePhoneContactLegacyDto>> AddEmployeePhoneLegacyAsync(
        SaveEmployeePhoneContactRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeePhoneContactLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
            return Result<EmployeePhoneContactLegacyDto>.Failure("El número telefónico es requerido.", "VALIDATION_ERROR");

        var employeeExists = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (!employeeExists)
            return Result<EmployeePhoneContactLegacyDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var entity = new EmployeePhoneContactRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            RelationshipId = request.RelationshipId,
            RelationshipName = (request.RelationshipName ?? string.Empty).Trim(),
            PhoneTypeId = request.PhoneTypeId,
            PhoneTypeName = (request.PhoneTypeName ?? string.Empty).Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            ClassificationId = request.ClassificationId,
            ClassificationName = (request.ClassificationName ?? string.Empty).Trim(),
            Comments = string.IsNullOrWhiteSpace(request.Comments) ? null : request.Comments.Trim(),
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.EmployeePhoneContacts.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeePhoneContactLegacyDto>.Success(MapPhoneDto(entity));
    }

    public async Task<Result<string>> DeleteEmployeePhoneLegacyAsync(
        int companyId,
        int phoneId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.EmployeePhoneContacts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == phoneId && !p.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Teléfono de trabajador no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Teléfono eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<EmployeeAccountingAccountLinkDto>>> ListEmployeeAccountingAccountsLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeAccountingAccountLinkDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _dbContext.EmployeeAccountingAccountLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(a => a.CompanyId == companyId && a.EmployeeId == employeeId && !a.IsDeleted && a.Status == "ACTIVO")
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeAccountingAccountLinkDto>>.Success(items.Select(MapAccountingLinkDto).ToList());
    }

    public async Task<Result<EmployeeAccountingAccountLinkDto>> AddEmployeeAccountingAccountLegacyAsync(
        SaveEmployeeAccountingAccountLinkRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeeAccountingAccountLinkDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.AccountType))
            return Result<EmployeeAccountingAccountLinkDto>.Failure("Es necesario seleccionar el tipo", "VALIDATION_ERROR");

        var employeeExists = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (!employeeExists)
            return Result<EmployeeAccountingAccountLinkDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var entity = new EmployeeAccountingAccountLink
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            AccountingAccountId = request.AccountingAccountId,
            AccountCode = (request.AccountCode ?? string.Empty).Trim(),
            AccountName = (request.AccountName ?? string.Empty).Trim(),
            AccountType = request.AccountType.Trim().ToUpperInvariant(),
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.EmployeeAccountingAccountLinks.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeAccountingAccountLinkDto>.Success(MapAccountingLinkDto(entity));
    }

    public async Task<Result<string>> DeleteEmployeeAccountingAccountLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.EmployeeAccountingAccountLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == linkId && !a.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Cuenta contable vinculada no encontrada.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Cuenta Contable Eliminada");
    }

    public async Task<Result<IReadOnlyList<EmployeeInfonavitScheduleLegacyDto>>> ListEmployeeInfonavitSchedulesLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeInfonavitScheduleLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _dbContext.EmployeeInfonavitSchedules
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(s => s.CompanyId == companyId && s.EmployeeId == employeeId && !s.IsDeleted)
            .OrderByDescending(s => s.StartDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeInfonavitScheduleLegacyDto>>.Success(items.Select(MapInfonavitDto).ToList());
    }

    public async Task<Result<EmployeeInfonavitScheduleLegacyDto>> CalculateAndAddInfonavitScheduleLegacyAsync(
        AddEmployeeInfonavitScheduleRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeeInfonavitScheduleLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (employee is null)
            return Result<EmployeeInfonavitScheduleLegacyDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var startDate = request.StartDateUtc.Date;
        var endDate = request.EndDateUtc.Date;
        if (endDate < startDate)
            return Result<EmployeeInfonavitScheduleLegacyDto>.Failure("La fecha final debe ser mayor o igual a la fecha inicial.", "VALIDATION_ERROR");

        bool overlaps = await _dbContext.EmployeeInfonavitSchedules
            .IgnoreQueryFilters()
            .AnyAsync(s => s.CompanyId == request.CompanyId && s.EmployeeId == request.EmployeeId && !s.IsDeleted
                && startDate <= s.EndDateUtc && endDate >= s.StartDateUtc, cancellationToken);

        if (overlaps)
        {
            return Result<EmployeeInfonavitScheduleLegacyDto>.Failure(
                "Las fechas de registro de INFONAVIT se traslapan con un registro ya generado",
                "CONFLICT");
        }

        int totalDays = (endDate - startDate).Days + 1;
        int totalMonths = Math.Max(1, ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month + 1);
        var retentionType = (request.RetentionType ?? string.Empty).Trim().ToUpperInvariant();

        decimal computedAmount;
        switch (retentionType)
        {
            case "CUOTA FIJA":
                computedAmount = Math.Round(request.RetentionValue * totalMonths, 2, MidpointRounding.AwayFromZero);
                break;

            case "CUOTA FIJA MENSUAL":
            case "MONTO PERIODO":
                computedAmount = Math.Round((request.RetentionValue * 2m / 61m) * totalDays, 2, MidpointRounding.AwayFromZero);
                break;

            case "FACTOR DE DESCUENTO":
            case "VSM":
            case "UMA":
                if (request.UmaUmiValue <= 0m)
                    return Result<EmployeeInfonavitScheduleLegacyDto>.Failure("El valor de UMI/UMA debe ser mayor a 0.", "VALIDATION_ERROR");
                computedAmount = Math.Round(((request.RetentionValue * request.UmaUmiValue * 2m) / 61m) * totalDays, 2, MidpointRounding.AwayFromZero);
                break;

            case "PORCENTAJE":
                var sbc = await _dbContext.EmployeeSocialSecurityRecords
                    .AsNoTracking()
                    .IgnoreQueryFilters()
                    .Where(s => s.CompanyId == request.CompanyId && s.EmployeeId == employee.Id && !s.IsDeleted)
                    .Select(s => s.BaseContributionSalarySbc)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sbc <= 0m)
                {
                    sbc = await _dbContext.EmployeeEmploymentRecords
                        .AsNoTracking()
                        .IgnoreQueryFilters()
                        .Where(r => r.CompanyId == request.CompanyId && r.EmployeeId == employee.Id && !r.IsDeleted)
                        .Select(r => r.IntegratedDailyWage)
                        .FirstOrDefaultAsync(cancellationToken);
                }

                computedAmount = Math.Round(sbc * (request.RetentionValue / 100m) * totalDays, 2, MidpointRounding.AwayFromZero);
                break;

            default:
                return Result<EmployeeInfonavitScheduleLegacyDto>.Failure(
                    "Tipo de retención INFONAVIT no soportado.",
                    "VALIDATION_ERROR");
        }

        var entity = new EmployeeInfonavitScheduleRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = employee.Id,
            RetentionType = retentionType,
            RetentionValue = request.RetentionValue,
            UmaUmiValue = request.UmaUmiValue,
            StartDateUtc = startDate,
            EndDateUtc = endDate,
            ComputedPeriodAmount = computedAmount,
            GenerationMode = string.IsNullOrWhiteSpace(request.GenerationMode) ? "AUTOMATIC" : request.GenerationMode.Trim().ToUpperInvariant(),
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.EmployeeInfonavitSchedules.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeInfonavitScheduleLegacyDto>.Success(MapInfonavitDto(entity));
    }

    private static EmployeePhoneContactLegacyDto MapPhoneDto(EmployeePhoneContactRecord p) =>
        new(p.Id, p.CompanyId, p.EmployeeId, p.RelationshipId, p.RelationshipName, p.PhoneTypeId, p.PhoneTypeName,
            p.PhoneNumber, p.ClassificationId, p.ClassificationName, p.Comments, p.Status);

    private static EmployeeAccountingAccountLinkDto MapAccountingLinkDto(EmployeeAccountingAccountLink a) =>
        new(a.Id, a.CompanyId, a.EmployeeId, a.AccountingAccountId, a.AccountCode, a.AccountName, a.AccountType, a.Status);

    private static EmployeeInfonavitScheduleLegacyDto MapInfonavitDto(EmployeeInfonavitScheduleRecord s) =>
        new(s.Id, s.CompanyId, s.EmployeeId, s.RetentionType, s.RetentionValue, s.UmaUmiValue, s.StartDateUtc,
            s.EndDateUtc, s.ComputedPeriodAmount, s.GenerationMode, s.Status);
}
