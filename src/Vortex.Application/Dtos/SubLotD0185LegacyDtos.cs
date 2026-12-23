using System;

namespace Vortex.Application.Dtos;

public record SaveFreightOrderLeasingLegacyRequest(
    int OrderId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string UnitEconomicNumber,
    DateTime LeasingStartDate,
    DateTime? LeasingEndDate,
    decimal DailyRate,
    decimal TotalAmount,
    string Currency = "MXN",
    string Comments = "");

public record FreightOrderLeasingLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string UnitEconomicNumber,
    DateTime LeasingStartDate,
    DateTime? LeasingEndDate,
    decimal DailyRate,
    decimal TotalAmount,
    string Currency,
    string Status,
    string Comments,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveFreightOrderExternalMetadataLegacyRequest(
    int OrderId,
    string ExternalSystem,
    string ExternalDocEntry,
    string ExternalDocNum,
    string AddendaType,
    string AddendaCustomerCode,
    string CustomField1 = "",
    string CustomField2 = "");

public record FreightOrderExternalMetadataLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string ExternalSystem,
    string ExternalDocEntry,
    string ExternalDocNum,
    string AddendaType,
    string AddendaCustomerCode,
    string CustomField1,
    string CustomField2,
    string SyncStatus,
    DateTime? LastSyncUtc,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveFreightOrderInstructionLetterLegacyRequest(
    int OrderId,
    string Folio,
    bool HasActiveLetter,
    int CarrierId,
    string CarrierName,
    decimal CarrierTariff,
    string Currency = "MXN");

public record FreightOrderInstructionLetterLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string Folio,
    bool HasActiveLetter,
    int CarrierId,
    string CarrierName,
    decimal CarrierTariff,
    string Currency,
    string Status,
    DateTime IssueDate,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record DeleteLeasingOrderLegacyRequest(
    int OrderId,
    bool HasActiveAssignments,
    string? Comments = null);

public record DeleteLeasingOrderLegacyResultDto(
    bool Success,
    string Message);

public record SalesAmountVisibilityLegacyRequest(
    int OrderId,
    bool HasPermissionVerImportes);

public record SalesAmountVisibilityLegacyResultDto(
    bool CanViewAmounts,
    decimal? SalesAmount,
    decimal? RateAmount,
    string Currency);
