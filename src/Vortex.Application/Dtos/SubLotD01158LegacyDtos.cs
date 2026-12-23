using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L830: brwempresascrm.aspx
public record CrmCompanyDirectoryLegacyDto(
    int Id,
    int CompanyId,
    string CommercialName,
    string? LegalName,
    string? TaxRfc,
    int CompanyTypeId,
    string CompanyTypeName,
    string? IndustryName,
    string? Phone,
    string? Email,
    string? Website,
    string? ReferralChannelName,
    string? ReferralDetails,
    string Status,
    string? AssignedExecutiveNames);

public record SaveCrmCompanyDirectoryLegacyRequest(
    int CompanyId,
    int Id,
    string CommercialName,
    string? LegalName,
    string? TaxRfc,
    int CompanyTypeId,
    string CompanyTypeName,
    string? IndustryName,
    string? Phone,
    string? Email,
    string? Website,
    string? ReferralChannelName,
    string? ReferralDetails,
    string Status,
    string? AssignedExecutiveNames,
    string User);

// L831: brwEntradaAlmacen.aspx
public record WarehousePurchaseEntryMonitorLegacyDto(
    int Id,
    int CompanyId,
    string PurchaseOrderFolio,
    string SupplierName,
    string ProductCode,
    string PartDescription,
    string? DestinationUnit,
    int WarehouseId,
    string WarehouseName,
    string? InvoiceFolio,
    DateTime? EntryDateUtc,
    decimal OrderedQty,
    decimal ReceivedQty,
    decimal PendingDiffQty,
    string EntryStatus,
    bool CxPPolicyApplied);

public record WarehousePurchaseEntryQuerySummaryLegacyDto(
    int UniqueOrdersCount,
    IReadOnlyList<WarehousePurchaseEntryMonitorLegacyDto> Items);

public record UpsertWarehousePurchaseEntryLegacyRequest(
    int CompanyId,
    string PurchaseOrderFolio,
    string SupplierName,
    string ProductCode,
    string PartDescription,
    string? DestinationUnit,
    int WarehouseId,
    string WarehouseName,
    string? InvoiceFolio,
    DateTime? EntryDateUtc,
    decimal OrderedQty,
    decimal ReceivedQty,
    string EntryStatus,
    bool CxPPolicyApplied,
    string User);

// L832: brwEnvioReciboLiquidaciones.aspx
public record SettlementReceiptEmailDispatchLegacyDto(
    int Id,
    int CompanyId,
    int SettlementId,
    string SettlementFolio,
    int WorkerId,
    int PeriodId,
    string WorkerName,
    string? WorkerEmail,
    DateTime SettlementDateUtc,
    string? PdfAttachmentName,
    bool HasPdfGenerated,
    bool EmailSent,
    DateTime? EmailSentAtUtc);

public record UpsertSettlementReceiptEmailLegacyRequest(
    int CompanyId,
    int SettlementId,
    string SettlementFolio,
    int WorkerId,
    int PeriodId,
    string WorkerName,
    string? WorkerEmail,
    DateTime SettlementDateUtc,
    string? PdfAttachmentName,
    bool HasPdfGenerated,
    string User);

public record SendSettlementReceiptsEmailLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> SettlementIds,
    string User);

// L833: brwequipopermisionarios.aspx
public record PermitCarrierEquipmentRosterLegacyDto(
    int Id,
    int CompanyId,
    string EconomicNumber,
    string LicensePlate,
    string VehicleYear,
    string VehicleConfiguration,
    string DriverFullName,
    string DriverLicenseNumber,
    string? Trailer1Plate,
    string InsuranceCarrier,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationDateUtc,
    bool IsInsuranceExpired,
    string Status);

public record UpsertPermitCarrierEquipmentLegacyRequest(
    int CompanyId,
    string EconomicNumber,
    string LicensePlate,
    string VehicleYear,
    string VehicleConfiguration,
    string DriverFullName,
    string DriverLicenseNumber,
    string? Trailer1Plate,
    string InsuranceCarrier,
    string InsurancePolicyNumber,
    DateTime InsuranceExpirationDateUtc,
    string Status,
    string User);

// L834: brwespecificacionesdecentrodecosto.aspx
public record CostCenterSpecificationLineLegacyDto(
    int Id,
    string SpecCategory,
    int ItemNumber,
    string EntityName,
    string CostCenterCode,
    decimal Amount,
    bool IsActive);

public record CostCenterSpecificationsGroupedLegacyDto(
    decimal BaseTotal,
    decimal CarrierRackTotal,
    decimal WorkerTotal,
    IReadOnlyList<CostCenterSpecificationLineLegacyDto> BaseItems,
    IReadOnlyList<CostCenterSpecificationLineLegacyDto> CarrierRackItems,
    IReadOnlyList<CostCenterSpecificationLineLegacyDto> WorkerItems);

public record UpsertCostCenterSpecificationLegacyRequest(
    int CompanyId,
    string SpecCategory,
    int ItemNumber,
    string EntityName,
    string CostCenterCode,
    decimal Amount,
    bool IsActive,
    string User);

// L835: brwEstadoResultados.aspx
public record IncomeStatementReportRowLegacyDto(
    int Id,
    int ConceptId,
    string ConceptCode,
    string ConceptName,
    string SubtitleGroup,
    decimal ActualAmount,
    decimal BudgetAmount,
    decimal VarianceAmount,
    decimal KilometersTotal,
    decimal CostPerKm,
    decimal BudgetCostPerKm,
    string? DrilldownToken);

public record IncomeStatementReportSummaryLegacyDto(
    string StatementType,
    bool ShowReportFormatSwitch,
    bool CompareAgainstBudget,
    decimal TotalActualAmount,
    decimal TotalBudgetAmount,
    decimal TotalVarianceAmount,
    IReadOnlyList<IncomeStatementReportRowLegacyDto> Lines);

public record UpsertIncomeStatementLineLegacyRequest(
    int CompanyId,
    int ReportConfigId,
    int CostCenterId,
    int PeriodYear,
    int PeriodMonth,
    int ConceptId,
    string ConceptCode,
    string ConceptName,
    string SubtitleGroup,
    string StatementType,
    decimal ActualAmount,
    decimal BudgetAmount,
    decimal KilometersTotal,
    string? DrilldownToken,
    string User);
