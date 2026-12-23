namespace Vortex.Application.Features.Payroll.DTOs;

public record EmployeeSummaryDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string FullName,
    string Rfc,
    string Curp,
    string JobTitle,
    string Department,
    bool IsDriver,
    string? LicenseNumber,
    string? LicenseType,
    DateTime? LicenseExpiryDate,
    int DaysUntilExpiry,
    string Status,
    DateTime CreatedAtUtc);

public record EmployeeEmploymentDto(
    DateTime HireDate,
    DateTime? TerminationDate,
    string Department,
    string Position,
    string ContractType,
    string ShiftType,
    string PaymentFrequency,
    decimal DailySalary,
    decimal MonthlySalary,
    decimal WeeklySalary,
    decimal PayPerKilometerRate,
    string BankName,
    string BankAccount,
    string Clabe);

public record EmployeeSocialSecurityDto(
    string Nss,
    decimal ImssSalary,
    decimal Sdi,
    string? InfonavitCreditNumber,
    decimal InfonavitRetentionValue,
    string TaxRegime,
    string FiscalPostalCode);

public record EmployeeDriverProfileDto(
    bool IsDriver,
    string? LicenseNumber,
    string? LicenseType,
    DateTime? LicenseExpiryDate,
    DateTime? MedicalCertificateExpiry,
    int? AssignedUnitId,
    string? AssignedUnitPlate,
    string DriverCategory,
    bool DoubleArticulatedCertified,
    bool DangerousGoodsCertified,
    int YearsOfExperience,
    int DaysUntilExpiry,
    bool IsLicenseValid,
    bool IsMedicalValid);

public record EmployeeIncidentDto(
    int Id,
    string IncidentType,
    DateTime StartDate,
    DateTime EndDate,
    int DaysCount,
    string Comments,
    decimal DeductionOrBonusAmount,
    bool IsApproved,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc);

public record EmployeeDetailDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string FullName,
    string? Nickname,
    string Rfc,
    string Curp,
    DateTime? BirthDate,
    string Gender,
    string Email,
    string Phone,
    string AddressStreet,
    string AddressCity,
    string AddressState,
    string AddressPostalCode,
    string JobTitle,
    string Status,
    string? PhotoUrl,
    EmployeeEmploymentDto? Employment,
    EmployeeSocialSecurityDto? SocialSecurity,
    EmployeeDriverProfileDto? DriverProfile,
    List<EmployeeIncidentDto> Incidents,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateEmployeeRequest(
    int CompanyId,
    string EmployeeNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string Rfc,
    string Curp,
    string JobTitle,
    string Email,
    string Phone,
    string? AddressStreet,
    string? AddressCity,
    string? AddressState,
    string? AddressPostalCode,

    string? Department,
    string? Position,
    decimal? DailySalary,
    decimal? WeeklySalary,
    decimal? PayPerKilometerRate,
    string? BankName,
    string? BankAccount,
    string? Clabe,

    string? Nss,
    decimal? ImssSalary,
    decimal? Sdi,
    string? InfonavitCreditNumber,
    string? FiscalPostalCode,

    bool IsDriver = false,
    string? LicenseNumber = null,
    string? LicenseType = null,
    DateTime? LicenseExpiryDate = null,
    DateTime? MedicalCertificateExpiry = null,
    string? DriverCategory = null,
    bool DoubleArticulatedCertified = false,
    bool DangerousGoodsCertified = false,
    int YearsOfExperience = 0);

public record UpdateEmployeeRequest(
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string JobTitle,
    string Email,
    string Phone,
    string AddressStreet,
    string AddressCity,
    string AddressState,
    string AddressPostalCode,
    string Status);

public record AddEmployeeIncidentRequest(
    string IncidentType,
    DateTime StartDate,
    DateTime EndDate,
    int DaysCount,
    string Comments,
    decimal DeductionOrBonusAmount,
    bool IsApproved = false);

public record LicenseExpiryAlertDto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    string JobTitle,
    string? LicenseNumber,
    string? LicenseType,
    DateTime? LicenseExpiryDate,
    DateTime? MedicalCertificateExpiry,
    int DaysUntilExpiry,
    string Severity); 

public record CalculatePayrollRequest(
    int EmployeeId,
    decimal KilometersTraveled,
    bool IsDoubleArticulated = false,
    int UnjustifiedAbsences = 0);

public record PayrollCalculationResultDto(
    int EmployeeId,
    string EmployeeName,
    decimal BaseSalary,
    decimal KilometersPay,
    decimal DoubleArticulatedBonus,
    decimal PunctualityBonus,
    decimal Deductions,
    decimal NetPay,
    string PolicyApplied,
    string Notes);

public record OperatorEligibilityDto(
    int EmployeeId,
    string EmployeeName,
    bool IsEligible,
    string Message,
    int DaysUntilLicenseExpiry,
    string? LicenseType);
