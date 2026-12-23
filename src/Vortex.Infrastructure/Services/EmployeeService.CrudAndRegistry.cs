using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeService
{
    public async Task<Result<EmployeeDetailDto>> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken ct = default)
    {
        var valResult = await _createValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
        {
            return Result<EmployeeDetailDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var duplicate = await _context.Employees
            .AnyAsync(e => e.CompanyId == request.CompanyId && (e.EmployeeNumber == request.EmployeeNumber || e.Rfc == request.Rfc.ToUpper()), ct);

        if (duplicate)
        {
            return Result<EmployeeDetailDto>.Failure($"Ya existe un trabajador registrado con el número de nómina '{request.EmployeeNumber}' o RFC '{request.Rfc}' en esta empresa.");
        }

        var employee = new Employee(
            id: 0,
            companyId: request.CompanyId,
            employeeNumber: request.EmployeeNumber,
            firstName: request.FirstName,
            middleName: request.MiddleName,
            lastName: request.LastName,
            secondLastName: request.SecondLastName,
            rfc: request.Rfc,
            curp: request.Curp,
            jobTitle: request.JobTitle,
            email: request.Email,
            phone: request.Phone,
            status: "ACTIVO");

        if (!string.IsNullOrWhiteSpace(request.AddressStreet))
        {
            employee.UpdatePersonalInfo(
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.SecondLastName,
                request.Email,
                request.Phone,
                request.AddressStreet,
                request.AddressCity ?? string.Empty,
                request.AddressState ?? string.Empty,
                request.AddressPostalCode ?? string.Empty);
        }

        var employment = new EmployeeEmployment(
            employeeId: 0,
            hireDate: DateTime.UtcNow,
            department: request.Department ?? "OPERACIONES",
            position: request.Position ?? request.JobTitle,
            contractType: "INDETERMINADO",
            shiftType: "DIURNA",
            paymentFrequency: "SEMANAL",
            dailySalary: request.DailySalary ?? 500.00m,
            monthlySalary: (request.DailySalary ?? 500.00m) * 30,
            weeklySalary: request.WeeklySalary ?? ((request.DailySalary ?? 500.00m) * 7),
            payPerKilometerRate: request.PayPerKilometerRate ?? 2.50m,
            bankName: request.BankName ?? "BBVA",
            bankAccount: request.BankAccount ?? string.Empty,
            clabe: request.Clabe ?? string.Empty);
        employee.SetEmployment(employment);

        var socialSecurity = new EmployeeSocialSecurity(
            employeeId: 0,
            nss: request.Nss ?? "12345678901",
            imssSalary: request.ImssSalary ?? (request.DailySalary ?? 500.00m),
            sdi: request.Sdi ?? ((request.DailySalary ?? 500.00m) * 1.0452m),
            infonavitCreditNumber: request.InfonavitCreditNumber,
            infonavitRetentionValue: 0.00m,
            taxRegime: "605",
            fiscalPostalCode: request.FiscalPostalCode ?? request.AddressPostalCode ?? "64000");
        employee.SetSocialSecurity(socialSecurity);

        if (request.IsDriver || request.JobTitle.ToUpperInvariant().Contains("OPERADOR"))
        {
            var driverProfile = new EmployeeDriverProfile(
                employeeId: 0,
                isDriver: true,
                licenseNumber: request.LicenseNumber,
                licenseType: request.LicenseType ?? "FEDERAL_B",
                licenseExpiryDate: request.LicenseExpiryDate ?? DateTime.UtcNow.AddMonths(12),
                medicalCertificateExpiry: request.MedicalCertificateExpiry ?? DateTime.UtcNow.AddMonths(12),
                assignedUnitId: null,
                driverCategory: request.DriverCategory ?? "FULL",
                doubleArticulatedCertified: request.DoubleArticulatedCertified,
                dangerousGoodsCertified: request.DangerousGoodsCertified,
                yearsOfExperience: request.YearsOfExperience);
            employee.SetDriverProfile(driverProfile);
        }

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(ct);

        return Result<EmployeeDetailDto>.Success(MapToDetailDto(employee));
    }

    public async Task<Result<EmployeeDetailDto>> UpdateEmployeeAsync(int id, UpdateEmployeeRequest request, CancellationToken ct = default)
    {
        var valResult = await _updateValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
        {
            return Result<EmployeeDetailDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var employee = await _context.Employees
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .Include(e => e.DriverProfile)
            .Include(e => e.Incidents)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (employee == null)
        {
            return Result<EmployeeDetailDto>.Failure($"No se encontró el trabajador con ID {id}.");
        }

        employee.UpdatePersonalInfo(
            request.FirstName,
            request.MiddleName,
            request.LastName,
            request.SecondLastName,
            request.Email,
            request.Phone,
            request.AddressStreet,
            request.AddressCity,
            request.AddressState,
            request.AddressPostalCode);

        employee.SetStatus(request.Status, "USER_UPDATE");

        await _context.SaveChangesAsync(ct);
        return Result<EmployeeDetailDto>.Success(MapToDetailDto(employee));
    }

    public async Task<Result<EmployeeDetailDto>> CreateIncidentAsync(int employeeId, AddEmployeeIncidentRequest request, CancellationToken ct = default)
    {
        var valResult = await _incidentValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
        {
            return Result<EmployeeDetailDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var employee = await _context.Employees
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .Include(e => e.DriverProfile)
            .Include(e => e.Incidents)
            .FirstOrDefaultAsync(e => e.Id == employeeId, ct);

        if (employee == null)
        {
            return Result<EmployeeDetailDto>.Failure($"No se encontró el trabajador con ID {employeeId}.");
        }

        var incident = new EmployeeIncident(
            id: 0,
            employeeId: employeeId,
            incidentType: request.IncidentType,
            startDate: request.StartDate,
            endDate: request.EndDate,
            daysCount: request.DaysCount,
            comments: request.Comments,
            deductionOrBonusAmount: request.DeductionOrBonusAmount,
            isApproved: request.IsApproved,
            approvedBy: request.IsApproved ? "RH_AUTORIZADOR" : null);

        employee.AddIncident(incident);
        await _context.SaveChangesAsync(ct);

        return Result<EmployeeDetailDto>.Success(MapToDetailDto(employee));
    }
}
