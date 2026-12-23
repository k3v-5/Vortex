using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    // ==========================================
    // 1. Pension Alimony DTOs (brwAutorizaPension.aspx / L656)
    // ==========================================
    public record PensionAlimonySearchRequest(
        int? CompanyId,
        int? PeriodId,
        string? EmployeeCode,
        string? Status,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizePensionAlimonyRequest(
        int? RecordId,
        int? PeriodId,
        string AuthorizedBy,
        string Type = "DETALLE");

    public record CancelPensionAlimonyRequest(
        int? RecordId,
        int? PeriodId,
        string CanceledBy,
        string Type = "DETALLE");

    public record PensionAlimonyItemDto(
        int Id,
        int CompanyId,
        int PeriodId,
        string EmployeeCode,
        string EmployeeName,
        string PayrollName,
        string WorkerCategoryName,
        int PeriodNumber,
        decimal AuthorizedAmount,
        string Status,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc);

    public record PensionAlimonySummaryDto(
        int PeriodId,
        int CompanyId,
        string CompanyName,
        int TotalEmployees,
        decimal TotalAuthorizedAmount,
        string Status);

    // ==========================================
    // 2. Christmas Bonus DTOs (brwAutorizarAguinaldo.aspx / L657)
    // ==========================================
    public record ChristmasBonusSearchRequest(
        int? CompanyId,
        int? PeriodId,
        string? EmployeeCode,
        string? Status,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizeChristmasBonusRequest(
        int? RecordId,
        int? PeriodId,
        string AuthorizedBy,
        string Type = "DETALLE");

    public record CancelChristmasBonusRequest(
        int? RecordId,
        int? PeriodId,
        string CanceledBy,
        string Type = "DETALLE");

    public record ChristmasBonusItemDto(
        int Id,
        int CompanyId,
        int PeriodId,
        string EmployeeCode,
        string EmployeeName,
        string PayrollName,
        string WorkerCategoryName,
        int PeriodNumber,
        decimal CalculatedBonusAmount,
        decimal AuthorizedBonusAmount,
        string Status,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc);

    public record ChristmasBonusSummaryDto(
        int PeriodId,
        int CompanyId,
        string CompanyName,
        int TotalEmployees,
        decimal TotalCalculatedBonus,
        decimal TotalAuthorizedBonus,
        string Status);

    // ==========================================
    // 3. Savings Bank Contribution DTOs (brwAutorizarAportacionaCajadeAhorro.aspx / L658)
    // ==========================================
    public record SavingsBankContributionSearchRequest(
        int? CompanyId,
        int? EmployeeId,
        string? RequestFolio,
        string? Status,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizeSavingsBankContributionRequest(
        int RequestId,
        string AuthorizedBy);

    public record RejectSavingsBankContributionRequest(
        int RequestId,
        string RejectedBy,
        string Reason);

    public record SavingsBankContributionItemDto(
        int Id,
        int CompanyId,
        int EmployeeId,
        string EmployeeName,
        string RequestFolio,
        decimal FixedDeductionAmount,
        decimal RequestedDeductionAmount,
        string Status,
        string RequestedBy,
        DateTime RequestedAtUtc,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc,
        string? RejectionReason);

    // ==========================================
    // 4. Yard Fuel Self-Consumption DTOs (brwAutorizarCargaAutoConsumo.aspx / L659)
    // ==========================================
    public record YardFuelSelfConsumptionSearchRequest(
        int? CompanyId,
        string? UnitEconomicNumber,
        string? OperatorName,
        string? Status,
        DateTime? FromDate,
        DateTime? ToDate,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizeYardFuelSelfConsumptionRequest(
        int ChargeId,
        string AuthorizedBy);

    public record BatchAuthorizeYardFuelSelfConsumptionRequest(
        List<int> ChargeIds,
        string AuthorizedBy);

    public record DeauthorizeYardFuelSelfConsumptionRequest(
        int ChargeId,
        string DeauthorizedBy);

    public record DeleteYardFuelSelfConsumptionRequest(
        int ChargeId,
        string DeletedBy);

    public record YardFuelSelfConsumptionItemDto(
        int Id,
        int CompanyId,
        int FuelChargeId,
        string? SupplierName,
        string UnitEconomicNumber,
        string OperatorName,
        DateTime ChargeDateUtc,
        decimal LitersLoaded,
        string DeliverySlipFolio,
        decimal InitialLiters,
        decimal FinalLiters,
        decimal GrossWeightKg,
        decimal TareWeightKg,
        decimal NetWeightKg,
        string Status,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc);

    // ==========================================
    // 5. Commercial Freight Agreement DTOs (brwAutorizarConvenios.aspx / L660)
    // ==========================================
    public record CommercialFreightAgreementSearchRequest(
        int? CompanyId,
        string? AgreementCode,
        string? CustomerName,
        string? Status,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizeCommercialFreightAgreementRequest(
        int AgreementId,
        string AuthorizedBy);

    public record BatchAuthorizeCommercialFreightAgreementRequest(
        List<int> AgreementIds,
        string AuthorizedBy);

    public record CommercialFreightAgreementItemDto(
        int Id,
        int CompanyId,
        string AgreementCode,
        string BusinessUnit,
        int CustomerId,
        string CustomerName,
        string? OriginCustomerName,
        string? DestinationCustomerName,
        string TripType,
        string TripFolio,
        decimal FreightCost,
        DateTime RegisteredAtUtc,
        DateTime ValidThroughUtc,
        int AssignedLegsCount,
        string Status,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc);

    // ==========================================
    // 6. Commercial Sales Agreement Rate Change DTOs (brwAutorizarConvenioVenta.aspx / L661)
    // ==========================================
    public record CommercialSalesAgreementRateChangeSearchRequest(
        int? CompanyId,
        string? AgreementName,
        string? Status,
        int Page = 1,
        int PageSize = 25);

    public record AuthorizeSalesAgreementRateChangeRequest(
        int RateChangeId,
        string AuthorizedBy);

    public record CommercialSalesAgreementRateChangeItemDto(
        int Id,
        int CompanyId,
        string AgreementName,
        string ModifiedByUser,
        string? PreviousOriginName,
        string? CurrentOriginName,
        string? PreviousDestinationName,
        string? CurrentDestinationName,
        decimal PreviousRateAmount,
        decimal CurrentRateAmount,
        string Status,
        string? AuthorizedBy,
        DateTime? AuthorizedAtUtc);
}
