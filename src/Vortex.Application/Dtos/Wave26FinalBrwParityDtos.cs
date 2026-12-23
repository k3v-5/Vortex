namespace Vortex.Application.Dtos;

public record Wave26ActionResultDto(int RecordId, string Message);

public record WorkshopPreTripInspectionPartsWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    int UnitId = 1,
    bool IsPreTripInspection = false,
    int InspectionActivityCount = 1,
    bool IsPartInvoiceAssociation = false,
    decimal? RequestedQuantity = 1m,
    decimal? AvailableStock = null);

public record DriverSettlementFuelBonusTripWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    int SelectedTripCount = 1,
    bool IsPaymentPeriodExpired = false,
    decimal TotalAmount = 0m);

public record PayrollPtuOvertimeHomeOfficeWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    bool IsCancelAction = false,
    int SelectedSettlementCount = 1,
    decimal TotalAmount = 0m);

public record InvoiceCxpMassPostingMatchingWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    decimal TotalAmount = 0m,
    string? CfdiUuid = null);

public record CommercialPricingQuotesTariffsWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    decimal RateOrAmount = 0m);

public record AssignmentVinsRoutesFuelDeliveryWave26Request(
    int CompanyId,
    string ModuleKind,
    string Folio,
    int UnitId = 0);

public record GovernanceSatMetadataClaimsAuditWave26Request(
    int CompanyId,
    string ModuleKind,
    string Code,
    string Title);
