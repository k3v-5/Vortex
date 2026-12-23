using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L794: brwcustodiassatelitales.aspx
public record SatellitePatrimonialCustodyLegacyDto(
    int Id,
    int CompanyId,
    string CustodyFolio,
    string BitacoraFolio,
    string UnitNumber,
    string DriverName,
    string CustodianCompany,
    string GuardianName,
    string GpsProvider,
    string? EscortPlate,
    string RouteOrigin,
    string RouteDestination,
    DateTime DispatchedAtUtc,
    DateTime? ReleasedAtUtc,
    decimal CustodyFee,
    string Status,
    string? Notes);

public record UpsertSatellitePatrimonialCustodyLegacyRequest(
    int CompanyId,
    int? CustodyId,
    string CustodyFolio,
    string BitacoraFolio,
    string UnitNumber,
    string DriverName,
    string CustodianCompany,
    string GuardianName,
    string GpsProvider,
    string? EscortPlate,
    string RouteOrigin,
    string RouteDestination,
    DateTime DispatchedAtUtc,
    decimal CustodyFee,
    string Status,
    string? Notes,
    string User);

// L795: BrwDanos.aspx
public record VehicleTransitDamageLegacyDto(
    int Id,
    int CompanyId,
    string ClientName,
    string CorridorName,
    int OrderNumber,
    string BitacoraNumber,
    string? CartaPorteFolio,
    string UnitNumber,
    string DriverName,
    string VinCode,
    string VehicleModel,
    string DamageOrigin,
    string DamageArea,
    string DamageType,
    string DamageSeverity,
    string DamageSide,
    string EvaluatedPart,
    string? CauseDescription,
    decimal DeductibleAmount,
    string Status,
    string? SupervisorComments,
    int VinDamageCount,
    string RowColorHex);

public record RegisterVehicleTransitDamageLegacyRequest(
    int CompanyId,
    string ClientName,
    string CorridorName,
    int OrderNumber,
    string BitacoraNumber,
    string? CartaPorteFolio,
    string UnitNumber,
    string DriverName,
    string VinCode,
    string VehicleModel,
    string DamageOrigin,
    string DamageArea,
    string DamageType,
    string DamageSeverity,
    string DamageSide,
    string EvaluatedPart,
    string? CauseDescription,
    decimal DeductibleAmount,
    string User);

public record UpdateVehicleDamageCommentLegacyRequest(
    int CompanyId,
    int DamageId,
    bool CanCaptureSupervisorComments,
    string SupervisorComments,
    string? Status,
    string User);

// L796: brwdashboardcrm.aspx
public record CrmExecutiveDashboardLegacyDto(
    int CompanyId,
    int GoalYear,
    int GoalMonth,
    decimal MonthlySalesGoalAmount,
    decimal ActualQuotedSalesAmount,
    decimal GoalAttainmentPct,
    int OpportunitiesCount,
    int ProspectsCount,
    int ActiveClientsCount,
    IReadOnlyList<string> PendingTasks,
    IReadOnlyList<string> NewProspectsToday);

public record SaveCrmExecutiveDashboardGoalLegacyRequest(
    int CompanyId,
    int GoalYear,
    int GoalMonth,
    decimal MonthlySalesGoalAmount,
    int MonthlyOpportunitiesTarget,
    int MonthlyProspectsTarget,
    string? Notes,
    string User);

// L797: brwDepositosDirectosTesoreriaBancos.aspx
public record TreasuryDirectDepositLegacyDto(
    int Id,
    int CompanyId,
    string DepositToken,
    string BeneficiaryName,
    string BeneficiaryBankAccount,
    string? OwnBankAccount,
    string RequesterName,
    string PaymentType,
    string? ReferenceFolio,
    int CheckConsecutive,
    DateTime RequestedDateUtc,
    decimal Amount,
    int? DepositId,
    int? PolicyId,
    string Status,
    bool IsReconciled);

public record CreateTreasuryDirectDepositLegacyRequest(
    int CompanyId,
    string BeneficiaryName,
    string BeneficiaryBankAccount,
    string RequesterName,
    DateTime RequestedDateUtc,
    decimal Amount,
    string User);

public record ExecuteTreasuryDirectDepositPaymentLegacyRequest(
    int CompanyId,
    int RequestId,
    string OwnBankAccount,
    string User);

public record RegisterDirectDepositBankReferenceLegacyRequest(
    int CompanyId,
    int RequestId,
    string ReferenceFolio,
    string PaymentType,
    DateTime DepositDateUtc,
    int? ExplicitCheckNumber,
    string User);

// L798: brwDescargaArchivosApiFiles.aspx
public record ApiFileDownloadQueueLegacyDto(
    int Id,
    int CompanyId,
    string RequestToken,
    string SourceModule,
    string RequestUser,
    DateTime RequestedAtUtc,
    DateTime ExpiresAtUtc,
    string Status,
    bool IsFileAvailable,
    string? DownloadUrl);

public record QueueApiFileDownloadLegacyRequest(
    int CompanyId,
    string RequestToken,
    string SourceModule,
    string RequestUser,
    string TargetBaseUrl,
    string TenantVaultCode,
    bool MarkImmediatelyAvailable,
    string User);

// L799: brwdescargamasiva_solicitudessat.aspx
public record SatBulkDownloadRequestLegacyDto(
    int Id,
    int CompanyId,
    string SatRequestUuid,
    string TaxpayerRfc,
    string DownloadType,
    string RequestKind,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    string Status,
    int PackageCount,
    int CfdiCount,
    string? PackageToken,
    DateTime? ExpiresAtUtc,
    string? ErrorMessage);

public record SubmitSatBulkDownloadLegacyRequest(
    int CompanyId,
    string TaxpayerRfc,
    string DownloadType,
    string RequestKind,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    string User);

public record CompleteSatBulkDownloadLegacyRequest(
    int CompanyId,
    int RequestId,
    string Status,
    int PackageCount,
    int CfdiCount,
    string? PackageToken,
    string? ErrorMessage,
    string User);
