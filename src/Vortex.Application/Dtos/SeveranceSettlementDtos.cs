namespace Vortex.Application.Dtos;

public record EmployeeTerminationCauseDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string LegalBasisLft,
    bool IsVoluntaryResignation,
    bool RequiresSeveranceIndemnity,
    bool RequiresSeniorityPremium,
    bool IsActive,
    string Status
);

public record CreateEmployeeTerminationCauseRequest(
    string Code,
    string Description,
    string LegalBasisLft,
    bool IsVoluntaryResignation,
    bool RequiresSeveranceIndemnity,
    bool RequiresSeniorityPremium
);

public record EmployeeTerminationRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string DepartmentName,
    string PositionTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    int TerminationCauseId,
    string TerminationCauseName,
    string ResignationLetterProof,
    bool AssetsReturned,
    string AssetsChecklistNotes,
    string SupervisorApprovalStatus,
    string? SupervisorApprovedBy,
    DateTime? SupervisorApprovedAtUtc,
    string HrApprovalStatus,
    string? HrApprovedBy,
    DateTime? HrApprovedAtUtc,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateEmployeeTerminationRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string DepartmentName,
    string PositionTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    int TerminationCauseId,
    string ResignationLetterProof,
    bool AssetsReturned,
    string AssetsChecklistNotes
);

public record AuthorizeEmployeeTerminationRequest(
    int RequestId,
    string ApprovalType, 
    string ApprovedBy,
    string? Comments
);

public record EmployeeSeveranceSettlementDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string DepartmentName,
    string PositionTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    decimal YearsOfService,
    decimal DailySalary,
    decimal IntegratedDailySalary,
    decimal MonthlySalary,
    int TerminationCauseId,
    string TerminationCauseName,
    bool IsFullSeveranceIndemnity,
    decimal WorkedDaysInPeriod,
    decimal PendingSalaryAmount,
    decimal ProportionalAguinaldoDays,
    decimal ProportionalAguinaldoAmount,
    decimal ProportionalVacationDays,
    decimal ProportionalVacationAmount,
    decimal ProportionalVacationPremiumAmount,
    decimal ConstitutionalIndemnityAmount,
    decimal TwentyDaysPerYearAmount,
    decimal SeniorityPremiumAmount,
    decimal OtherCompensationsAmount,
    decimal TotalGrossPerceptions,
    decimal ExemptPerceptions,
    decimal TaxablePerceptions,
    decimal IsrOrdinaryRetained,
    decimal IsrSeveranceRetained,
    decimal ImssEmployeeDeduction,
    decimal InfonavitPendingDeduction,
    decimal ScheduledLoansDeduction,
    decimal OtherDeductionsAmount,
    decimal TotalDeductions,
    decimal NetFiscalPayable,
    decimal NetNonFiscalPayable,
    decimal TotalNetPayable,
    bool IsStampedCfdi,
    string? FiscalUuid,
    DateTime? StampedAtUtc,
    string? PacProvider,
    string? CfdiXmlUrl,
    string? HmacAuthorizationToken,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? LaborConciliationRatificationFolio,
    string SettlementStatus,
    DateTime CreatedAtUtc,
    List<SeveranceSettlementConceptItemDto> ConceptItems
);

public record CalculateEmployeeSeveranceRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string DepartmentName,
    string PositionTitle,
    DateTime HireDate,
    DateTime TerminationDate,
    decimal DailySalary,
    decimal IntegratedDailySalary,
    int TerminationCauseId,
    bool IsFullSeveranceIndemnity,
    decimal WorkedDaysInPeriod,
    decimal ScheduledLoansDeduction,
    decimal OtherDeductionsAmount,
    decimal NonFiscalCompensationBonus,
    string? LaborConciliationRatificationFolio
);

public record AuthorizeEmployeeSeveranceRequest(
    int SettlementId,
    string AuthorizedBy,
    string? HmacToken,
    string? LaborConciliationFolio
);

public record StampSeveranceSettlementRequest(
    int SettlementId,
    string PacProvider 
);

public record SeveranceSettlementConceptItemDto(
    int Id,
    int CompanyId,
    int SeveranceSettlementId,
    string ConceptCode,
    string ConceptName,
    string SatConceptCode,
    string ConceptType,
    decimal UnitsOrDays,
    decimal Amount,
    decimal TaxableAmount,
    decimal ExemptAmount,
    bool IsFiscal,
    string Notes
);

public record AddSeveranceConceptItemRequest(
    int SeveranceSettlementId,
    string ConceptCode,
    string ConceptName,
    string SatConceptCode,
    string ConceptType,
    decimal UnitsOrDays,
    decimal Amount,
    decimal TaxableAmount,
    decimal ExemptAmount,
    bool IsFiscal,
    string Notes
);

public record SeveranceTreasuryDisbursementDto(
    int Id,
    int CompanyId,
    string DisbursementFolio,
    int SeveranceSettlementId,
    string SettlementFolio,
    int EmployeeId,
    string EmployeeFullName,
    decimal AmountDisbursed,
    string DisbursementType,
    string PaymentMethod,
    string BankAccountSource,
    string EmployeeDestinationClabe,
    string SpeiTrackingKey,
    DateTime DisbursementDate,
    string DisbursedBy,
    string Status
);

public record CreateSeveranceDisbursementRequest(
    int SeveranceSettlementId,
    string DisbursementType, 
    string PaymentMethod, 
    string BankAccountSource,
    string EmployeeDestinationClabe,
    string DisbursedBy
);

public record SeveranceEmployerObligationItemDto(
    int Id,
    int CompanyId,
    int SeveranceSettlementId,
    string SettlementFolio,
    int EmployeeId,
    string EmployeeFullName,
    string ObligationCode,
    string ObligationName,
    decimal BaseAmount,
    decimal ContributionPercentage,
    decimal TotalAmount,
    string Status
);

public record SeveranceKpiSummaryDto(
    int TotalSettlementsCalculated,
    int TotalSettlementsAuthorized,
    int TotalSettlementsDisbursed,
    int TotalSettlementsStamped,
    decimal TotalDisbursedFiscalAmount,
    decimal TotalDisbursedNonFiscalAmount,
    decimal TotalRetainedIsrAmount,
    int PendingTerminationRequestsCount
);

public record SeveranceDepartmentSummaryDto(
    string DepartmentName,
    int TotalEmployeesSettled,
    decimal TotalPerceptions,
    decimal TotalIndemnities,
    decimal TotalDeductions,
    decimal NetDisbursedAmount
);

public record SeverancePayrollListReportDto(
    int SettlementId,
    string Folio,
    string EmployeeCode,
    string EmployeeFullName,
    string DepartmentName,
    DateTime TerminationDate,
    string TerminationType, 
    decimal ProportionalAguinaldo,
    decimal ProportionalVacations,
    decimal VacationPremium,
    decimal ConstitutionalIndemnity,
    decimal SeniorityPremium,
    decimal GrossTotal,
    decimal RetainedIsr,
    decimal NetPayable,
    bool IsStamped,
    string Status
);
