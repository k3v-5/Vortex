using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Application.Features.Payroll.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeService : IEmployeeService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateEmployeeRequest> _createValidator;
    private readonly IValidator<UpdateEmployeeRequest> _updateValidator;
    private readonly IValidator<AddEmployeeIncidentRequest> _incidentValidator;
    private readonly IValidator<CalculatePayrollRequest> _payrollValidator;

    public EmployeeService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateEmployeeRequest> createValidator,
        IValidator<UpdateEmployeeRequest> updateValidator,
        IValidator<AddEmployeeIncidentRequest> incidentValidator,
        IValidator<CalculatePayrollRequest> payrollValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _incidentValidator = incidentValidator;
        _payrollValidator = payrollValidator;
    }

    public async Task<PagedResult<EmployeeSummaryDto>> GetEmployeesAsync(
        string? status = null,
        string? jobTitle = null,
        bool? onlyDrivers = null,
        string? search = null,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.DriverProfile)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "TODAS")
        {
            query = query.Where(e => e.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(jobTitle))
        {
            query = query.Where(e => e.JobTitle.Contains(jobTitle));
        }

        if (onlyDrivers.HasValue && onlyDrivers.Value)
        {
            query = query.Where(e => e.DriverProfile != null && e.DriverProfile.IsDriver);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.FullName.ToLower().Contains(term) ||
                e.EmployeeNumber.ToLower().Contains(term) ||
                e.Rfc.ToLower().Contains(term) ||
                e.Curp.ToLower().Contains(term) ||
                (e.DriverProfile != null && e.DriverProfile.LicenseNumber != null && e.DriverProfile.LicenseNumber.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync(ct);

        var rawItems = await query
            .OrderBy(e => e.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var items = rawItems
            .Select(e => new EmployeeSummaryDto(
                e.Id,
                e.CompanyId,
                e.EmployeeNumber,
                e.FullName,
                e.Rfc,
                e.Curp,
                e.JobTitle,
                e.Employment != null ? e.Employment.Department : "GENERAL",
                e.DriverProfile != null && e.DriverProfile.IsDriver,
                e.DriverProfile != null ? e.DriverProfile.LicenseNumber : null,
                e.DriverProfile != null ? e.DriverProfile.LicenseType : null,
                e.DriverProfile != null ? e.DriverProfile.LicenseExpiryDate : null,
                e.DriverProfile != null && e.DriverProfile.LicenseExpiryDate.HasValue
                    ? (int)(e.DriverProfile.LicenseExpiryDate.Value.Date - now.Date).TotalDays
                    : 0,
                e.Status,
                e.CreatedAtUtc))
            .ToList();

        return new PagedResult<EmployeeSummaryDto>(items, totalCount, page, pageSize);
    }

    public async Task<EmployeeDetailDto?> GetEmployeeByIdAsync(int id, CancellationToken ct = default)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.SocialSecurity)
            .Include(e => e.DriverProfile)
            .Include(e => e.Incidents)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (employee == null) return null;

        return MapToDetailDto(employee);
    }

    private static EmployeeDetailDto MapToDetailDto(Employee e)
    {
        var now = DateTime.UtcNow;
        return new EmployeeDetailDto(
            Id: e.Id,
            CompanyId: e.CompanyId,
            EmployeeNumber: e.EmployeeNumber,
            FirstName: e.FirstName,
            MiddleName: e.MiddleName,
            LastName: e.LastName,
            SecondLastName: e.SecondLastName,
            FullName: e.FullName,
            Nickname: e.Nickname,
            Rfc: e.Rfc,
            Curp: e.Curp,
            BirthDate: e.BirthDate,
            Gender: e.Gender,
            Email: e.Email,
            Phone: e.Phone,
            AddressStreet: e.AddressStreet,
            AddressCity: e.AddressCity,
            AddressState: e.AddressState,
            AddressPostalCode: e.AddressPostalCode,
            JobTitle: e.JobTitle,
            Status: e.Status,
            PhotoUrl: e.PhotoUrl,
            Employment: e.Employment != null ? new EmployeeEmploymentDto(
                e.Employment.HireDate,
                e.Employment.TerminationDate,
                e.Employment.Department,
                e.Employment.Position,
                e.Employment.ContractType,
                e.Employment.ShiftType,
                e.Employment.PaymentFrequency,
                e.Employment.DailySalary,
                e.Employment.MonthlySalary,
                e.Employment.WeeklySalary,
                e.Employment.PayPerKilometerRate,
                e.Employment.BankName,
                e.Employment.BankAccount,
                e.Employment.Clabe) : null,
            SocialSecurity: e.SocialSecurity != null ? new EmployeeSocialSecurityDto(
                e.SocialSecurity.Nss,
                e.SocialSecurity.ImssSalary,
                e.SocialSecurity.Sdi,
                e.SocialSecurity.InfonavitCreditNumber,
                e.SocialSecurity.InfonavitRetentionValue,
                e.SocialSecurity.TaxRegime,
                e.SocialSecurity.FiscalPostalCode) : null,
            DriverProfile: e.DriverProfile != null ? new EmployeeDriverProfileDto(
                e.DriverProfile.IsDriver,
                e.DriverProfile.LicenseNumber,
                e.DriverProfile.LicenseType,
                e.DriverProfile.LicenseExpiryDate,
                e.DriverProfile.MedicalCertificateExpiry,
                e.DriverProfile.AssignedUnitId,
                e.DriverProfile.AssignedUnitPlate,
                e.DriverProfile.DriverCategory,
                e.DriverProfile.DoubleArticulatedCertified,
                e.DriverProfile.DangerousGoodsCertified,
                e.DriverProfile.YearsOfExperience,
                e.DriverProfile.LicenseExpiryDate.HasValue ? (int)(e.DriverProfile.LicenseExpiryDate.Value.Date - now.Date).TotalDays : 0,
                e.DriverProfile.IsLicenseValid(now),
                e.DriverProfile.IsMedicalCertificateValid(now)) : null,
            Incidents: e.Incidents.Select(i => new EmployeeIncidentDto(
                i.Id,
                i.IncidentType,
                i.StartDate,
                i.EndDate,
                i.DaysCount,
                i.Comments,
                i.DeductionOrBonusAmount,
                i.IsApproved,
                i.ApprovedBy,
                i.ApprovedAtUtc)).ToList(),
            CreatedAtUtc: e.CreatedAtUtc,
            CreatedBy: e.CreatedBy);
    }
}
