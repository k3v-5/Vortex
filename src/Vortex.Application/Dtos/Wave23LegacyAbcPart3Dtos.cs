using System;

namespace Vortex.Application.Dtos;

public record TreasuryComplementReconcileAccountingWave23Request(
    int CompanyId,
    int BankAccountId,
    string OperationKind,
    int? ExistingRecordId,
    decimal Amount,
    string Folio);

public record PettyCashExpenseVerificationWave23Request(
    int CompanyId,
    int FundId,
    string VerificationKind,
    decimal Amount,
    string ConceptCode);

public record AllyTollAgreementConfigWave23Request(
    int CompanyId,
    int? AllyId,
    int? AgreementId,
    string? TollBoothCode,
    decimal Amount,
    string OperationKind = "SAVE");

public record InvoiceProviderConceptBulkDownloadWave23Request(
    int CompanyId,
    string ConfigKind,
    string Code,
    string Description);

public record TireEntryConditionDamageWave23Request(
    int CompanyId,
    string ActionType,
    int? SelectedRecordId,
    string ConditionCode,
    string ConditionName);

public record YardConfigGateEntryExitWave23Request(
    int CompanyId,
    int YardLocationId,
    string MovementKind,
    string UnitEconomicNumber);

public record WorkshopEcmDieselWarehouseEntryWave23Request(
    int CompanyId,
    string ModuleKind,
    string ReferenceCode,
    decimal QuantityOrLiters);

public record PayrollCafeteriaUniformSchoolWave23Request(
    int CompanyId,
    int EmployeeId,
    string ConceptKind,
    decimal Amount);

public record GovernanceIsoDeviceEquipmentStateWave23Request(
    int CompanyId,
    string CatalogKind,
    string Code,
    string Title);

public record FleetTripConceptsDollyStatusWave23Request(
    int CompanyId,
    string CatalogKind,
    string Code,
    string Description);
