using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeService
{
    public async Task<List<LicenseExpiryAlertDto>> GetLicensesExpiringSoonAsync(int daysThreshold = 60, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var employees = await _context.Employees
            .AsNoTracking()
            .Include(e => e.DriverProfile)
            .Where(e => e.Status == "ACTIVO" && e.DriverProfile != null && e.DriverProfile.IsDriver && e.DriverProfile.LicenseExpiryDate != null)
            .ToListAsync(ct);

        var list = new List<LicenseExpiryAlertDto>();

        foreach (var emp in employees)
        {
            var profile = emp.DriverProfile!;
            var daysRemaining = (int)(profile.LicenseExpiryDate!.Value.Date - now.Date).TotalDays;

            if (daysRemaining <= daysThreshold)
            {
                string severity;
                if (daysRemaining < 0)
                    severity = "CRITICO_VENCIDO";
                else if (daysRemaining < 30)
                    severity = "ALERTA_30_DIAS";
                else if (daysRemaining < 60)
                    severity = "PRECAUCION_60_DIAS";
                else
                    severity = "VIGENTE";

                list.Add(new LicenseExpiryAlertDto(
                    EmployeeId: emp.Id,
                    EmployeeNumber: emp.EmployeeNumber,
                    FullName: emp.FullName,
                    JobTitle: emp.JobTitle,
                    LicenseNumber: profile.LicenseNumber,
                    LicenseType: profile.LicenseType,
                    LicenseExpiryDate: profile.LicenseExpiryDate,
                    MedicalCertificateExpiry: profile.MedicalCertificateExpiry,
                    DaysUntilExpiry: daysRemaining,
                    Severity: severity));
            }
        }

        return list.OrderBy(x => x.DaysUntilExpiry).ToList();
    }

    public async Task<Result<PayrollCalculationResultDto>> CalculateDriverPayrollAsync(CalculatePayrollRequest request, CancellationToken ct = default)
    {
        var valResult = await _payrollValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
        {
            return Result<PayrollCalculationResultDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.DriverProfile)
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, ct);

        if (employee == null)
        {
            return Result<PayrollCalculationResultDto>.Failure($"No se encontró el trabajador con ID {request.EmployeeId}.");
        }

        var policy = _policyProvider.GetPolicy<IPayrollPolicy>(employee.CompanyId);

        var calcResult = policy.CalculateDriverTripPay(
            employee,
            request.KilometersTraveled,
            request.IsDoubleArticulated,
            request.UnjustifiedAbsences);

        if (!calcResult.IsSuccess)
        {
            return Result<PayrollCalculationResultDto>.Failure(calcResult.Error!);
        }

        var r = calcResult.Value!;
        return Result<PayrollCalculationResultDto>.Success(new PayrollCalculationResultDto(
            EmployeeId: employee.Id,
            EmployeeName: employee.FullName,
            BaseSalary: r.BaseSalary,
            KilometersPay: r.KilometersPay,
            DoubleArticulatedBonus: r.DoubleArticulatedBonus,
            PunctualityBonus: r.PunctualityBonus,
            Deductions: r.Deductions,
            NetPay: r.NetPay,
            PolicyApplied: r.PolicyApplied,
            Notes: r.Notes));
    }

    public async Task<OperatorEligibilityDto> ValidateDriverEligibilityAsync(int employeeId, DateTime? dispatchDate = null, CancellationToken ct = default)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.DriverProfile)
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee == null)
        {
            return new OperatorEligibilityDto(employeeId, "DESCONOCIDO", false, "Trabajador no encontrado.", 0, null);
        }

        var date = dispatchDate ?? DateTime.UtcNow;
        var policy = _policyProvider.GetPolicy<IPayrollPolicy>(employee.CompanyId);

        var result = policy.ValidateOperatorEligibility(employee, date);
        var days = employee.DriverProfile?.LicenseExpiryDate.HasValue == true
            ? (int)(employee.DriverProfile.LicenseExpiryDate.Value.Date - date.Date).TotalDays
            : -999;

        return new OperatorEligibilityDto(
            EmployeeId: employee.Id,
            EmployeeName: employee.FullName,
            IsEligible: result.IsSuccess,
            Message: result.IsSuccess ? "Operador legal y técnicamente apto para despacho." : result.Error ?? "No apto.",
            DaysUntilLicenseExpiry: days,
            LicenseType: employee.DriverProfile?.LicenseType);
    }
}
