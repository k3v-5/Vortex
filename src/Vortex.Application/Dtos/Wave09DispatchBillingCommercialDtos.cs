using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record BindAgreementToTripBitacoraWave09Request(
    int CompanyId,
    int AssignmentOrderId,
    int CustomerAgreementId,
    string AgreementFolio,
    string PerformedBy = "SYSTEM");

public record LinkDepositToTripBitacoraWave09Request(
    int CompanyId,
    int AssignmentOrderId,
    int BankMovementId,
    string PerformedBy = "SYSTEM");

public record CfdiFiscalSearchWave09Dto(
    long Id,
    string Serie,
    string Folio,
    string? UuidSat,
    string RfcReceptor,
    decimal Total,
    string EstadoTimbrado);

public record LinkCancelledCfdiReplacementWave09Request(
    long CompanyId,
    long NewCfdiDocumentId,
    string CancelledUuidSat,
    string PerformedBy = "SYSTEM");

public record AgreementCargoItemWave09Dto(
    int Id,
    int CartaPorteDocumentId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    decimal WeightInKg,
    string? StccCode,
    string? CustomsTariffFraction,
    string? ForeignTradeUuid);

public record UpsertAgreementCargoItemWave09Request(
    int CompanyId,
    int CartaPorteDocumentId,
    int? CargoItemId,
    string SatProductServiceCode,
    string Description,
    decimal Quantity,
    decimal WeightInKg,
    string? StccCode = null,
    string? HazardousMaterialKey = null,
    string? CustomsTariffFraction = null,
    string? ForeignTradeUuid = null,
    bool IsDelete = false,
    string PerformedBy = "SYSTEM");

public record ConvertQuoteToAgreementWave09Request(
    int CompanyId,
    long QuoteId,
    int PaymentCreditDays = 30,
    string AgreementCategory = "REGULAR",
    string PerformedBy = "SYSTEM");

public record ConvertQuoteToAgreementWave09Response(
    int AgreementId,
    string AgreementFolio,
    decimal BaseTariffAmount,
    string Status);

public record ThirdPartyDepositChargeWave09Request(
    int CompanyId,
    int AgreementId,
    decimal ChargeAmount,
    bool IncludeVat16 = true,
    string Notes = "",
    string PerformedBy = "SYSTEM");

public record DistributorSearchWave09Dto(
    int BeneficiaryId,
    string LegalName,
    string TaxId,
    string DistributorCode,
    string CommercialZone,
    bool ExclusiveDealerAgreement);

public record LinkClientDistributorWave09Request(
    int CompanyId,
    int BeneficiaryId,
    string DistributorCode,
    string CommercialZone,
    decimal CommissionRatePercent,
    bool ExclusiveDealerAgreement = false,
    string PerformedBy = "SYSTEM");
