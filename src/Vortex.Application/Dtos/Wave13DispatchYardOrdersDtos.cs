using System;

namespace Vortex.Application.Dtos;

public record AssignTrailerOrTeamWave13Request(
    int CompanyId,
    int AssignmentOrderId,
    int UnitId,
    int PrimaryDriverId,
    string? Trailer1Number,
    string? Trailer2Number,
    bool IsOwnerOperator = false);

public record DepartureRevItemWave13Dto(
    int AssignmentOrderId,
    string Folio,
    string Status,
    string Origin,
    string Destination,
    DateTime CreatedAtUtc);

public record TripTrackingBitacoraWave13Request(
    int CompanyId,
    int AssignmentOrderId,
    string ActionType,
    string? CartaPorteFolio,
    string? LocationNotes,
    DateTime? EventDateUtc,
    bool CloseOperationally = false);

public record RelocateYardVinWave13Request(
    int CompanyId,
    string Vin,
    string NewBlockName,
    string NewRowName,
    string NewStallName,
    int? ParkingTerminalId = null);

public record ManageYardServiceWave13Request(
    int CompanyId,
    int TerminalId,
    string TargetVehicleEconomicNumber,
    string ServiceCode,
    string ServiceName,
    decimal Quantity,
    decimal UnitPrice,
    string? PerformedByOperatorName,
    string? EvidenceFileName = null,
    bool IsDelete = false,
    int? ExecutionId = null);

public record FreightPickupTrackingWave13Request(
    int CompanyId,
    int FreightOrderId,
    string ActionType,
    DateTime? PickupDateUtc,
    string? EvidenceFileName,
    string? ProductDescription,
    decimal? Quantity,
    string? Comments);

public record ManageFreightTariffChargeWave13Request(
    int CompanyId,
    int FreightOrderId,
    string ActionType,
    string ConceptCode,
    string ConceptDescription,
    decimal Subtotal,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    string Currency = "MXN",
    bool BillableToCustomer = true,
    int? ChargeId = null);

public record FreightTariffChargeWave13Dto(
    int ChargeId,
    int FreightOrderId,
    string ConceptCode,
    decimal Subtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Currency);

public record ManageDeliverySupportDocWave13Request(
    int CompanyId,
    int EntityId,
    string ActionType,
    string DocumentTypeName,
    string FileName,
    bool HasDamageLetter = false,
    string? Notes = null,
    int? AttachmentId = null);
