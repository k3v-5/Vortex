using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.TollAudit;

public record ElectronicTollBoothDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string SctName,
    int ConcessionaireProviderId,
    string ProviderName,
    string RouteType,
    string StandardAxleClass,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    decimal TaxRate,
    bool IsActive,
    decimal Latitude,
    decimal Longitude,
    string Comments
);

public record CreateTollBoothCommand(
    string Code,
    string Name,
    string SctName,
    int ConcessionaireProviderId,
    string ProviderName,
    string RouteType,
    string StandardAxleClass,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    decimal TaxRate,
    decimal Latitude,
    decimal Longitude,
    string Comments
);

public record UpdateTollBoothCommand(
    int Id,
    string Name,
    string SctName,
    int ConcessionaireProviderId,
    string ProviderName,
    string RouteType,
    string StandardAxleClass,
    decimal Rate2Axles,
    decimal Rate3Axles,
    decimal Rate4Axles,
    decimal Rate5Axles,
    decimal Rate6Axles,
    decimal Rate7Axles,
    decimal Rate8Axles,
    decimal Rate9Axles,
    decimal TaxRate,
    bool IsActive,
    decimal Latitude,
    decimal Longitude,
    string Comments
);

public record TollTagDto(
    int Id,
    int CompanyId,
    string TagNumber,
    string Provider,
    string SerialNumber,
    TollTagStatus Status,
    decimal Balance,
    DateTime? LastRechargeDateUtc,
    string Comments
);

public record RegisterTollTagCommand(
    string TagNumber,
    string Provider,
    string SerialNumber,
    decimal InitialBalance,
    string Comments
);

public record AssignTagToVehicleCommand(
    int VehicleId,
    string EconomicNumber,
    string VehiclePlate,
    int TagId,
    string TagNumber,
    string TagProvider,
    string Comments
);

public record VehicleTagAssignmentDto(
    int Id,
    int CompanyId,
    int VehicleId,
    string EconomicNumber,
    string VehiclePlate,
    int TagId,
    string TagNumber,
    string TagProvider,
    DateTime AssignedDateUtc,
    DateTime? UnassignedDateUtc,
    bool IsActive,
    string AssignedBy,
    string Comments
);

public record TollCrossingItemInput(
    string TagNumber,
    string EconomicNumber,
    DateTime CrossingDateTimeUtc,
    string BoothCode,
    string BoothName,
    string LaneNumber,
    string BilledAxleClass,
    decimal ChargedAmount,
    string VerificationSource
);

public record ImportTollCrossingsCommand(
    string VerificationSource,
    List<TollCrossingItemInput> Crossings
);

public record TollCrossingEventDto(
    int Id,
    int CompanyId,
    string CrossingFolio,
    string TagNumber,
    string EconomicNumber,
    int? VehicleId,
    int? DriverId,
    string DriverName,
    int? TripAssignmentId,
    string TripFolio,
    DateTime CrossingDateTimeUtc,
    int? BoothId,
    string BoothCode,
    string BoothName,
    string LaneNumber,
    string BilledAxleClass,
    string AuthorizedAxleClass,
    decimal ChargedAmount,
    decimal ExpectedAmount,
    decimal DifferenceAmount,
    TollCrossingStatus Status,
    string VerificationSource,
    int? ConcessionaireInvoiceId,
    string InvoiceUuid,
    GpsVerificationStatus GpsVerificationStatus,
    DateTime? ReconciliationDateUtc,
    string ReconciledBy,
    string Comments,
    string AuditSignatureSha256
);

public record ReconcileTollCrossingCommand(
    int CrossingId,
    int TripAssignmentId,
    string TripFolio,
    int DriverId,
    string DriverName,
    string AuthorizedAxleClass,
    GpsVerificationStatus GpsStatus,
    string Notes
);

public record TollDiscrepancyAuditDto(
    int Id,
    int CompanyId,
    int CrossingEventId,
    string CrossingFolio,
    TollDiscrepancyType DiscrepancyType,
    string ExpectedValue,
    string BilledValue,
    decimal FinancialImpact,
    int? OperatorId,
    string OperatorName,
    int? SubcontractorCarrierId,
    string CarrierName,
    TollDiscrepancyResolution Resolution,
    string ResolvedBy,
    DateTime? ResolvedAtUtc,
    string SettlementFolio,
    string Notes
);

public record ResolveDiscrepancyCommand(
    int DiscrepancyId,
    TollDiscrepancyResolution Resolution,
    string SettlementFolio,
    string Notes
);

public record TollConcessionaireStatementDto(
    int Id,
    int CompanyId,
    int ProviderId,
    string ProviderName,
    string StatementFolio,
    DateTime StatementDateUtc,
    string InvoiceUuid,
    decimal TotalGrossAmount,
    decimal TotalVatAmount,
    decimal TotalNetAmount,
    int CrossingCount,
    int ReconciledCount,
    int DiscrepancyCount,
    TollStatementStatus Status,
    DateTime? ReconciledAtUtc,
    DateTime? ClosedAtUtc,
    string Notes
);

public record CreateConcessionaireStatementCommand(
    int ProviderId,
    string ProviderName,
    string StatementFolio,
    DateTime StatementDateUtc,
    string InvoiceUuid,
    decimal TotalGrossAmount,
    decimal TotalVatAmount,
    decimal TotalNetAmount,
    int CrossingCount,
    string Notes
);

public record ReconcileStatementWithInvoiceCommand(
    int StatementId,
    string InvoiceUuid,
    List<int> CrossingEventIds,
    string Notes
);

public record TollAuditKpisDto(
    int TotalBooths,
    int ActiveTags,
    int TotalCrossingsMonth,
    decimal TotalChargedMonth,
    int ReconciledCrossings,
    int PendingDiscrepancies,
    decimal FinancialImpactDiscrepancies,
    decimal DeductedToOperatorsMonth
);
