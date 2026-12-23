using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<EmployeeAddressDto>> UpdateEmployeeAddressAsync(UpdateEmployeeAddressRequest request, CancellationToken cancellationToken = default)
    {
        var address = await _dbContext.EmployeeAddresses
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.EmployeeId == request.EmployeeId && !a.IsDeleted, cancellationToken);

        if (address == null)
        {
            address = new EmployeeAddress
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _dbContext.EmployeeAddresses.Add(address);
        }

        address.Street = request.Street;
        address.ExternalNumber = request.ExternalNumber;
        address.InternalNumber = request.InternalNumber;
        address.Neighborhood = request.Neighborhood;
        address.Locality = request.Locality;
        address.Municipality = request.Municipality;
        address.State = request.State;
        address.Country = request.Country;
        address.PostalCode = request.PostalCode;
        address.Latitude = request.Latitude;
        address.Longitude = request.Longitude;
        address.HomePhone = request.HomePhone;
        address.MobilePhone = request.MobilePhone;
        address.PersonalEmail = request.PersonalEmail;
        address.WorkEmail = request.WorkEmail;
        address.EmergencyContactName = request.EmergencyContactName;
        address.EmergencyContactPhone = request.EmergencyContactPhone;
        address.EmergencyContactRelationship = request.EmergencyContactRelationship;
        address.UpdatedAtUtc = DateTime.UtcNow;
        address.UpdatedBy = "RRHH_USER";

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeAddressDto>.Success(new EmployeeAddressDto(
            address.Id, address.CompanyId, address.EmployeeId, address.Street, address.ExternalNumber,
            address.InternalNumber, address.Neighborhood, address.Locality, address.Municipality,
            address.State, address.Country, address.PostalCode, address.Latitude, address.Longitude,
            address.HomePhone, address.MobilePhone, address.PersonalEmail, address.WorkEmail,
            address.EmergencyContactName, address.EmergencyContactPhone, address.EmergencyContactRelationship
        ));
    }

    public async Task<Result<EmployeeEmploymentRecordDto>> UpdateEmploymentRecordAsync(UpdateEmployeeEmploymentRecordRequest request, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.EmployeeEmploymentRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.EmployeeId == request.EmployeeId && !r.IsDeleted, cancellationToken);

        if (record == null)
        {
            record = new EmployeeEmploymentRecord
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _dbContext.EmployeeEmploymentRecords.Add(record);
        }

        record.ContractType = request.ContractType;
        record.HireDate = request.HireDate;
        record.OriginalHireDate = request.OriginalHireDate ?? record.OriginalHireDate;
        record.DailyWage = request.DailyWage;
        record.IntegratedDailyWage = request.IntegratedDailyWage;
        record.MonthlyWage = request.DailyWage * 30;
        record.PaymentFrequency = request.PaymentFrequency;
        record.WorkShift = request.WorkShift;
        record.WorkScheduleNotes = request.WorkScheduleNotes;
        record.WorkLocationOrYard = request.WorkLocationOrYard;
        record.JobDescription = request.JobDescription;
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = "RRHH_USER";

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeEmploymentRecordDto>.Success(new EmployeeEmploymentRecordDto(
            record.Id, record.CompanyId, record.EmployeeId, record.ContractType, record.HireDate,
            record.OriginalHireDate, record.TerminationDate, record.LastRehireDate, record.TerminationReason,
            record.ProbationDays, record.DailyWage, record.IntegratedDailyWage, record.MonthlyWage,
            record.PaymentFrequency, record.WorkShift, record.WorkScheduleNotes, record.WorkLocationOrYard,
            record.JobDescription
        ));
    }

    public async Task<Result<EmployeeSocialSecurityDto>> UpdateSocialSecurityAsync(UpdateEmployeeSocialSecurityRequest request, CancellationToken cancellationToken = default)
    {
        var ss = await _dbContext.EmployeeSocialSecurityRecords
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.EmployeeId == request.EmployeeId && !s.IsDeleted, cancellationToken);

        if (ss == null)
        {
            ss = new EmployeeSocialSecurityRecord
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };
            _dbContext.EmployeeSocialSecurityRecords.Add(ss);
        }

        ss.SocialSecurityNumber = request.SocialSecurityNumber;
        ss.BaseContributionSalarySbc = request.BaseContributionSalarySbc;
        ss.EmployerRegistrationNumber = request.EmployerRegistrationNumber;
        ss.ImssClinicNumber = request.ImssClinicNumber;
        ss.ImssDelegation = request.ImssDelegation;
        ss.ImssSubDelegation = request.ImssSubDelegation;
        ss.ImssRegistrationDate = request.ImssRegistrationDate;
        ss.HasInfonavitCredit = request.HasInfonavitCredit;
        ss.InfonavitCreditNumber = request.InfonavitCreditNumber;
        ss.InfonavitDiscountType = request.InfonavitDiscountType;
        ss.InfonavitDiscountFactor = request.InfonavitDiscountFactor;
        ss.SatTaxRegimeCode = request.SatTaxRegimeCode;
        ss.UpdatedAtUtc = DateTime.UtcNow;
        ss.UpdatedBy = "RRHH_USER";

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeSocialSecurityDto>.Success(new EmployeeSocialSecurityDto(
            ss.Id, ss.CompanyId, ss.EmployeeId, ss.SocialSecurityNumber, ss.BaseContributionSalarySbc,
            ss.EmployerRegistrationNumber, ss.ImssClinicNumber, ss.ImssDelegation, ss.ImssSubDelegation,
            ss.ImssRegistrationDate, ss.HasInfonavitCredit, ss.InfonavitCreditNumber, ss.InfonavitDiscountType,
            ss.InfonavitDiscountFactor, ss.SatTaxRegimeCode, ss.SatContractTypeCode, ss.SatJornadaTypeCode
        ));
    }

    public async Task<Result<EmployeeDriverLicenseDto>> CreateDriverLicenseAsync(RegisterDriverLicenseRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _dbContext.EmployeeMasters
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);
        if (employee == null)
        {
            return Result<EmployeeDriverLicenseDto>.Failure($"No existe el trabajador con ID {request.EmployeeId}.");
        }

        var policy = _policyProvider.GetPolicy<IWorkforcePolicy>(request.CompanyId);

        var isMedicalValid = policy.IsMedicalCertificateValid(request.MedicalCertificateExpirationDate);
        if (policy.RequiresMandatoryBackgroundCheck && !isMedicalValid)
        {
            return Result<EmployeeDriverLicenseDto>.Failure("Bajo la política estricta de seguridad, el examen psicofísico médico de la SICT debe estar 100% vigente.");
        }

        var license = new EmployeeDriverLicense
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            LicenseNumber = request.LicenseNumber,
            LicenseType = request.LicenseType,
            IssueDate = request.IssueDate,
            ExpirationDate = request.ExpirationDate,
            IssuingAuthority = request.IssuingAuthority,
            EndorsementHazMat = request.EndorsementHazMat,
            EndorsementDoubleArticulated = request.EndorsementDoubleArticulated,
            MedicalCertificateNumber = request.MedicalCertificateNumber,
            MedicalCertificateExpirationDate = request.MedicalCertificateExpirationDate,
            IsSuspended = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SAFETY_AUDITOR"
        };

        _dbContext.EmployeeDriverLicenses.Add(license);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var isExpired = license.ExpirationDate < DateTime.UtcNow.Date;
        var isMedExpired = license.MedicalCertificateExpirationDate.HasValue && license.MedicalCertificateExpirationDate.Value < DateTime.UtcNow.Date;

        return Result<EmployeeDriverLicenseDto>.Success(new EmployeeDriverLicenseDto(
            license.Id, license.CompanyId, license.EmployeeId, license.LicenseNumber, license.LicenseType,
            license.IssueDate, license.ExpirationDate, license.IssuingAuthority, license.EndorsementHazMat,
            license.EndorsementDoubleArticulated, license.MedicalCertificateNumber, license.MedicalCertificateExpirationDate,
            license.IsSuspended, license.SuspensionNotes, isExpired, isMedExpired
        ));
    }

    public async Task<Result<EmployeeBankAccountDto>> CreateBankAccountAsync(RegisterEmployeeBankAccountRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.EmployeeMasters
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);
        if (!exists)
        {
            return Result<EmployeeBankAccountDto>.Failure($"No existe el trabajador con ID {request.EmployeeId}.");
        }

        if (request.IsPrimaryPayrollAccount)
        {
            var existingAccounts = await _dbContext.EmployeeBankAccounts
                .Where(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var acc in existingAccounts)
            {
                acc.IsPrimaryPayrollAccount = false;
            }
        }

        var bankAccount = new EmployeeBankAccount
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            BankId = request.BankId,
            BankName = request.BankName,
            AccountNumber = request.AccountNumber,
            ClabeNumber = request.ClabeNumber,
            DebitCardNumber = request.DebitCardNumber,
            AccountingAccountCode = request.AccountingAccountCode ?? "2105-001-001",
            IsPrimaryPayrollAccount = request.IsPrimaryPayrollAccount,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TREASURY_USER"
        };

        _dbContext.EmployeeBankAccounts.Add(bankAccount);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeBankAccountDto>.Success(new EmployeeBankAccountDto(
            bankAccount.Id, bankAccount.CompanyId, bankAccount.EmployeeId, bankAccount.BankId,
            bankAccount.BankName, bankAccount.AccountNumber, bankAccount.ClabeNumber,
            bankAccount.DebitCardNumber, bankAccount.AccountingAccountCode,
            bankAccount.IsPrimaryPayrollAccount, bankAccount.IsActive
        ));
    }
}
