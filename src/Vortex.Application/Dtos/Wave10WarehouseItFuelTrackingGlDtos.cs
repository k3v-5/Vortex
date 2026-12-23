using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record UpdateRelatedWarehouseProductWave10Request(
    long CompanyId,
    long StockItemId,
    string BinLocation,
    decimal MinimumStock,
    string PerformedBy = "SYSTEM");

public record AssignWarehouseEntrySerialsWave10Request(
    long CompanyId,
    long StockItemId,
    IReadOnlyList<string> SerialNumbers,
    bool ClearSerials = false,
    string PerformedBy = "SYSTEM");

public record ComputerAssignmentItemWave10Dto(
    int AssignmentId,
    int WorkerId,
    string WorkerName,
    int ComputerAssetId,
    string Status,
    string Observations);

public record AssignItAccessoriesWave10Request(
    int CompanyId,
    int ComputerAssignmentId,
    IReadOnlyList<string> AccessoryLabels,
    string PerformedBy = "SYSTEM");

public record FuelAuthorizationDispatchWave10Request(
    int CompanyId,
    int FuelLoadingEventId,
    string RecipientEmails,
    decimal AuthorizedLiters,
    string PerformedBy = "SYSTEM");

public record UpdateLogisticsTrackingWave10Request(
    int CompanyId,
    int AssignmentOrderId,
    int TripLogId,
    string Category,
    string Comments,
    bool FinishRoute = false,
    string PerformedBy = "SYSTEM");

public record PnlConceptDetailWave10Dto(
    int AccountId,
    string AccountCode,
    string AccountName,
    string SatGroupCode,
    string? SatGroupDescription);

public record BindPnlTitleWave10Request(
    int CompanyId,
    int AccountId,
    string StatementTitleGroup,
    string PerformedBy = "SYSTEM");

public record ManageDigitalAttachmentWave10Request(
    int CompanyId,
    string EntityType,
    string EntityId,
    string DocumentTypeName,
    string FileName,
    string FilePath,
    bool IsDelete = false,
    int? AttachmentId = null,
    string PerformedBy = "SYSTEM");
