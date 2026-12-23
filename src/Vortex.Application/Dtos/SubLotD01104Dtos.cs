using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =============================================================================
// L506 abcTesoreriaLayOutLiquidaciones | L507 abcTesoreriaLayoutLiquidacionesNF | L508 abcTesoreriaLayOutLiquidacionesSocios
// =============================================================================

public static class SettlementTreasuryScopes
{
    public const string Fiscal = "LIQUIDACIONES_FISCAL";
    public const string NonFiscal = "LIQUIDACIONES_NF";
    public const string Socios = "LIQUIDACIONES_SOCIOS";
}

public record SettlementTreasuryLayoutFilterDto(
    int CompanyId,
    string Scope,
    string Status = "PENDIENTE",
    string? SearchTerm = null,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null,
    string? ReferenceFilter = null
);

public record SettlementTreasuryBankAccountOptionDto(
    int BankAccountId,
    string AccountNumber,
    string BankCode,
    string BankName,
    string Currency,
    bool HasSameBankTemplate,
    bool HasInterbankTemplate,
    bool RequiresEvidenceOnReference
);

public record SettlementTreasuryDepositItemDto(
    int DepositItemId,
    int CompanyId,
    string Scope,
    int SettlementId,
    string OriginType,
    int BeneficiaryOrPartnerId,
    string BeneficiaryName,
    string Folio,
    int DestinationBankId,
    string DestinationBankName,
    string BeneficiaryBankAccount,
    string BeneficiaryClabe,
    decimal Amount,
    string Currency,
    bool BankReadyFlag,
    bool AccountingReadyFlag,
    string? BatchToken,
    int? WithdrawalBankAccountId,
    string PaymentMethodCode,
    int? CheckNumber,
    string? ReferenceNumber,
    DateTime? DepositDateUtc,
    int? LinkedJournalVoucherId,
    int? LinkedBankMovementId,
    bool HasEvidence,
    string? EvidenceFileName,
    string? EvidenceFileExtension,
    bool IsCfdiStamped,
    string? CfdiFiscalUuid,
    int CheckLabelPrintCount,
    string Status
);

public record StageSettlementTreasuryItemRequest(
    int CompanyId,
    string Scope,
    int SettlementId,
    string OriginType,
    int BeneficiaryOrPartnerId,
    string BeneficiaryName,
    string Folio,
    decimal Amount,
    string Currency,
    int DestinationBankId,
    string DestinationBankName,
    string BeneficiaryBankAccount,
    string BeneficiaryClabe,
    bool BankReadyFlag = true,
    bool AccountingReadyFlag = true,
    string? CfdiFiscalUuid = null,
    bool IsCfdiStamped = false,
    string? User = null
);

public record GenerateSettlementLayoutBatchRequest(
    int CompanyId,
    string Scope,
    int WithdrawalBankAccountId,
    IReadOnlyList<int> DepositItemIds,
    DateTime? ExecutionDateUtc = null,
    string? User = null
);

public record GenerateSettlementLayoutBatchResultDto(
    string BatchToken,
    string Scope,
    int SelectedCount,
    decimal TotalAmount,
    bool RequiresEvidenceOnReference,
    TreasuryLayoutExecutionArchiveDto? SameBankArchive,
    TreasuryLayoutExecutionArchiveDto? InterbankArchive,
    string? WarningMessage
);

public record SaveSettlementDepositReferenceRequest(
    int CompanyId,
    string Scope,
    int WithdrawalBankAccountId,
    int DepositItemId,
    string ReferenceNumber,
    string PaymentMethodCode = "03",
    int? CheckNumber = null,
    DateTime? DepositDateUtc = null,
    string? EvidenceFileName = null,
    string? EvidenceContentBase64 = null,
    string? User = null
);

public record SettlementPolicyPeriodResultDto(
    int ResultCode,
    bool Succeeded,
    string Message,
    SettlementTreasuryDepositItemDto? Deposit
);

public record SaveSettlementMassiveReferencesRequest(
    int CompanyId,
    string Scope,
    int WithdrawalBankAccountId,
    IReadOnlyList<int> DepositItemIds,
    string ReferenceNumber,
    DateTime? DepositDateUtc = null,
    string? User = null
);

public record SaveSettlementMassiveReferencesResultDto(
    int TotalSelected,
    int SucceededCount,
    IReadOnlyList<int> FailedDepositIds,
    string Message
);

public record GenerateSettlementPolicyWithoutRefRequest(
    int CompanyId,
    string Scope,
    int DepositItemId,
    int WithdrawalBankAccountId,
    DateTime? DepositDateUtc = null,
    string? User = null
);

public record CancelSettlementReferenceOrDepositRequest(
    int CompanyId,
    string Scope,
    int DepositItemId,
    string? Reason = null,
    string? User = null
);

public record UndoSettlementLayoutTokenRequest(
    int CompanyId,
    string Scope,
    string BatchToken,
    string? User = null
);

public record SettlementCheckLabelPrintDto(
    int DepositItemId,
    int CompanyId,
    string BeneficiaryName,
    decimal Amount,
    string Currency,
    string? ReferenceNumber,
    int? CheckNumber,
    DateTime? DepositDateUtc,
    string WithdrawalAccountNumber,
    int PrintCount
);

public record SettlementTimbradoCheckDto(
    int DepositItemId,
    string OriginType,
    bool IsStamped,
    string? CfdiFiscalUuid,
    int TimbradoCode
);

// =============================================================================
// L509 abcTesoreriaPensionAlimenticia.aspx
// =============================================================================

public record AlimonyTreasuryFilterDto(
    int CompanyId,
    int? ReceiptId = null,
    string? WorkerOrBeneficiary = null,
    int? BankId = null,
    string? Status = null,
    string? PeriodCode = null,
    int? PayrollNumber = null
);

public record AlimonyTreasuryDepositItemDto(
    int Id,
    int CompanyId,
    int ReceiptId,
    string Trabajador,
    string NombrePensionado,
    string? NoOficio,
    int IdBanco,
    string BancoNombre,
    int IdCuentaRetiro,
    string Periodo,
    int NoNomina,
    decimal ImporteNeto,
    DateTime FechaAplicacion,
    string? ConsecutivoBajio,
    string? Referencia,
    int? IdPoliza,
    bool EsFiniquito,
    bool EsTimbrado,
    string? BatchToken,
    string Estatus
);

public record StageAlimonyTreasuryDepositRequest(
    int CompanyId,
    int ReceiptId,
    string Trabajador,
    string NombrePensionado,
    string? NoOficio,
    int IdBanco,
    string BancoNombre,
    string Periodo,
    int NoNomina,
    decimal ImporteNeto,
    bool EsFiniquito = false,
    bool EsTimbrado = false,
    string? User = null
);

public record GenerateAlimonyTreasuryLayoutRequest(
    int CompanyId,
    int IdCuentaRetiro,
    IReadOnlyList<int> ReceiptIds,
    string? ConsecutivoBajio = null,
    DateTime? FechaAplicacion = null,
    string? User = null
);

public record GenerateAlimonyTreasuryLayoutResultDto(
    bool Succeeded,
    int Code,
    int PrimaryDepositId,
    string BatchToken,
    string FileName,
    string LayoutContent,
    string TipoTesoreria,
    int SelectedCount,
    string Message
);

public record SaveAlimonyTreasuryReferencesRequest(
    int CompanyId,
    IReadOnlyList<int> DepositIds,
    string Referencia,
    string? User = null
);

public record SaveAlimonyTreasuryReferencesResultDto(
    bool Succeeded,
    int ResultCode,
    int? PolicyId,
    string Message
);

// =============================================================================
// L510 abcTicket.aspx & L511 abcTicketTI.aspx
// =============================================================================

public record LegacyTicketAttachmentUploadDto(
    string DocumentType,
    string FileName,
    string ContentBase64
);

public record CreateLegacySupportTicketRequest(
    int CompanyId,
    string Title,
    string Description,
    int ClientPriorityId,
    bool IsVisibleToClient = true,
    string? RequesterUserName = null,
    IReadOnlyList<LegacyTicketAttachmentUploadDto>? Attachments = null
);

public record CreateLegacyTiTicketRequest(
    int CompanyId,
    string Title,
    string Description,
    string RequesterName,
    string Area,
    string EquipmentName,
    string? RequesterUserName = null,
    string? RequesterEmail = null,
    IReadOnlyList<LegacyTicketAttachmentUploadDto>? Attachments = null
);

public record LegacySupportTicketDto(
    int TicketId,
    int CompanyId,
    string TicketFolio,
    string OriginScreen,
    string Title,
    string Description,
    string Priority,
    int LegacyClientPriorityId,
    bool IsVisibleToClient,
    string RequesterUserName,
    string RequesterArea,
    string EquipmentName,
    string Status,
    int AttachmentsCount,
    bool EmailNotificationQueued,
    string? EmailNotificationRuleCode,
    DateTime CreatedAtUtc
);
