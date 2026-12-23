using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    private static readonly Regex StrictAccountDigitsRegex = new(@"^\d{1,20}$", RegexOptions.Compiled);

    public async Task<Result<EmployeeExtendedLegacyProfileDto>> GetEmployeeExtendedProfileLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<EmployeeExtendedLegacyProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, cancellationToken);

        if (employee is null)
            return Result<EmployeeExtendedLegacyProfileDto>.Failure($"No existe el trabajador con ID {employeeId}.", "NOT_FOUND");

        var employment = await _dbContext.EmployeeEmploymentRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.EmployeeId == employeeId && !r.IsDeleted, cancellationToken);

        var profile = await _dbContext.EmployeeLegacyProfiles
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.EmployeeId == employeeId && !p.IsDeleted, cancellationToken);

        return Result<EmployeeExtendedLegacyProfileDto>.Success(BuildExtendedProfileDto(employee, employment, profile));
    }

    public async Task<Result<EmployeeExtendedLegacyProfileDto>> SaveEmployeeExtendedProfileLegacyAsync(
        SaveEmployeeExtendedLegacyProfileRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeeExtendedLegacyProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _dbContext.EmployeeMasters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (employee is null)
            return Result<EmployeeExtendedLegacyProfileDto>.Failure($"No existe el trabajador con ID {request.EmployeeId}.", "NOT_FOUND");

        var socialSecurity = await _dbContext.EmployeeSocialSecurityRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.EmployeeId == employee.Id && !s.IsDeleted, cancellationToken);

        if (!request.ExcludeFromImssIsrSettlement && string.IsNullOrWhiteSpace(socialSecurity?.SocialSecurityNumber))
        {
            return Result<EmployeeExtendedLegacyProfileDto>.Failure(
                "El número se seguro social es requerido. Favor de verificar la información capturada",
                "VALIDATION_ERROR");
        }

        int bonusDays = 0;
        int vacationPct = 0;
        if (request.UseIndependentSeniorityTable)
        {
            if (!string.IsNullOrWhiteSpace(request.IndependentYearEndBonusDaysText)
                && !int.TryParse(request.IndependentYearEndBonusDaysText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out bonusDays))
            {
                return Result<EmployeeExtendedLegacyProfileDto>.Failure("Días Aguinaldo debe ser un número entero.", "VALIDATION_ERROR");
            }

            if (!string.IsNullOrWhiteSpace(request.IndependentVacationBonusPercentageText)
                && !int.TryParse(request.IndependentVacationBonusPercentageText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out vacationPct))
            {
                return Result<EmployeeExtendedLegacyProfileDto>.Failure("Prima Vacacional % debe ser un número entero.", "VALIDATION_ERROR");
            }

            if (bonusDays <= 0 && vacationPct <= 0)
            {
                return Result<EmployeeExtendedLegacyProfileDto>.Failure(
                    "Debe capturar Días Aguinaldo o Prima Vacacional % con valor mayor a 0.",
                    "VALIDATION_ERROR");
            }
        }

        string? normalizedCard = string.IsNullOrWhiteSpace(request.CardNumber)
            ? null
            : request.CardNumber.Replace("-", string.Empty).Replace(" ", string.Empty).Trim();

        if (!string.IsNullOrEmpty(normalizedCard) && (normalizedCard.Length < 16 || !normalizedCard.All(char.IsDigit)))
        {
            return Result<EmployeeExtendedLegacyProfileDto>.Failure("Favor de utilizar un número de tarjeta válido", "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var profile = await _dbContext.EmployeeLegacyProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.EmployeeId == employee.Id && !p.IsDeleted, cancellationToken);

        if (profile is null)
        {
            profile = new EmployeeLegacyProfileRecord
            {
                CompanyId = request.CompanyId,
                EmployeeId = employee.Id,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.EmployeeLegacyProfiles.Add(profile);
        }

        profile.SubWorkerTypeId = request.SubWorkerTypeId;
        profile.CanacarPositionId = request.CanacarPositionId;
        profile.OperatorTripCostCategoryId = request.OperatorTripCostCategoryId;
        profile.FleetOwnerId = request.FleetOwnerId;
        profile.WorkAreaId = request.WorkAreaId;
        profile.BusinessLineId = request.BusinessLineId;
        profile.AssociatedPayrollId = request.AssociatedPayrollId;
        profile.WeeklyGuaranteedWage = request.WeeklyGuaranteedWage;
        profile.NfWeeklySalary = request.NfWeeklySalary;
        profile.IsNominaNf = request.IsNominaNf;
        profile.UseInverseWeeklySalaryCalc = request.UseInverseWeeklySalaryCalc;
        profile.ExcludeFromImssIsrSettlement = request.ExcludeFromImssIsrSettlement;
        profile.PayPerKilometer = request.PayPerKilometer;
        profile.PayCash = request.PayCash;
        profile.SettlementDays = request.SettlementDays;
        profile.LoadedPrimaryMileRate = request.LoadedPrimaryMileRate;
        profile.EmptyPrimaryMileRate = request.EmptyPrimaryMileRate;
        profile.LoadedTeamMileRate = request.LoadedTeamMileRate;
        profile.EmptyTeamMileRate = request.EmptyTeamMileRate;
        profile.SalaryCurrency = string.IsNullOrWhiteSpace(request.SalaryCurrency) ? "MXN" : request.SalaryCurrency.Trim().ToUpperInvariant();
        profile.SdiCurrency = string.IsNullOrWhiteSpace(request.SdiCurrency) ? "MXN" : request.SdiCurrency.Trim().ToUpperInvariant();
        profile.ImssWorkerType = request.ImssWorkerType;
        profile.ImssSalaryType = request.ImssSalaryType;
        profile.ManualSbcEntry = request.ManualSbcEntry;
        profile.SbcType = string.IsNullOrWhiteSpace(request.SbcType) ? "FIJO" : request.SbcType.Trim().ToUpperInvariant();
        profile.TransportFigureCode = string.IsNullOrWhiteSpace(request.TransportFigureCode) ? "01" : request.TransportFigureCode.Trim();
        profile.SavingsBoxPercentage = request.SavingsBoxPercentage;
        if (!string.IsNullOrEmpty(normalizedCard))
        {
            profile.CardNumberMasked = SecurityHelper.MaskSensitiveData(normalizedCard, 4, 4);
            profile.CardLast4 = normalizedCard[^4..];
        }
        profile.UnionFee = request.UnionFee;
        profile.IsRehireable = request.IsRehireable;
        profile.VacationSeniorityDate = request.VacationSeniorityDate;
        profile.UseIndependentSeniorityTable = request.UseIndependentSeniorityTable;
        profile.IndependentYearEndBonusDays = bonusDays;
        profile.IndependentVacationBonusPercentage = vacationPct;
        if (!string.IsNullOrWhiteSpace(request.IdentificationPdfName))
        {
            profile.IdentificationPdfName = SecurityHelper.SanitizeFileName(request.IdentificationPdfName);
            profile.HasIdentificationPdf = true;
        }
        if (!string.IsNullOrWhiteSpace(request.LicensePdfName))
        {
            profile.LicensePdfName = SecurityHelper.SanitizeFileName(request.LicensePdfName);
            profile.HasLicensePdf = true;
        }
        profile.Status = "ACTIVO";
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetEmployeeExtendedProfileLegacyAsync(request.CompanyId, employee.Id, cancellationToken);
    }

    public async Task<Result<string>> DeleteEmployeeWithTripGuardLegacyAsync(
        int companyId,
        int employeeId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var employee = await _dbContext.EmployeeMasters
            .Include(e => e.EmploymentRecord)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, cancellationToken);

        if (employee is null)
            return Result<string>.Failure($"No existe el trabajador con ID {employeeId}.", "NOT_FOUND");

        bool hasPendingOrders = await _dbContext.AssignmentOrders
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(o => o.CompanyId == companyId && !o.IsDeleted
                && o.Resources != null && o.Resources.PrimaryDriverId == employeeId
                && o.Status != "CANCELADO" && o.Status != "LIQUIDADO"
                && o.Status != "FINALIZADO" && o.Status != "CERRADO", cancellationToken);

        bool hasOpenAdvances = await _dbContext.DriverTravelAdvances
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(a => a.CompanyId == companyId && !a.IsDeleted
                && a.OperatorEmployeeId == employeeId
                && a.Status != DriverAdvanceStatus.LIQUIDADO
                && a.Status != DriverAdvanceStatus.CANCELADO, cancellationToken);

        if (hasPendingOrders || hasOpenAdvances)
            return Result<string>.Failure("No se puede eliminar operador, tiene viajes pendientes", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        employee.EmploymentStatus = "TERMINATED";
        employee.IsDeleted = true;
        employee.DeletedBy = actor;
        employee.DeletedAtUtc = now;

        if (employee.EmploymentRecord is not null)
        {
            employee.EmploymentRecord.TerminationDate ??= now;
            employee.EmploymentRecord.TerminationReason ??= "BAJA OPERATIVA";
            employee.EmploymentRecord.IsDeleted = true;
            employee.EmploymentRecord.DeletedBy = actor;
            employee.EmploymentRecord.DeletedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Trabajador eliminado correctamente.");
    }

    private static EmployeeExtendedLegacyProfileDto BuildExtendedProfileDto(
        EmployeeMaster employee,
        EmployeeEmploymentRecord? employment,
        EmployeeLegacyProfileRecord? profile)
    {
        var baseDate = (profile?.VacationSeniorityDate ?? employment?.OriginalHireDate ?? employment?.HireDate ?? DateTime.UtcNow.Date).Date;
        var today = DateTime.UtcNow.Date;
        int years = today.Year - baseDate.Year;
        if (today < baseDate.AddYears(years)) years--;
        if (years < 0) years = 0;
        var days = Math.Max(0, (today - baseDate.AddYears(years)).Days);

        return new EmployeeExtendedLegacyProfileDto(
            profile?.Id ?? 0,
            employee.CompanyId,
            employee.Id,
            employee.EmployeeNumber,
            employee.FullName,
            employee.EmploymentStatus,
            profile?.SubWorkerTypeId,
            profile?.CanacarPositionId,
            profile?.OperatorTripCostCategoryId,
            profile?.FleetOwnerId,
            profile?.WorkAreaId,
            profile?.BusinessLineId,
            profile?.AssociatedPayrollId,
            profile?.WeeklyGuaranteedWage ?? 0m,
            profile?.NfWeeklySalary ?? 0m,
            profile?.IsNominaNf ?? false,
            profile?.UseInverseWeeklySalaryCalc ?? false,
            profile?.ExcludeFromImssIsrSettlement ?? false,
            profile?.PayPerKilometer ?? false,
            profile?.PayCash ?? false,
            profile?.SettlementDays ?? 0,
            profile?.LoadedPrimaryMileRate ?? 0m,
            profile?.EmptyPrimaryMileRate ?? 0m,
            profile?.LoadedTeamMileRate ?? 0m,
            profile?.EmptyTeamMileRate ?? 0m,
            profile?.SalaryCurrency ?? "MXN",
            profile?.SdiCurrency ?? "MXN",
            profile?.ImssWorkerType ?? 1,
            profile?.ImssSalaryType ?? 0,
            profile?.ManualSbcEntry ?? false,
            profile?.SbcType ?? "FIJO",
            profile?.TransportFigureCode ?? "01",
            profile?.SavingsBoxPercentage ?? 0m,
            profile?.CardNumberMasked,
            profile?.CardLast4,
            profile?.UnionFee ?? 0m,
            profile?.IsRehireable ?? true,
            profile?.VacationSeniorityDate,
            profile?.UseIndependentSeniorityTable ?? false,
            profile?.IndependentYearEndBonusDays ?? 0,
            profile?.IndependentVacationBonusPercentage ?? 0,
            years,
            days,
            $"Años: {years} Dias: {days}",
            profile?.HasPhoto ?? false,
            profile?.HasPersonalPhoto ?? false,
            profile?.HasIdentificationPdf ?? false,
            profile?.HasLicensePhoto ?? false,
            profile?.HasLicensePdf ?? false,
            profile?.Status ?? "ACTIVO");
    }
}
