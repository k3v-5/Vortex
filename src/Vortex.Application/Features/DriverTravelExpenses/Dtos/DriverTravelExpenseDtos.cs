using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.DriverTravelExpenses.Dtos;

public record DriverTravelAdvanceDto(
    int Id,
    int CompanyId,
    string Folio,
    int OperatorEmployeeId,
    string OperatorName,
    int UnitId,
    string UnitEconomicNumber,
    int? AssignmentOrderId,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    DateTime RequestDateUtc,
    DateTime DepartureDateUtc,
    DateTime EstimatedReturnDateUtc,
    DateTime? ActualReturnDateUtc,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    decimal DisbursedAmount,
    decimal VerifiedAmount,
    decimal BalanceAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? DisbursedBy,
    DateTime? DisbursedAtUtc,
    string? BankDepositReference,
    bool IsConsolidated,
    string? Comments,
    DateTime CreatedAtUtc,
    int ExpenseProofsCount
);

public record TravelExpenseProofDto(
    int Id,
    int CompanyId,
    int DriverTravelAdvanceId,
    string Category,
    string DocumentType,
    string DocumentFolio,
    DateTime DocumentDateUtc,
    string? SupplierRfc,
    string? SupplierName,
    decimal Subtotal,
    decimal IvaAmount,
    decimal IvaRetentionAmount,
    decimal OtherTaxesAmount,
    decimal TotalAmount,
    decimal AuthorizedAmount,
    string Status,
    string? FiscalUuid,
    bool IsFiscalDeductible,
    bool IsCxPExported,
    int? CxPAccountPayableId,
    string? OperationalAuditedBy,
    string? AccountingAuditedBy,
    string? Observations
);

public record TravelExpenseConceptDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string Category,
    decimal DefaultDailyLimit,
    bool RequiresFiscalInvoice,
    string? AccountingAccountCode,
    bool IsActive
);

public record DriverTravelAllowanceRateDto(
    int Id,
    int CompanyId,
    string RateType,
    string UnitType,
    int? RouteId,
    string? RouteName,
    decimal DailyFoodAllowance,
    decimal DailyLodgingAllowance,
    decimal DailyManeuverAllowance,
    bool RequiresStrictProof,
    bool IsActive
);

public record PartnerExpenseDeductionDto(
    int Id,
    int CompanyId,
    int PartnerOwnerId,
    string PartnerName,
    int DriverTravelAdvanceId,
    int? TravelExpenseProofId,
    decimal DeductionAmount,
    string DeductionReason,
    DateTime DeductionDateUtc,
    bool IsAppliedToSettlement,
    int? SettlementBatchId,
    string? AppliedBy,
    DateTime? AppliedAtUtc
);

public record DriverTravelAdvanceDetailDto(
    DriverTravelAdvanceDto Advance,
    List<TravelExpenseProofDto> Proofs,
    List<PartnerExpenseDeductionDto> PartnerDeductions
);

public record DriverTravelExpenseSummaryDto(
    int TotalAdvances,
    int ActiveAdvancesInRoute,
    int PendingVerificationAdvances,
    decimal TotalDisbursedAmount,
    decimal TotalVerifiedAmount,
    decimal TotalPendingBalanceAmount,
    int PendingProofsToAudit,
    int LiquidatedAdvancesToday
);

public record CreateDriverAdvancePayload(
    int? CompanyId,
    int OperatorEmployeeId,
    string OperatorName,
    int UnitId,
    string UnitEconomicNumber,
    int? AssignmentOrderId,
    string RouteName,
    string OriginCity,
    string DestinationCity,
    DateTime DepartureDateUtc,
    DateTime EstimatedReturnDateUtc,
    decimal RequestedAmount,
    string? Comments
);

public record AuthorizeDriverAdvancePayload(
    decimal AuthorizedAmount,
    string User
);

public record DisburseDriverAdvancePayload(
    decimal DisbursedAmount,
    string BankDepositReference,
    string? DisbursementBankLayoutId,
    string User
);

public record RegisterExpenseProofPayload(
    string Category,
    string DocumentType,
    string DocumentFolio,
    DateTime DocumentDateUtc,
    string? SupplierRfc,
    string? SupplierName,
    decimal Subtotal,
    decimal IvaAmount,
    decimal IvaRetentionAmount,
    decimal OtherTaxesAmount,
    decimal TotalAmount,
    string? FiscalUuid,
    string? Observations,
    string User
);

public record AuditExpenseProofPayload(
    decimal AuthorizedAmount,
    bool ApproveAccounting,
    string? RejectionReason,
    string User
);

public record ConsolidateAdvancesPayload(
    List<int> AdvanceIdsToConsolidate,
    string User
);

public record LiquidateAdvancePayload(
    string User,
    string? SettlementNotes
);

public record CancelAdvancePayload(
    string Reason,
    string User
);

public record CreateAllowanceRatePayload(
    int? CompanyId,
    string RateType,
    string UnitType,
    int? RouteId,
    string? RouteName,
    decimal DailyFoodAllowance,
    decimal DailyLodgingAllowance,
    decimal DailyManeuverAllowance,
    bool RequiresStrictProof
);

public record CreatePartnerDeductionPayload(
    int PartnerOwnerId,
    string PartnerName,
    int? TravelExpenseProofId,
    decimal DeductionAmount,
    string DeductionReason,
    string User
);

public record TeamAdvanceSplitItemDto(
    int Id,
    string Origen,
    decimal MontoOriginal,
    decimal MontoTitular,
    decimal MontoTeam
);

public record TeamAdvanceSplitDetailDto(
    int Operator1Id,
    string Operator1Name,
    int? Operator2Id,
    string? Operator2Name,
    string Concepto,
    List<TeamAdvanceSplitItemDto> Items
);

public record SplitTeamAdvanceItemPayload(
    int AdvanceId,
    string Origen,
    decimal MontoTitular,
    decimal MontoTeam
);

public record SplitTeamAdvancePayload(
    int Operator1Id,
    int? Operator2Id,
    string? User,
    List<SplitTeamAdvanceItemPayload> Items
);

public record SplitTeamAdvanceResultDto(
    bool Success,
    string Message,
    int UpdatedCount
);

public record SaveExpenseProofLegacyRequest(
    int Id,
    int DriverTravelAdvanceId,
    int? AssignmentOrderId,
    int? OperatorId,
    int? UnitId,
    int? ExpenseConceptId,
    string? TipoDocumento,
    string? FolioDocumento,
    DateTime Fecha,
    string? ProveedorRfc,
    string? ProveedorNombre,
    string? Observaciones,
    decimal SubTotal,
    decimal Neto,
    bool Desglosado,
    bool Exento,
    bool SinViaje,
    string? User
);

public record ExpenseProofTaxLineDto(
    int Id,
    int TravelExpenseProofId,
    string TipoImpuesto,
    int Cargo,
    decimal Porcentaje,
    decimal Importe
);

public record AddExpenseProofTaxRequest(
    int TravelExpenseProofId,
    string TipoImpuesto,
    int Cargo,
    decimal Porcentaje,
    decimal? Importe,
    decimal? NetoBase,
    string? User
);

public record ExpenseProofLegacyResultDto(
    int Id,
    decimal SubTotal,
    decimal IvaAmount,
    decimal IvaRetentionAmount,
    decimal OtherTaxesAmount,
    decimal TotalAmount,
    string? FiscalUuid,
    string Message,
    IReadOnlyList<ExpenseProofTaxLineDto> Taxes
);
