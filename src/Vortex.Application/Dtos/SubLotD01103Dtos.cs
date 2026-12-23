using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveMobileTelephonyCorporateAccountLegacyRequest(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountDescription,
    bool IsParentAccount,
    string? CarrierName,
    decimal CreditLimitAmount,
    string? Status,
    string? Notes,
    string? User);

public record SaveMobileTelephonyDeviceLegacyRequest(
    int Id,
    int CompanyId,
    string Brand,
    string Model,
    string Imei,
    string? SerialNumber,
    string? InternalStorage,
    bool HasSdSlot,
    string? Processor,
    string? FrontCamera,
    string? RearCamera,
    decimal CommercialValue,
    DateTime PurchaseDateUtc,
    string? Supplier,
    string? Status,
    string? DeviceType,
    string? OperatingSystem,
    int BatteryHealthPercentage,
    string? MacAddressWifi,
    bool MdmEnrolled,
    string? Notes,
    string? User);

public record SaveMobileTelephonyDataPlanLegacyRequest(
    int Id,
    int CompanyId,
    string PlanName,
    string? IncludedMinutesAllCarriers,
    string? IncludedMinutesVpn,
    string? IncludedSms,
    string? IncludedDataGigabytes,
    decimal MonthlyRentPrice,
    string? Status,
    bool IsUnlimitedSocialMedia,
    int SpeedThrottleAfterCapKbps,
    string? Notes,
    string? User);

public record UpdateReeferUnitAssetLegacyRequest(
    int Id,
    int CompanyId,
    string EquipmentCode,
    string SerialNumber,
    string Brand,
    string Model,
    int ModelYear,
    string RefrigerantType,
    int SupportedZonesCount,
    decimal EngineHoursAccumulated,
    decimal ElectricStandbyHoursAccumulated,
    string? AssignedTrailerEconomicNumber,
    decimal AuxiliaryTankCapacityLiters,
    string? TelematicsModemImei,
    string? OperationalStatus,
    DateTime? LastServiceDateUtc,
    decimal? NextServiceDueHours,
    string? Notes,
    string? User);

public record FleetUnitSubTypeClassLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    string Status);

public record SaveFleetUnitSubTypeClassLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    string? Status,
    string? User);

public record ReeferUnitSubTypeLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    int VehicleLoadCapacity,
    int? SubTypeClassId,
    string SubTypeClassName,
    bool IsRefrigerated,
    bool ShowInServiceRequest,
    string Status);

public record SaveReeferUnitSubTypeLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    int VehicleLoadCapacity,
    int? SubTypeClassId,
    bool IsRefrigerated,
    bool ShowInServiceRequest,
    string? Status,
    string? User);

public record TreasuryLayoutTemplateLegacyDto(
    int Id,
    int CompanyId,
    int BankId,
    string BankCode,
    string BankName,
    string LayoutName,
    string TreasuryType,
    bool IsSameBank,
    string FileExtension,
    string FieldDelimiter,
    bool IncludeHeader,
    bool IncludeSummary,
    string? LegacyLayoutCode,
    bool IsActive);

public record SaveTreasuryLayoutTemplateLegacyRequest(
    int Id,
    int CompanyId,
    int BankId,
    string BankCode,
    string BankName,
    string LayoutName,
    string TreasuryType,
    bool IsSameBank,
    string? FileExtension,
    string? FieldDelimiter,
    bool IncludeHeader,
    bool IncludeSummary,
    string? LegacyLayoutCode,
    bool IsActive,
    string? User);

public record TreasuryLayoutBankAccountLookupDto(
    int BankAccountId,
    int BankId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    int? CheckFormatId,
    int? PolicyGenerationMode,
    bool SkipClientDepositPolicy,
    int? SameBankLayoutId,
    int? InterbankLayoutId);

public record TreasuryBusinessUnitLookupDto(
    int Id,
    string Code,
    string Name);

public record TreasuryLayoutDepositItemDto(
    int Id,
    int CompanyId,
    string TreasuryScope,
    string SourceEntityType,
    int SourceEntityId,
    string Folio,
    string DepositKind,
    string BusinessUnitName,
    int BeneficiaryEmployeeId,
    string BeneficiaryName,
    int DestinationBankId,
    string DestinationBankName,
    string BeneficiaryBankAccount,
    string BeneficiaryClabe,
    string BeneficiaryCardNumber,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    bool BankReadyFlag,
    bool AccountingReadyFlag,
    string? BatchToken,
    int? WithdrawalBankAccountId,
    int? LayoutTemplateId,
    string PaymentMethodCode,
    int? CheckNumber,
    string? CheckFormatCode,
    string? ReferenceNumber,
    DateTime? DepositDateUtc,
    DateTime? MovementDateUtc,
    int? LinkedBankMovementId,
    int? LinkedJournalVoucherId,
    bool HasJournalVoucher,
    int? LinkedAgreementId,
    int? LinkedSettlementId,
    bool HasPendingExpenseSettlement,
    string Status);

public record StageTreasuryLayoutDepositItemRequest(
    int CompanyId,
    string TreasuryScope,
    string SourceEntityType,
    int SourceEntityId,
    string Folio,
    string DepositKind,
    string? BusinessUnitName,
    int BeneficiaryEmployeeId,
    string BeneficiaryName,
    int DestinationBankId,
    string DestinationBankName,
    string? BeneficiaryBankAccount,
    string? BeneficiaryClabe,
    string? BeneficiaryCardNumber,
    decimal Amount,
    string? Currency,
    decimal ExchangeRate,
    bool BankReadyFlag,
    bool AccountingReadyFlag,
    int? LinkedAgreementId,
    int? LinkedSettlementId,
    bool HasPendingExpenseSettlement,
    DateTime? DepositDateUtc,
    string? Notes,
    string? User);

public record ValidateTreasuryLayoutRequest(
    int CompanyId,
    int WithdrawalBankAccountId,
    List<int> DepositItemIds,
    bool ValidateSameCurrency = true);

public record TreasuryLayoutItemValidationIssueDto(
    int DepositItemId,
    string Folio,
    bool Passed,
    string Reason);

public record TreasuryLayoutValidationResultDto(
    bool IsValid,
    int ValidItemsCount,
    int InvalidItemsCount,
    decimal TotalValidAmount,
    string? SameBankLayoutName,
    string? InterbankLayoutName,
    IReadOnlyList<TreasuryLayoutItemValidationIssueDto> Issues);

public record GenerateTreasuryLayoutBatchLegacyRequest(
    int CompanyId,
    int WithdrawalBankAccountId,
    List<int> DepositItemIds,
    DateTime? ExecutionDateUtc,
    string? User);

public record TreasuryLayoutExecutionArchiveDto(
    int Id,
    int CompanyId,
    string TreasuryScope,
    string BatchToken,
    int WithdrawalBankAccountId,
    int? LayoutTemplateId,
    bool IsSameBank,
    int ItemsCount,
    decimal TotalAmount,
    string FileName,
    string LayoutContent,
    string ContentSha256,
    string Status,
    DateTime GeneratedAtUtc,
    string GeneratedBy);

public record TreasuryLayoutGeneratedBatchLegacyDto(
    string BatchToken,
    int WithdrawalBankAccountId,
    int SameBankItemsCount,
    decimal SameBankAmount,
    int InterbankItemsCount,
    decimal InterbankAmount,
    int? TreasuryLayOutBatchId,
    IReadOnlyList<TreasuryLayoutExecutionArchiveDto> Archives);

public record SaveTreasuryDepositReferenceItemRequest(
    int DepositItemId,
    string ReferenceNumber,
    string PaymentMethodCode,
    int? CheckNumber,
    string? CheckFormatCode,
    DateTime? DepositDateUtc,
    DateTime? MovementDateUtc);

public record SaveTreasuryDepositReferencesLegacyRequest(
    int CompanyId,
    int WithdrawalBankAccountId,
    List<SaveTreasuryDepositReferenceItemRequest> Items,
    bool SkipPolicy = false,
    string? User = null);

public record GenerateTreasuryPolicyWithoutReferenceRequest(
    int CompanyId,
    int DepositItemId,
    int WithdrawalBankAccountId,
    DateTime? DepositDateUtc,
    string? User = null);

public record CancelTreasuryDepositReferenceRequest(
    int CompanyId,
    int DepositItemId,
    string? Reason,
    string? User = null);

public record CancelTreasuryLayoutDepositRequest(
    int CompanyId,
    int DepositItemId,
    string? Reason,
    string? User = null);

public record UndoTreasuryLayoutByTokenRequest(
    int CompanyId,
    string BatchToken,
    string? User = null);

public record LastCheckNumberLegacyDto(
    int BankAccountId,
    int LastCheckNumber,
    int NextSuggestedCheckNumber);

public record TreasuryLayoutExportRowDto(
    int DepositItemId,
    string Folio,
    string DepositKind,
    string BatchToken,
    string BeneficiaryName,
    string DestinationBankName,
    string BeneficiaryBankAccount,
    string BeneficiaryClabe,
    string BeneficiaryCardNumber,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string PaymentMethodCode,
    int? CheckNumber,
    string ReferenceNumber,
    DateTime? DepositDateUtc,
    string Status);

public record TreasuryLayoutExportResultDto(
    int TotalRows,
    decimal TotalAmount,
    string CsvContent,
    IReadOnlyList<TreasuryLayoutExportRowDto> Rows);
