using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L878: brwLiquidacionConsulta_B1.aspx
// =================================================================================================

public record TeamDriverSettlementReadOnlyLegacyDto(
    int Id,
    int CompanyId,
    string TokenLiquidacion,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int SecondaryOperatorId,
    string SecondaryOperatorName,
    string CurrencyCode,
    decimal ExchangeRate,
    decimal PrimaryNetTotal,
    decimal SecondaryNetTotal,
    string BitacoraIdsCsv,
    string Status);

public record SaveTeamDriverSettlementCalculationLegacyRequest(
    int Id,
    int CompanyId,
    string TokenLiquidacion,
    int PrimaryOperatorId,
    string PrimaryOperatorName,
    int SecondaryOperatorId,
    string SecondaryOperatorName,
    string CurrencyCode,
    decimal ExchangeRate,
    decimal PrimarySalary,
    decimal SecondarySalary,
    decimal PrimaryAdvances,
    decimal SecondaryAdvances,
    decimal PrimaryExpensesAndCredit,
    decimal SecondaryExpensesAndCredit,
    decimal PrimaryPerceptions,
    decimal SecondaryPerceptions,
    decimal PrimaryDeductions,
    decimal SecondaryDeductions,
    string BitacoraIdsCsv,
    string User = "SYSTEM");

public record GenerateTeamSettlementResultLegacyDto(
    string TokenLiquidacion,
    string Status,
    decimal PrimaryNetTotal,
    decimal SecondaryNetTotal,
    string ReportFileKey);

// =================================================================================================
// L879: brwliquidaciondeduccionesdetalle.aspx
// =================================================================================================

public record SettlementDeductionDetailLegacyDto(
    int Id,
    int CompanyId,
    int SettlementId,
    string OperatorName,
    string DeductionType,
    string Description,
    decimal Amount,
    string SatDeductionCode,
    bool IsFiscalDeduction,
    string SourceReferenceFolio);

public record SettlementDeductionSummaryLegacyDto(
    int TotalCount,
    decimal TotalAmount,
    decimal FiscalAmount,
    decimal NonFiscalAmount,
    List<SettlementDeductionDetailLegacyDto> Items);

public record UpsertSettlementDeductionDetailLegacyRequest(
    int Id,
    int CompanyId,
    int SettlementId,
    string OperatorName,
    string DeductionType,
    string Description,
    decimal Amount,
    string SatDeductionCode,
    bool IsFiscalDeduction,
    string SourceReferenceFolio,
    string User = "SYSTEM");

// =================================================================================================
// L880: brwliquidacionesmargen.aspx
// =================================================================================================

public record TripSettlementMarginBiLegacyDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    string CustomerName,
    string RouteName,
    decimal TotalDistanceKm,
    decimal TotalRevenueMxn,
    decimal TotalDirectCostsMxn,
    decimal GrossProfitMxn,
    decimal ProfitMarginPercent,
    decimal MarginPerKm,
    string ProfitabilityEvaluation);

public record UpsertTripSettlementMarginBiLegacyRequest(
    int Id,
    int CompanyId,
    string OrderFolio,
    string CustomerName,
    string RouteName,
    decimal TotalDistanceKm,
    decimal TotalRevenueMxn,
    decimal TotalDirectCostsMxn,
    string User = "SYSTEM");

// =================================================================================================
// L881: brwliquidacionoperadoresresumen.aspx
// =================================================================================================

public record OperatorSettlementSummaryLegacyDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    DateTime SettlementDateUtc,
    string OperatorName,
    string SettlementType,
    decimal TotalDistanceKm,
    decimal TotalFreightInvoicedAmount,
    decimal TotalPerceptionsAmount,
    decimal TotalDeductionsAmount,
    decimal NetPayableAmount,
    string Currency,
    string Status);

public record UpsertOperatorSettlementSummaryLegacyRequest(
    int Id,
    int CompanyId,
    string SettlementFolio,
    DateTime SettlementDateUtc,
    string OperatorName,
    string SettlementType,
    decimal TotalDistanceKm,
    decimal TotalFreightInvoicedAmount,
    decimal TotalPerceptionsAmount,
    decimal TotalDeductionsAmount,
    string Currency,
    string Status,
    string User = "SYSTEM");

// =================================================================================================
// L882: brwliquidacionrecibosnominasat.aspx
// =================================================================================================

public record SettlementPayrollSatReceiptLegacyDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    string OperatorName,
    string SatUuid,
    DateTime? StampedAtUtc,
    decimal NetPayableAmount,
    string StampingStatus,
    string? StampError);

public record UpsertSettlementPayrollSatReceiptLegacyRequest(
    int Id,
    int CompanyId,
    string SettlementFolio,
    string OperatorName,
    string SatUuid,
    decimal NetPayableAmount,
    string StampingStatus,
    string User = "SYSTEM");

// =================================================================================================
// L883: brwliquidaciontramospago.aspx
// =================================================================================================

public record OperatorSettlementRouteLegPaymentLegacyDto(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    bool IsLoadedLeg,
    decimal FreightBilledAmount,
    decimal RatePerKmOrPercent,
    string CalculationMode,
    decimal SubtotalLegEarnings);

public record UpsertOperatorSettlementRouteLegLegacyRequest(
    int Id,
    int CompanyId,
    int DriverTripSettlementId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    bool IsLoadedLeg,
    decimal FreightBilledAmount,
    decimal RatePerKmOrPercent,
    string CalculationMode,
    string User = "SYSTEM");
