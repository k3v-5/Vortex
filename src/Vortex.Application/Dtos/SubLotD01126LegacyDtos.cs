using System;

namespace Vortex.Application.Dtos;

// 1. Weights and Dimensions NOM-012 (brwauditoriapesosdimensiones.aspx)
public record WeightsDimensionsAuditDto(
    long Id,
    int CompanyId,
    string Folio,
    long UnitId,
    long? Trailer1Id,
    long? Trailer2Id,
    long? DollyId,
    string ConfigurationType,
    decimal GrossWeightKg,
    decimal AllowedWeightKg,
    decimal WeightOverloadKg,
    decimal TotalLengthMeters,
    decimal AllowedLengthMeters,
    decimal LengthExcessMeters,
    DateTime AuditDate,
    string AuditLocation,
    string InspectorName,
    string Status,
    decimal FineAmount,
    string Notes
);

public record WeightsDimensionsAuditFilterDto(
    DateTime? StartDate,
    DateTime? EndDate,
    string? ConfigurationType,
    string? Status,
    long? UnitId,
    int Page = 1,
    int PageSize = 25
);

public record CreateWeightsDimensionsAuditRequest(
    string Folio,
    long UnitId,
    long? Trailer1Id,
    long? Trailer2Id,
    long? DollyId,
    string ConfigurationType,
    decimal GrossWeightKg,
    decimal TotalLengthMeters,
    DateTime AuditDate,
    string AuditLocation,
    string InspectorName,
    string Notes
);

public record Nom012ConfigValidationDto(
    string ConfigurationType,
    decimal AllowedWeightKg,
    decimal AllowedLengthMeters,
    bool IsAllowedOnRoadType
);

// 2. Supplier Fiscal Risk SAT 69-B (brwauditoriariesgoproveedoresfiscal.aspx)
public record SupplierFiscalRiskAuditDto(
    long Id,
    int CompanyId,
    long VendorId,
    string Rfc,
    string CompanyName,
    string SatBlacklistStatus,
    DateTime? PublicationDate,
    DateTime? DofPublicationDate,
    string RiskLevel,
    decimal TotalInvoicedAmount,
    int TotalInvoicesCount,
    DateTime AuditDate,
    string AuditorNotes,
    bool RequiresLegalReview,
    string Status
);

public record SupplierFiscalRiskFilterDto(
    string? Rfc,
    string? SatBlacklistStatus,
    string? RiskLevel,
    bool? RequiresLegalReview,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 25
);

public record UpdateSupplierRiskStatusRequest(
    string SatBlacklistStatus,
    string RiskLevel,
    string AuditorNotes,
    bool RequiresLegalReview,
    string Status
);

public record BatchSupplierRiskScanRequest(
    long[] VendorIds,
    string ScanReason
);

// 3. Pneumatic System Audit (brwauditoriasistemasneumaticos.aspx)
public record PneumaticSystemAuditDto(
    long Id,
    int CompanyId,
    long UnitId,
    long? TrailerId,
    DateTime AuditDate,
    long AuditorTechnicianId,
    decimal SystemPressurePsi,
    decimal GovernorCutOutPressurePsi,
    decimal GovernorCutInPressurePsi,
    decimal PressureLeakRatePsiPerMin,
    string AirCompressorStatus,
    string DesiccantDryerStatus,
    string TireInflationSystemStatus,
    int DefectsFoundCount,
    bool PassedAudit,
    string SemaphoreStatus,
    long? CorrectiveWorkOrderId,
    string Observations
);

public record PneumaticSystemAuditFilterDto(
    long? UnitId,
    long? AuditorTechnicianId,
    bool? PassedAudit,
    string? SemaphoreStatus,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 25
);

public record CreatePneumaticSystemAuditRequest(
    long UnitId,
    long? TrailerId,
    DateTime AuditDate,
    long AuditorTechnicianId,
    decimal SystemPressurePsi,
    decimal GovernorCutOutPressurePsi,
    decimal GovernorCutInPressurePsi,
    decimal PressureLeakRatePsiPerMin,
    string AirCompressorStatus,
    string DesiccantDryerStatus,
    string TireInflationSystemStatus,
    int DefectsFoundCount,
    string Observations
);

public record PneumaticSystemSummaryMetricsDto(
    int TotalAudits,
    int TotalPassed,
    int TotalFailed,
    int GreenCount,
    int YellowCount,
    int RedCount,
    decimal AverageLeakRatePsiPerMin
);

// 4. Yard Fuel Self Consumption (brwAutoconsumo.aspx)
public record YardFuelSelfConsumptionMovementDto(
    long Id,
    int CompanyId,
    long WarehouseId,
    string FuelType,
    DateTime MovementDate,
    string MovementType,
    decimal VolumeLiters,
    decimal UnitCost,
    decimal TotalAmount,
    decimal StockBalanceLiters,
    string UnitEconomicNumber,
    long? OperatorId,
    decimal TankCapacityLiters,
    decimal FillPercentage,
    string PolicyFolio,
    string AuditNotes
);

public record YardFuelSelfConsumptionFilterDto(
    long? WarehouseId,
    string? FuelType,
    string? MovementType,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 25
);

public record YardFuelSummaryMetricsDto(
    long WarehouseId,
    string WarehouseName,
    decimal DieselCapacityLiters,
    decimal DieselStockLiters,
    decimal DieselFillPercentage,
    decimal DieselUnitPrice,
    decimal DieselInventoryValue,
    decimal UreaCapacityLiters,
    decimal UreaStockLiters,
    decimal UreaFillPercentage,
    decimal UreaUnitPrice,
    decimal UreaInventoryValue,
    decimal GasCapacityLiters,
    decimal GasStockLiters,
    decimal GasFillPercentage,
    decimal GasUnitPrice,
    decimal GasInventoryValue
);

public record CreateYardFuelAdjustmentRequest(
    long WarehouseId,
    string FuelType,
    decimal CurrentTotalLiters,
    decimal AdjustmentLiters,
    decimal DifferenceLiters,
    string Comments,
    DateTime AdjustmentDate
);

// 5. Vendor Cash Advance Authorization (brwAutorizaAnticipoProveedor.aspx)
public record VendorAdvanceAuthorizationDto(
    long Id,
    int CompanyId,
    long RequestId,
    long VendorId,
    string VendorName,
    string BankAccountNumber,
    string BankName,
    decimal Amount,
    DateTime RequestDate,
    string Notes,
    string Status,
    string AuthorizedBy,
    DateTime? AuthorizedDate,
    string RejectionReason,
    long? PurchaseOrderId,
    bool IsDeposited
);

public record VendorAdvanceAuthorizationFilterDto(
    long? VendorId,
    string? Status,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeVendorAdvanceLegacyRequest(
    string AuthorizerEmail,
    string Comments
);

public record RejectVendorAdvanceLegacyRequest(
    string CancelerEmail,
    string RejectionReason
);

// 6. Petty Cash Expense Authorization (brwAutorizaCajaChica.aspx)
public record PettyCashAuthorizationDto(
    long Id,
    int CompanyId,
    long PettyCashMovementId,
    string Concept,
    decimal NetAmount,
    string RequesterName,
    DateTime RequestDate,
    string Status,
    string AuthorizedBy,
    DateTime? AuthorizedDate,
    string CreatedByUsername,
    string Notes
);

public record PettyCashAuthorizationFilterDto(
    string? Status,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizePettyCashExpenseRequest(
    int AuthorizeFlag, // 1 = Authorize, 0 = Reject
    string AuthorizerUsername,
    string Notes
);
