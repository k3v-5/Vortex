using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FleetOwnerSummaryLegacyDto(
    int Id,
    int CompanyId,
    string FullName,
    string TaxIdRfc,
    bool IsPermisionario,
    decimal CommissionPercentage,
    bool StampOnDispatch,
    string Status);

public record FleetOwnerDetailLegacyDto(
    int Id,
    int CompanyId,
    string FullName,
    string TaxIdRfc,
    decimal CommissionPercentage,
    bool IsPermisionario,
    bool StampOnDispatch,
    decimal PartnerTariff,
    int AccountingAccountId,
    string AccountingAccountName,
    string Observations,
    string EmployerRegistrationKey,
    string ExpensePolicy,
    string AuthorizedExpenseCaptureUsers,
    string FiscalDataNotes,
    bool CanSettle,
    bool ReceivesAdvances,
    bool ReceivesComplements,
    bool ReceivesDieselVouchers,
    bool FuelEnabled,
    bool MaintenanceOrderEnabled,
    bool AssignTiresEnabled,
    bool EcmDownloadEnabled,
    bool ExpressExitEnabled,
    bool ForeignLineEnabled,
    bool HasLogo,
    string CountryName,
    int StateId,
    string StateName,
    int MunicipalityId,
    string MunicipalityName,
    string Neighborhood,
    string Street,
    string ExteriorNumber,
    string InteriorNumber,
    string PostalCode,
    string FiscalBusinessName,
    string FiscalRegime,
    string FiscalPostalCode,
    string CerFileName,
    string KeyFileName,
    bool HasCsdPassword,
    DateTime? CerExpirationDateUtc,
    FleetOwnerBonusConfigDto BonusConfig,
    FleetOwnerBonusConceptMappingDto BonusConcepts);

public record FleetOwnerBonusConfigDto(
    bool PagoDeRepartos,
    bool BonoFinSemana,
    int ViajeBonoFinSemana,
    bool Sabado,
    bool Domingo,
    decimal ImporteBonoFinSemana,
    bool BonoRegional,
    int ViajeBonoRegional,
    decimal ImporteBonoRegional,
    bool VaciosConfirmados,
    decimal ImporteVaciosConfirmados,
    bool ViajesLocales,
    bool ExcesoTonelaje,
    int ViajeExcesoTonelaje,
    decimal ImporteExcesoTonelaje);

public record FleetOwnerBonusConceptMappingDto(
    int IdConceptoPagoDeRepartos,
    string ConceptoPagoDeRepartos,
    int IdConceptoBonoFinSemana,
    string ConceptoBonoFinSemana,
    int IdConceptoBonoRegional,
    string ConceptoBonoRegional,
    int IdConceptoVaciosConfirmados,
    string ConceptoVaciosConfirmados,
    int IdConceptoViajesLocales,
    string ConceptoViajesLocales,
    int IdConceptoExcesoTonelaje,
    string ConceptoExcesoTonelaje);

public record SaveFleetOwnerLegacyRequest(
    int Id,
    int CompanyId,
    string FullName,
    string TaxIdRfc,
    decimal CommissionPercentage,
    bool IsPermisionario,
    bool StampOnDispatch,
    decimal PartnerTariff,
    int AccountingAccountId,
    string AccountingAccountName,
    string Observations,
    string EmployerRegistrationKey,
    string ExpensePolicy,
    string AuthorizedExpenseCaptureUsers,
    string FiscalDataNotes,
    bool CanSettle,
    bool ReceivesAdvances,
    bool ReceivesComplements,
    bool ReceivesDieselVouchers,
    bool FuelEnabled,
    bool MaintenanceOrderEnabled,
    bool AssignTiresEnabled,
    bool EcmDownloadEnabled,
    bool ExpressExitEnabled,
    bool ForeignLineEnabled,
    string CountryName,
    int StateId,
    string StateName,
    int MunicipalityId,
    string MunicipalityName,
    string Neighborhood,
    string Street,
    string ExteriorNumber,
    string InteriorNumber,
    string PostalCode,
    string FiscalBusinessName,
    string FiscalRegime,
    string FiscalPostalCode,
    FleetOwnerBonusConfigDto BonusConfig,
    FleetOwnerBonusConceptMappingDto BonusConcepts,
    string User = "SYSTEM");

public record FleetOwnerAdditionalConceptDto(
    int Id,
    int FleetOwnerProfileId,
    string OperatorType,
    bool DeliveryEnabled,
    bool PickupEnabled,
    decimal AmountMxn);

public record SaveFleetOwnerAdditionalConceptRequest(
    int FleetOwnerProfileId,
    string OperatorType,
    bool DeliveryEnabled,
    bool PickupEnabled,
    decimal AmountMxn,
    string User = "SYSTEM");

public record FleetOwnerLocalTripRateDto(
    int Id,
    int FleetOwnerProfileId,
    int InitialTripId,
    int FinalTripId,
    decimal AmountMxn);

public record SaveFleetOwnerLocalTripRateRequest(
    int FleetOwnerProfileId,
    int InitialTripId,
    int FinalTripId,
    decimal AmountMxn,
    string User = "SYSTEM");

public record FleetOwnerBankAccountDto(
    int Id,
    int FleetOwnerProfileId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string CurrencyCode,
    string BeneficiaryName,
    string Status);

public record SaveFleetOwnerBankAccountRequest(
    int FleetOwnerProfileId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string CurrencyCode,
    string BeneficiaryName,
    string User = "SYSTEM");

public record UploadFleetOwnerCsdFileRequest(
    string FileName,
    byte[] FileBytes,
    string User = "SYSTEM");

public record SaveFleetOwnerCsdPasswordRequest(
    string Password,
    string User = "SYSTEM");

public record FleetOwnerCsdMetadataDto(
    int FleetOwnerProfileId,
    string CerFileName,
    DateTime? CerExpirationDateUtc,
    string KeyFileName,
    bool HasCsdPassword,
    bool HasCerFile,
    bool HasKeyFile);

public record FleetOwnerTemplateLinkDto(
    int Id,
    int FleetOwnerProfileId,
    int TemplateId,
    string TemplateType,
    string TemplateCode);

public record AddFleetOwnerTemplateRequest(
    int FleetOwnerProfileId,
    int TemplateId,
    string TemplateType,
    string TemplateCode,
    string User = "SYSTEM");

public record FleetOwnerRuleSettingDto(
    int Id,
    int FleetOwnerProfileId,
    string RuleCode,
    string RuleDescription,
    bool IsEnabled);

public record ToggleFleetOwnerRuleRequest(
    string RuleCode,
    string? RuleDescription,
    bool IsEnabled,
    string User = "SYSTEM");

public record FleetOwnerDocumentAttachmentDto(
    int Id,
    int FleetOwnerProfileId,
    int DocumentTypeId,
    string DocumentName,
    string FilePath);
