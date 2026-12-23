namespace Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;

public record CrossBorderForeignTradeKpiDto(
    int TotalPedimentosValidated,
    decimal TotalPedimentosValueUsd,
    int ActiveTariffFractionsCount,
    int StampedInvoicesCount,
    decimal TotalReceivablesBalanceUsd,
    int PendingInterchangesCount,
    decimal CurrentUsdExchangeRate,
    int ActiveCustomsAgenciesCount
);

public record ForeignTradeCustomsDeclarationDto(
    int Id,
    int CompanyId,
    string DeclarationNumber,
    string CustomsOfficeCode,
    string CustomsBrokerPatent,
    string OperationType,
    string CustomsRegimeCode,
    DateTime ValidationDateUtc,
    DateTime? PaymentDateUtc,
    decimal ExchangeRate,
    decimal TotalCustomsValueMxn,
    decimal TotalUsdValue,
    decimal TotalDutiableValueMxn,
    decimal TotalVatMxn,
    string Status,
    string RectificationDeclarationNumber,
    string Remarks,
    DateTime CreatedAtUtc
);

public record CreateCustomsDeclarationRequest(
    int CompanyId,
    string DeclarationNumber,
    string CustomsOfficeCode,
    string CustomsBrokerPatent,
    string OperationType,
    string CustomsRegimeCode,
    decimal ExchangeRate,
    decimal TotalCustomsValueMxn,
    decimal TotalUsdValue,
    decimal TotalDutiableValueMxn,
    decimal TotalVatMxn,
    string Remarks
);

public record UpdateCustomsDeclarationStatusRequest(
    int Id,
    int CompanyId,
    string NewStatus,
    DateTime? PaymentDateUtc,
    string? RectificationNumber,
    string? Remarks
);

public record CrossBorderTariffClassificationItemDto(
    int Id,
    int CompanyId,
    string TariffFractionCode,
    string NicoCode,
    string SatProductServiceCode,
    string SatUnitCode,
    string CommercialDescription,
    decimal ImportDutyPercent,
    decimal ExportDutyPercent,
    bool IsRegulated,
    DateTime EffectiveFromDate,
    DateTime? EffectiveToDate,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateTariffClassificationRequest(
    int CompanyId,
    string TariffFractionCode,
    string NicoCode,
    string SatProductServiceCode,
    string SatUnitCode,
    string CommercialDescription,
    decimal ImportDutyPercent,
    decimal ExportDutyPercent,
    bool IsRegulated
);

public record ForeignTradeCommercialInvoiceDto(
    int Id,
    int CompanyId,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    string CustomerTaxId,
    string CustomerName,
    string OperationType,
    string IncotermCode,
    int Subdivision,
    bool CertificateOfOrigin,
    string CertificateOfOriginNumber,
    string ReliableExporterNumber,
    decimal ExchangeRate,
    decimal TotalAmountUsd,
    decimal TotalAmountMxn,
    string SatStampStatus,
    string XmlSatPath,
    string PdfInvoicePath,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateForeignTradeInvoiceRequest(
    int CompanyId,
    string InvoiceFolio,
    string CustomerTaxId,
    string CustomerName,
    string OperationType,
    string IncotermCode,
    int Subdivision,
    bool CertificateOfOrigin,
    string? CertificateOfOriginNumber,
    string? ReliableExporterNumber,
    decimal ExchangeRate,
    decimal TotalAmountUsd,
    string? Notes
);

public record StampForeignTradeInvoiceRequest(
    int Id,
    int CompanyId,
    string FiscalUuid,
    string XmlSatPath,
    string PdfInvoicePath
);

public record CrossBorderCarrierInterchangeDto(
    int Id,
    int CompanyId,
    string InterchangeFolio,
    string EquipmentNumber,
    string EquipmentType,
    string EquipmentOwnerCarrier,
    string UsCarrierDot,
    string UsCarrierMc,
    string UsCarrierScac,
    string InterchangeType,
    string BridgePortOfEntry,
    DateTime InspectionDateTimeUtc,
    bool CtpatInspectionPassed,
    int DamageCount,
    string DamageDescription,
    string SecuritySeal1,
    string SecuritySeal2,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCarrierInterchangeRequest(
    int CompanyId,
    string InterchangeFolio,
    string EquipmentNumber,
    string EquipmentType,
    string EquipmentOwnerCarrier,
    string UsCarrierDot,
    string UsCarrierMc,
    string UsCarrierScac,
    string InterchangeType,
    string BridgePortOfEntry,
    bool CtpatInspectionPassed,
    string SecuritySeal1,
    string SecuritySeal2
);

public record RecordInterchangeDamageRequest(
    int Id,
    int CompanyId,
    int DamageCount,
    string DamageDescription,
    string Status
);

public record CustomsBrokerAgencyRecordDto(
    int Id,
    int CompanyId,
    string AgencyCode,
    string AgencyTradeName,
    string LegalName,
    string TaxId,
    string PatentNumber,
    string PrincipalBrokerName,
    string BorderCrossingPort,
    string ContactEmail,
    string ContactPhone,
    int CreditDays,
    decimal CreditLimitUsd,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCustomsBrokerAgencyRequest(
    int CompanyId,
    string AgencyCode,
    string AgencyTradeName,
    string LegalName,
    string TaxId,
    string PatentNumber,
    string PrincipalBrokerName,
    string BorderCrossingPort,
    string ContactEmail,
    string ContactPhone,
    int CreditDays,
    decimal CreditLimitUsd
);

public record CrossBorderReceivableAccountDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    string InvoiceFolio,
    string CustomerTaxId,
    string CustomerName,
    decimal OriginalAmountUsd,
    decimal BalanceDueUsd,
    DateTime DueDateUtc,
    int CreditDays,
    string Status,
    DateTime? LastPaymentDateUtc,
    decimal TotalPaidUsd,
    string Currency,
    string ContrareciboFolio,
    DateTime CreatedAtUtc
);

public record ApplyReceivablePaymentRequest(
    int Id,
    int CompanyId,
    decimal PaymentAmountUsd,
    string ContrareciboFolio,
    DateTime PaymentDateUtc
);

public record ExchangeRateCalculationDto(
    string BaseCurrency,
    string TargetCurrency,
    decimal ExchangeRate,
    decimal AmountInBase,
    decimal ConvertedAmount,
    DateTime RateDateUtc,
    string Source
);

public record CalculateExchangeRateRequest(
    decimal AmountInUsd,
    decimal? CustomRate,
    int CompanyId
);
