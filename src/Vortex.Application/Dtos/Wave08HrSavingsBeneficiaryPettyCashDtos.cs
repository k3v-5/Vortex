using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TerminateWorkerWave08Request(
    int CompanyId,
    int EmployeeId,
    int TerminationCauseId,
    DateTime TerminationDate,
    bool HasActiveSubordinatesOverride = false,
    string Notes = "",
    string PerformedBy = "SYSTEM");

public record TerminateWorkerWave08Response(
    int TerminationRequestId,
    string Folio,
    int EmployeeId,
    int CancelledCourseEnrollmentsCount,
    string EmployeeStatus,
    string Message);

public record TerminationCauseLookupDto(
    int Id,
    string Code,
    string Description,
    string LegalBasisLft,
    bool RequiresSeveranceIndemnity);

public record EmployeePayrollCategoryDto(
    string CategoryName,
    int ActiveEmployeesCount);

public record BulkEnrollSavingsWorkersWave08Request(
    int CompanyId,
    int SavingsCycleId,
    decimal DefaultDeductionAmount,
    string SavingsDeductionType = "MONTO_FIJO",
    string PerformedBy = "SYSTEM");

public record BulkEnrollSavingsWorkersWave08Response(
    int SavingsCycleId,
    int EnrolledCount,
    int SkippedAlreadyEnrolledCount);

public record SavingsWorkerPeriodDto(
    int SavingsCycleId,
    string CycleCode,
    string CycleName,
    int EnrolledWorkersCount,
    bool IsActive);

public record BeneficiarySearchWave08ItemDto(
    int Id,
    string BeneficiaryCode,
    string LegalName,
    string CommercialName,
    string TaxId,
    string FilterCategory,
    bool IsVendor,
    bool IsCustomer);

public record QuickCreateBillingBeneficiaryWave08Request(
    int CompanyId,
    string LegalName,
    string CommercialName,
    string TaxId,
    bool IsUsaBilling = false,
    string PerformedBy = "SYSTEM");

public record ManageBeneficiaryAttachmentWave08Request(
    int CompanyId,
    int BeneficiaryId,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string FilePath,
    bool IsDelete = false,
    int? AttachmentId = null,
    string PerformedBy = "SYSTEM");

public record BeneficiaryAttachmentWave08Dto(
    int Id,
    int BeneficiaryId,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string FilePath,
    string VerificationStatus);

public record PettyCashAttachmentWave08Request(
    int CompanyId,
    int PettyCashTransactionId,
    string FileName,
    string FileType,
    string FilePath,
    string? DocumentFolio,
    bool IsDelete = false,
    int? AttachmentId = null,
    string PerformedBy = "SYSTEM");

public record PettyCashAttachmentWave08Dto(
    int Id,
    int PettyCashTransactionId,
    string FileName,
    string FileType,
    string FilePath,
    string Status);

public record PettyCashTaxesComputeWave08Request(
    int CompanyId,
    int PettyCashTransactionId,
    decimal Subtotal,
    decimal VatRate = 0.16m,
    decimal RetentionRate = 0m,
    bool ClearTaxes = false,
    string PerformedBy = "SYSTEM");

public record PettyCashTaxesComputeWave08Response(
    int TransactionId,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal TotalAmount,
    string Message);

public record PettyCashReplenishmentAuthWave08Request(
    int CompanyId,
    int PettyCashFundId,
    decimal RequestedAmount,
    string ConceptName,
    bool AuthorizeImmediately = false,
    string PerformedBy = "SYSTEM");

public record PettyCashReplenishmentAuthWave08Response(
    int MovementAuthRecordId,
    int PettyCashFundId,
    decimal FundPendingReplenishmentAmount,
    string Status);
