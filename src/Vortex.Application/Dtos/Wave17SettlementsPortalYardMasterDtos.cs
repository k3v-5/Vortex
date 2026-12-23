using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PhysicalCyclicAuditWave17Request(
    int CompanyId,
    long WarehouseId,
    string WarehouseCode,
    string AuditFolio,
    long? AuditLineId,
    decimal CountedPhysicalStock,
    string? DiscrepancyReason = null);

public record PortalLoginKpiAuditWave17Request(
    int CompanyId,
    string Username,
    bool CaptchaValid,
    bool PasswordMatched);

public record DriverLiquidationGuardWave17Request(
    int CompanyId,
    int SettlementId,
    decimal RealKmCaptured,
    bool HasPendingSavingsLoan,
    IReadOnlyList<int> SelectedPolicyIds);

public record PartnerOrAllySettleWave17Request(
    int CompanyId,
    bool IsAlly,
    int TargetSettlementId,
    decimal AdjustedFreightAmount,
    decimal DeductionAmount,
    string Concept);

public record YardMovementSettleWave17Request(
    int CompanyId,
    int YardServiceExecutionId,
    string ReceiptFolio);

public record MasterFreightOrderReportItemWave17Dto(
    int FreightOrderId,
    string Folio,
    string CustomerName,
    string Origin,
    string Destination,
    string Status);
