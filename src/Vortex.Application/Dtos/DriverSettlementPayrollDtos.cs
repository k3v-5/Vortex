using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record DriverPayrollSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int PeriodNumber,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    string TractorUnitCode,
    DateTime SettlementDateUtc,
    int TripsCount,
    decimal TotalLoadedKm,
    decimal TotalEmptyKm,
    decimal TotalDistanceKm,
    decimal InitialOdometer,
    decimal FinalOdometer,
    decimal ActualDieselLiters,
    decimal ExpectedDieselLiters,
    decimal DieselYieldKmPerLiter,
    decimal TargetYieldKmPerLiter,
    decimal FreightTotalBilled,
    decimal TripBaseSalary,
    decimal MileageCommissions,
    decimal PerformanceBonuses,
    decimal ExtraordinaryReimbursements,
    decimal TotalPerceptions,
    decimal AdvanceAmortizations,
    decimal DieselExcessDeductions,
    decimal TollDiscrepancyDeductions,
    decimal YardAndDamageDeductions,
    decimal PersonalLoanDeductions,
    decimal SavingsFundDeductions,
    decimal TaxWithholdings,
    decimal TotalDeductions,
    decimal NetPayableAmount,
    decimal NetFiscalAmount,
    decimal NetNonFiscalAmount,
    string Currency,
    DriverPayrollSettlementStatus Status,
    string? AuthorizedByUser,
    DateTime? AuthorizedAtUtc,
    string? SecondAuthorizedByUser,
    DateTime? SecondAuthorizedAtUtc,
    string? RevokedByUser,
    DateTime? RevokedAtUtc,
    string? RevocationReason,
    string? CancellationReason,
    string? Notes,
    string? BankLayoutToken,
    string? SpeiTrackingKey,
    DateTime? DisbursedAtUtc,
    string? CfdiFiscalUuid,
    DateTime? CfdiStampedAtUtc,
    bool EmailNotificationSent,
    DateTime? EmailSentAtUtc,
    string? DigitalSecurityHashSha256,
    DateTime CreatedAtUtc,
    List<DriverSettlementBonusDetailDto>? Bonuses = null,
    List<DriverSettlementExpenseLineDto>? Expenses = null,
    List<DriverSettlementDocumentAuditDto>? DocumentAudits = null
);

public record CreateDriverPayrollSettlementDto(
    int CompanyId,
    int PeriodNumber,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverRfc,
    string TractorUnitCode,
    int TripsCount,
    decimal TotalLoadedKm,
    decimal TotalEmptyKm,
    decimal InitialOdometer,
    decimal FinalOdometer,
    decimal ActualDieselLiters,
    decimal ExpectedDieselLiters,
    decimal TargetYieldKmPerLiter,
    decimal FreightTotalBilled,
    decimal TripBaseSalary,
    decimal MileageCommissions,
    decimal AdvanceAmortizations,
    decimal DieselExcessDeductions,
    decimal TollDiscrepancyDeductions,
    decimal YardAndDamageDeductions,
    decimal PersonalLoanDeductions,
    decimal SavingsFundDeductions,
    decimal TaxWithholdings,
    string? Notes
);

public record AuthorizeDriverPayrollSettlementDto(
    int SettlementId,
    string AuthorizedByUser,
    bool IsSecondLevelApproval = false,
    string? Notes = null
);

public record RevokeDriverPayrollSettlementDto(
    int SettlementId,
    string RevokedByUser,
    string RevocationReason
);

public record CancelDriverPayrollSettlementDto(
    int SettlementId,
    string User,
    string CancellationReason
);

public record DriverSettlementBonusDetailDto(
    int Id,
    int CompanyId,
    int DriverPayrollSettlementId,
    DriverSettlementBonusType BonusType,
    string BonusDescription,
    decimal TargetMetricValue,
    decimal ActualMetricValue,
    decimal BonusAmount,
    string ApprovedByUser,
    bool IsFiscalExempt,
    string? Notes,
    DateTime CreatedAtUtc
);

public record AddSettlementBonusDto(
    int CompanyId,
    int DriverPayrollSettlementId,
    DriverSettlementBonusType BonusType,
    string BonusDescription,
    decimal TargetMetricValue,
    decimal ActualMetricValue,
    decimal BonusAmount,
    string ApprovedByUser,
    bool IsFiscalExempt,
    string? Notes
);

public record DriverSettlementExpenseLineDto(
    int Id,
    int CompanyId,
    int DriverPayrollSettlementId,
    DriverSettlementExpenseCategory ExpenseCategory,
    string TicketInvoiceNumber,
    string StationOrVendorName,
    decimal ExpenseAmount,
    bool IsReimbursable,
    string? VoucherFolio,
    string ApprovedByUser,
    string? Justification,
    DateTime CreatedAtUtc
);

public record AddSettlementExpenseDto(
    int CompanyId,
    int DriverPayrollSettlementId,
    DriverSettlementExpenseCategory ExpenseCategory,
    string TicketInvoiceNumber,
    string StationOrVendorName,
    decimal ExpenseAmount,
    bool IsReimbursable,
    string? VoucherFolio,
    string ApprovedByUser,
    string? Justification
);

public record DriverSettlementDocumentAuditDto(
    int Id,
    int CompanyId,
    int DriverPayrollSettlementId,
    string TripFolio,
    string DocumentType,
    bool IsPhysicallyReceived,
    string? DigitalFileHash,
    string AuditedByUser,
    DateTime AuditedAtUtc,
    bool IsApprovedForSettlement,
    string? Observations
);

public record AuditSettlementDocumentDto(
    int CompanyId,
    int DriverPayrollSettlementId,
    string TripFolio,
    string DocumentType,
    bool IsPhysicallyReceived,
    string? DigitalFileHash,
    string AuditedByUser,
    bool IsApprovedForSettlement,
    string? Observations
);

public record DriverSettlementBankBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    DriverSettlementBankCode BankCode,
    string SourceAccount,
    int SettlementsCount,
    decimal TotalAmountDisbursed,
    string LayoutFileName,
    string LayoutContentToken,
    string DispersedByUser,
    DateTime DispersedAtUtc,
    string Status,
    string? ErrorSummary
);

public record GenerateBankBatchDto(
    int CompanyId,
    DriverSettlementBankCode BankCode,
    string SourceAccount,
    List<int> SettlementIds,
    string DispersedByUser
);

public record DriverSettlementSummaryKpiDto(
    int TotalSettlementsCount,
    decimal TotalAmountPerceptions,
    decimal TotalAmountDeductions,
    decimal TotalNetDisbursed,
    int PendingApprovalCount,
    int AuthorizedReadyForSpeiCount,
    int DisbursedSpeiCount,
    int StampedCfdiCount,
    decimal TotalDieselBonusGranted,
    int PendingPodDocumentsCount
);
