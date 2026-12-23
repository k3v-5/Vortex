using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Treasury.DTOs;

public record CreateCorporateBankAccountRequest(
    string AccountNumber,
    string ClabeNumber,
    string BankKey,
    string BankName,
    string BranchName,
    string Currency,
    BankAccountType AccountType,
    decimal InitialBalance,
    string AccountingLedgerCode,
    string SatBankCode,
    bool RequiresDualAuthorization
);

public record UpdateCorporateBankAccountRequest(
    int Id,
    string BranchName,
    string AccountingLedgerCode,
    bool RequiresDualAuthorization,
    bool IsActive
);

public record RegisterBankMovementRequest(
    int CorporateBankAccountId,
    DateTime ValueDate,
    BankMovementType MovementType,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string ReferenceNumber,
    string BeneficiaryOrPayerName,
    string BeneficiaryRfc,
    string Description,
    int? LinkedTripLogisticsId,
    string? AccountingVoucherFolio
);

public record TransferBetweenAccountsRequest(
    int SourceAccountId,
    int DestinationAccountId,
    decimal Amount,
    string Currency,
    string Concept,
    string ReferenceNumber,
    string? AuthorizerSignature1,
    string? AuthorizerSignature2
);

public record CreateReconciliationBatchRequest(
    int CorporateBankAccountId,
    int FiscalYear,
    int MonthNumber,
    DateTime CutoffDate,
    decimal BankStatementClosingBalance,
    decimal BookLedgerClosingBalance,
    decimal InTransitDepositsTotal,
    decimal OutstandingChecksAndChargesTotal,
    string ReconciliationNotes
);

public record ApproveReconciliationBatchRequest(
    int BatchId,
    string ApprovedBy,
    string? ApproverNotes
);

public record MatchBankMovementsRequest(
    int BatchId,
    List<int> MovementIds,
    bool IsMatched
);

public record UpsertCashFlowBudgetRequest(
    string ConceptCode,
    string ConceptName,
    bool IsIncome,
    CashFlowMovementClassification Classification,
    decimal ProjectedMonthlyBudget,
    decimal RealAccruedAmount,
    string AccountingLedgerGroup,
    string SatGroupCode
);

public record GenerateTreasuryDispersalLayoutRequest(
    int CorporateBankAccountId,
    string BankDestinationProtocol,
    DateTime ExecutionDate,
    List<int> MovementIds
);

public record DisperseTreasuryLayoutRequest(
    int LayoutBatchId,
    string DispersedBy,
    string BankTrackingCode
);

public record RegisterWorkerDisabilityRequest(
    string CertificateFolioImss,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    DisabilityRiskBranchType RiskBranch,
    DisabilityCertificateStatus CertificateStatus,
    DateTime StartDate,
    DateTime EndDate,
    int DaysAuthorized,
    decimal SubsidyPercentage,
    decimal BaseDailySalary,
    string DiagnosisCodeCie10,
    string DiagnosisDescription,
    string MedicalUnitClinicNumber,
    string AttendingPhysicianName,
    string? EvidenceDocumentUrl,
    string? EvidenceSha256,
    bool IsSubsidizedByCompanyDirectly
);

public record RegisterSuaDisabilityIncidentRequest(
    int DisabilityId,
    string SuaIncidentRegistrationFolio
);

public record LinkDepositToTripRequest(
    int MovementId,
    int TripLogisticsId
);

public record AuthorizePensionDisbursementRequest(
    int MovementId,
    string AuthorizedBy,
    string Notes
);

public record ResolveSpeiReturnRequest(
    int MovementId,
    string InvestigationFolio,
    string ResolutionNotes
);

public record CorporateBankAccountDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string ClabeNumber,
    string BankKey,
    string BankName,
    string BranchName,
    string Currency,
    string AccountType,
    decimal InitialBalance,
    decimal CurrentBalance,
    string AccountingLedgerCode,
    string SatBankCode,
    bool RequiresDualAuthorization,
    bool IsActive
);

public record BankMovementTransactionDto(
    int Id,
    int CompanyId,
    int CorporateBankAccountId,
    string BankAccountDisplay,
    string MovementFolio,
    DateTime ValueDate,
    string MovementType,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string ReferenceNumber,
    string BeneficiaryOrPayerName,
    string BeneficiaryRfc,
    string Description,
    bool IsReconciled,
    int? ManualBankReconciliationBatchId,
    DateTime? ReconciledAtUtc,
    string? ReconciledBy,
    string? AccountingVoucherFolio,
    int? LinkedTripLogisticsId
);

public record ManualBankReconciliationBatchDto(
    int Id,
    int CompanyId,
    int CorporateBankAccountId,
    string AccountNumber,
    string BatchFolio,
    int FiscalYear,
    int MonthNumber,
    DateTime CutoffDate,
    decimal BankStatementClosingBalance,
    decimal BookLedgerClosingBalance,
    decimal InTransitDepositsTotal,
    decimal OutstandingChecksAndChargesTotal,
    decimal NetReconciliationDifference,
    string Status,
    string ReconciliationNotes,
    bool IsApproved,
    DateTime? ApprovedAtUtc,
    string? ApprovedBy,
    int MovementsCount
);

public record CashFlowCategoryBudgetDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    bool IsIncome,
    string Classification,
    decimal ProjectedMonthlyBudget,
    decimal RealAccruedAmount,
    decimal VarianceDelta,
    string AccountingLedgerGroup,
    string SatGroupCode,
    bool IsActive
);

public record TreasuryLayOutBatchDto(
    int Id,
    int CompanyId,
    string LayoutFolio,
    int CorporateBankAccountId,
    string BankDestinationProtocol,
    DateTime ExecutionDate,
    int TotalTransactionsCount,
    decimal TotalBatchAmount,
    string PayloadSha256Hash,
    bool IsDispersed,
    DateTime? DispersedAtUtc,
    string? DispersedBy,
    string? BankDispersalTrackingCode,
    string Status
);

public record WorkerMedicalDisabilityDto(
    int Id,
    int CompanyId,
    string CertificateFolioImss,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string RiskBranch,
    string CertificateStatus,
    DateTime StartDate,
    DateTime EndDate,
    int DaysAuthorized,
    decimal SubsidyPercentage,
    decimal BaseDailySalary,
    decimal TotalEstimatedSubsidyAmount,
    string DiagnosisCodeCie10,
    string DiagnosisDescription,
    string MedicalUnitClinicNumber,
    string AttendingPhysicianName,
    bool HasDigitalEvidenceAttached,
    string? EvidenceDocumentUrl,
    string? EvidenceSha256,
    bool IsSubsidizedByCompanyDirectly,
    bool IsRegisteredInSuaIdse,
    string? SuaIncidentRegistrationFolio
);

public record TreasurySummaryKpiDto(
    int TotalBankAccounts,
    decimal TotalCorporateBalanceMxn,
    int PendingReconciliationCount,
    decimal CurrentMonthIncome,
    decimal CurrentMonthExpense,
    int ActiveDisabilitiesCount
);
