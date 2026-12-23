namespace Vortex.Application.Features.Settlement.DTOs;

public record TripSettlementSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string AssignmentOrderFolio,
    string OperatorName,
    string UnitEconomicNumber,
    DateTime SettlementDateUtc,
    string Status,
    decimal TotalKmTraveled,
    decimal BaseFreightAmount,
    decimal TotalBonusesAmount,
    decimal TotalExpensesAmount,
    decimal TotalAdvancesAmount,
    decimal FuelDeductionAmount,
    decimal NetAmountToPay,
    DateTime CreatedAtUtc);

public record TripSettlementFuelSummaryDto(
    decimal TotalLitersLoaded,
    decimal TotalFuelCost,
    decimal ExpectedLiters,
    decimal LitersVariance,
    decimal ActualEfficiencyKmPerLiter,
    decimal TargetEfficiencyKmPerLiter,
    decimal EfficiencyVariancePercent,
    decimal FuelDeductionAmount,
    decimal FuelBonusAmount,
    string AuditStatus);

public record TripSettlementExpenseDto(
    int Id,
    string ExpenseType,
    decimal Amount,
    string? VoucherOrTicketNumber,
    string? ElectronicTagOrUuid,
    bool HasElectronicInvoice,
    bool IsAuthorized,
    string? AuthorizedBy,
    string? Notes);

public record TripSettlementAdvanceDto(
    int Id,
    DateTime AdvanceDateUtc,
    decimal Amount,
    string PaymentMethod,
    string ReferenceNumber,
    string AuthorizedBy,
    string? Comments);

public record TripSettlementDetailDto(
    int Id,
    int CompanyId,
    string Folio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int OperatorId,
    string OperatorName,
    int UnitId,
    string UnitEconomicNumber,
    DateTime SettlementDateUtc,
    string Status,
    decimal InitialOdometerKm,
    decimal FinalOdometerKm,
    decimal TotalKmTraveled,
    string RouteDescription,
    decimal BaseFreightAmount,
    decimal TotalBonusesAmount,
    decimal TotalExpensesAmount,
    decimal TotalAdvancesAmount,
    decimal FuelDeductionAmount,
    decimal OtherDeductionsAmount,
    decimal NetAmountToPay,
    string? BankDepositReference,
    DateTime? PaidAtUtc,
    string? PaidBy,
    string? Comments,
    TripSettlementFuelSummaryDto? FuelSummary,
    IReadOnlyList<TripSettlementExpenseDto> Expenses,
    IReadOnlyList<TripSettlementAdvanceDto> Advances,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateTripSettlementRequest(
    int CompanyId,
    int AssignmentOrderId,
    int OperatorId,
    int UnitId,
    decimal InitialOdometerKm,
    decimal FinalOdometerKm,
    decimal BaseFreightAmount,
    string RouteDescription = "",
    decimal TotalBonusesAmount = 0m);

public record AddSettlementExpenseRequest(
    string ExpenseType,
    decimal Amount,
    string? VoucherOrTicketNumber = null,
    string? ElectronicTagOrUuid = null,
    string? Notes = null);

public record AddSettlementAdvanceRequest(
    decimal Amount,
    string PaymentMethod = "TRANSFERENCIA",
    string ReferenceNumber = "REF-001",
    string? Comments = null);

public record AuthorizeSettlementRequest(
    string? BankDepositReference = null,
    string? Comments = null);

public record FuelLoadSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string UnitEconomicNumber,
    string OperatorName,
    DateTime LoadDateUtc,
    string FuelType,
    string SourceType,
    string StationName,
    string StationCity,
    decimal OdometerKm,
    decimal Liters,
    decimal PricePerLiter,
    decimal TotalAmount,
    string Status,
    decimal? CalculatedEfficiencyKmPerLiter,
    DateTime CreatedAtUtc);

public record FuelVoucherDto(
    string VoucherNumber,
    decimal AuthorizedLiters,
    decimal MaxAmountAuthorized,
    DateTime ExpirationDateUtc,
    bool IsRedeemed,
    DateTime? RedeemedAtUtc,
    string AuthorizedBy);

public record FuelLoadDetailDto(
    int Id,
    int CompanyId,
    string Folio,
    int? AssignmentOrderId,
    int UnitId,
    string UnitEconomicNumber,
    int OperatorId,
    string OperatorName,
    DateTime LoadDateUtc,
    string FuelType,
    string SourceType,
    string StationName,
    string StationCity,
    decimal OdometerKm,
    decimal Liters,
    decimal PricePerLiter,
    decimal SubtotalAmount,
    decimal TaxAmount,
    decimal TotalAmount,
    string? TicketOrInvoiceUuid,
    decimal? CalculatedEfficiencyKmPerLiter,
    string Status,
    FuelVoucherDto? Voucher,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateFuelLoadRequest(
    int CompanyId,
    int? AssignmentOrderId,
    int UnitId,
    int OperatorId,
    decimal OdometerKm,
    decimal Liters,
    decimal PricePerLiter = 24.50m,
    string FuelType = "DIESEL_UBA",
    string SourceType = "AUTOCONSUMO_PATIO",
    string StationName = "Patio Central Monterrey",
    string StationCity = "Monterrey, N.L.",
    string? TicketOrInvoiceUuid = null,
    string? VoucherNumber = null);

public record FuelAuditDto(
    bool IsConforming,
    decimal ExpectedLiters,
    decimal ActualLiters,
    decimal LitersVariance,
    decimal ActualEfficiencyKmPerLiter,
    decimal TargetEfficiencyKmPerLiter,
    decimal EfficiencyVariancePercent,
    decimal FuelDeductionAmount,
    decimal FuelBonusAmount,
    string Status,
    string Message);
