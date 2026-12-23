using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FuelDieselDashboardSummaryDto(
    int TotalActiveVouchersCount,
    decimal TotalAuthorizedLiters,
    decimal TotalDispensedLiters,
    decimal TotalFuelExpenditureMxn,
    decimal AverageKmPerLiter,
    int PendingDualApprovalVouchersCount,
    int CriticalTheftAnomaliesCount,
    int UnreconciledDispensationsWithCxpCount,
    decimal CurrentAveragePricePerLiter);

public record FuelVoucherSummaryDto(
    int Id,
    int CompanyId,
    string VoucherFolio,
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverLicenseNumber,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    string RouteName,
    int FuelStationId,
    string FuelStationName,
    string StationType,
    string FuelType,
    decimal AuthorizedLiters,
    decimal MaxAllowedAmountMxn,
    decimal EstimatedPricePerLiter,
    long PreviousOdometerKm,
    long EstimatedTargetOdometerKm,
    decimal ExpectedKmPerLiter,
    string Status,
    bool RequiresDualApproval,
    bool DualApprovalGranted,
    string? AuthorizedByUsername,
    DateTime? AuthorizedAtUtc,
    string QrCodeVerificationPayload,
    DateTime ExpiryDateUtc,
    DateTime CreatedAtUtc,
    bool HasDispensation);

public record CreateFuelVoucherRequest(
    int CompanyId,
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int DriverEmployeeId,
    string DriverFullName,
    string DriverLicenseNumber,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    string RouteName,
    int FuelStationId,
    string FuelStationName,
    string StationType,
    string FuelType,
    decimal AuthorizedLiters,
    decimal EstimatedPricePerLiter,
    long PreviousOdometerKm,
    long EstimatedTargetOdometerKm,
    decimal ExpectedKmPerLiter,
    bool DualApprovalGranted,
    string? AuthorizedByUsername,
    int ValidityHours = 48);

public record FuelDispensationSummaryDto(
    int Id,
    int CompanyId,
    int FuelVoucherId,
    string VoucherFolio,
    string DispensationTicketFolio,
    decimal DispensedLiters,
    decimal PricePerLiter,
    decimal TotalAmountMxn,
    DateTime DispensedAtUtc,
    int PumpDispenserNumber,
    long CurrentOdometerKm,
    long OdometerDistanceTraveledKm,
    decimal CalculatedKmPerLiter,
    double DispensationLatitude,
    double DispensationLongitude,
    bool IsInsideAuthorizedGeofence,
    string? OdometerPhotoUrl,
    string? PumpTicketPhotoUrl,
    string DigitalSealSha256,
    string Status,
    bool IsReconciledWithVendorInvoice,
    string? ReconciledInvoiceFolio);

public record RegisterFuelDispensationRequest(
    int CompanyId,
    int FuelVoucherId,
    string DispensationTicketFolio,
    decimal DispensedLiters,
    decimal PricePerLiter,
    DateTime DispensedAtUtc,
    int PumpDispenserNumber,
    long CurrentOdometerKm,
    double DispensationLatitude,
    double DispensationLongitude,
    string? OdometerPhotoUrl,
    string? PumpTicketPhotoUrl,
    string RegisteredByUsername);

public record FuelEcmPerformanceAuditDto(
    int Id,
    int CompanyId,
    int UnitTractorId,
    string TractorEconomicNumber,
    int? DriverEmployeeId,
    string DriverFullName,
    int? AssignmentOrderId,
    string? AssignmentOrderFolio,
    decimal RouteTargetKmPerLiter,
    decimal EcmMeasuredKmPerLiter,
    decimal PumpDispensedKmPerLiter,
    decimal VariancePercentage,
    decimal FuelTheftSuspectedLiters,
    bool AnomalyDetected,
    string AnomalyClassification,
    string InvestigationNotes,
    bool IsInvestigated,
    string? InvestigatedByUsername,
    DateTime? InvestigatedAtUtc,
    DateTime CreatedAtUtc);

public record AuditEcmPerformanceRequest(
    int CompanyId,
    int UnitTractorId,
    int? DriverEmployeeId,
    int? AssignmentOrderId,
    decimal TargetKmPerLiter,
    decimal EcmMeasuredKmPerLiter,
    decimal TotalDistanceKm,
    decimal DispensedLiters,
    string PerformedByUsername);

public record InvestigateFuelAnomalyRequest(
    int AuditRecordId,
    string InvestigationNotes,
    string NewClassification,
    string InvestigatedByUsername);

public record ReconcileFuelWithVendorInvoiceRequest(
    int CompanyId,
    int VendorInvoiceId,
    string VendorInvoiceFolio,
    List<int> FuelDispensationIds,
    decimal InvoiceTotalAmount,
    string ReconciledByUsername);

public record FuelReconciliationResultDto(
    int VendorInvoiceId,
    string VendorInvoiceFolio,
    int ReconciledDispensationsCount,
    decimal TotalDispensedAmount,
    decimal InvoicedAmount,
    decimal VarianceAmount,
    bool IsReconciledSuccessfully,
    string StatusSummary);

public record ExternalFuelCardTransactionDto(
    int Id,
    int CompanyId,
    string ProviderCardType,
    string CardNumberMasked,
    string AuthorizationNumber,
    string TransactionExternalId,
    DateTime TransactionDateUtc,
    string MerchantEstablishmentName,
    string MerchantRfc,
    string MerchantLocationCity,
    decimal LitersPurchased,
    decimal UnitPrice,
    decimal TotalAmountChargedMxn,
    string Currency,
    int? AssociatedUnitTractorId,
    string? TractorEconomicNumber,
    bool IsMatchedWithLocalVoucher);

public record ImportExternalCardBatchRequest(
    int CompanyId,
    string ProviderCardType,
    List<ExternalCardItemDto> Transactions);

public record ExternalCardItemDto(
    string CardNumberMasked,
    string AuthorizationNumber,
    string TransactionExternalId,
    DateTime TransactionDateUtc,
    string MerchantEstablishmentName,
    string MerchantRfc,
    string MerchantLocationCity,
    decimal LitersPurchased,
    decimal UnitPrice,
    decimal TotalAmountChargedMxn,
    int? AssociatedUnitTractorId,
    string? TractorEconomicNumber);

public record FuelTerminalPricingDto(
    int Id,
    int CompanyId,
    string TerminalZoneCode,
    string TerminalZoneName,
    string FuelBrand,
    decimal BasePricePerLiterExTax,
    decimal IepsFiscalRate,
    decimal IvaTaxRate,
    decimal FinalPumpPriceWithTax,
    DateTime EffectiveDateUtc,
    bool IsCurrentActivePrice);

public record UpsertFuelPricingRequest(
    int CompanyId,
    string TerminalZoneCode,
    string TerminalZoneName,
    string FuelBrand,
    decimal BasePricePerLiterExTax,
    decimal IepsFiscalRate,
    decimal IvaTaxRate,
    DateTime EffectiveDateUtc);
