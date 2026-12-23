using System;

namespace Vortex.Application.Dtos;

public record ManualBankReconciliationWave09Request(
    int CompanyId,
    int BankMovementId,
    int? RelatedInvoiceId = null,
    string ActionType = "CONCILIAR",
    string PerformedBy = "SYSTEM");

public record ManualBankReconciliationWave09Response(
    int BankMovementId,
    string MovementFolio,
    decimal Amount,
    string Status);

public record AttachDirectDepositEvidenceWave09Request(
    int CompanyId,
    int DepositoId,
    string TipoDocumento,
    string NombreArchivo,
    string StoragePath,
    string PerformedBy = "SYSTEM");

public record ConfirmPettyCashDeliveryWave09Request(
    int CompanyId,
    int PettyCashTransactionId,
    string ConfirmationUser,
    string Notes = "");

public record ConfirmPettyCashReplenishmentWave09Request(
    int CompanyId,
    int MovementAuthRecordId,
    int PettyCashFundId,
    string ConfirmationUser);

public record ConfirmFuelLitersWave09Request(
    int CompanyId,
    int FuelLoadingEventId,
    decimal ConfirmedLiters,
    string PerformedBy = "SYSTEM");

public record SaveEcmDownloadAttachmentWave09Request(
    int CompanyId,
    int DownloadRecordId,
    string DocumentType,
    string FileName,
    string StoragePath,
    string PerformedBy = "SYSTEM");

public record ConfirmSparePartQuantityWave09Request(
    int CompanyId,
    int RequisitionId,
    decimal QuantityDispatched,
    string PerformedBy = "SYSTEM");

public record RemoveWarehouseProductStockWave09Request(
    long CompanyId,
    long StockItemId,
    decimal QuantityToRemove,
    string Reason = "",
    string PerformedBy = "SYSTEM");

public record DismountUnitTireWave09Request(
    int CompanyId,
    int UnitId,
    string TireSerialOrPosition,
    string RemovalReason,
    string TargetWarehouseCode,
    string PerformedBy = "SYSTEM");

public record ManagePurchaseOrderAttachmentWave09Request(
    int CompanyId,
    int PurchaseOrderId,
    string FileName,
    string StorageUrl,
    bool VisibleInPayables = true,
    string PerformedBy = "SYSTEM");
