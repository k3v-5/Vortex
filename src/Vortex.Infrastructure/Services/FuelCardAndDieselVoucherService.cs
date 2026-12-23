using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FuelCardAndDieselVoucherService : IFuelCardAndDieselVoucherService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateElectronicFuelCardRequest> _createCardValidator;
    private readonly IValidator<AssignFuelCardRequest> _assignCardValidator;
    private readonly IValidator<CreateDieselFuelVoucherRequest> _createVoucherValidator;
    private readonly IValidator<CreateFuelDispensationReconciliationRequest> _reconciliationValidator;
    private readonly IValidator<CreateManeuverYardVoucherRequest> _maneuverValidator;
    private readonly IFuelCardIntegrationClient? _fuelClient;

    public FuelCardAndDieselVoucherService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        IValidator<CreateElectronicFuelCardRequest> createCardValidator,
        IValidator<AssignFuelCardRequest> assignCardValidator,
        IValidator<CreateDieselFuelVoucherRequest> createVoucherValidator,
        IValidator<CreateFuelDispensationReconciliationRequest> reconciliationValidator,
        IValidator<CreateManeuverYardVoucherRequest> maneuverValidator,
        IFuelCardIntegrationClient? fuelClient = null)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _createCardValidator = createCardValidator;
        _assignCardValidator = assignCardValidator;
        _createVoucherValidator = createVoucherValidator;
        _reconciliationValidator = reconciliationValidator;
        _maneuverValidator = maneuverValidator;
        _fuelClient = fuelClient;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<FuelCardsAndVouchersSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var companyId = CurrentCompanyId;

            var cards = await _dbContext.ElectronicFuelCards
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(cancellationToken);

            var vouchers = await _dbContext.ElectronicDieselVouchers
                .AsNoTracking()
                .Where(v => v.CompanyId == companyId && !v.IsDeleted)
                .ToListAsync(cancellationToken);

            var reconciliations = await _dbContext.FuelDispensationReconciliations
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var maneuvers = await _dbContext.ManeuverYardVouchers
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted)
                .ToListAsync(cancellationToken);

            int totalActiveCards = cards.Count(c => c.CardStatus == "ACTIVA");
            decimal totalCreditAssigned = cards.Where(c => c.CardStatus == "ACTIVA").Sum(c => c.CreditLimit);
            int totalVouchersIssued = vouchers.Count;
            decimal totalLitersAuthorized = vouchers.Sum(v => v.AuthorizedLiters);
            decimal totalFuelExpenseAmount = vouchers.Sum(v => v.TotalAmount);
            int pendingReconciliations = reconciliations.Count(r => r.ReconciliationStatus != "CONCILIADO") +
                                         vouchers.Count(v => v.Status == "DESPACHADO");
            int totalManeuvers = maneuvers.Count;
            decimal totalManeuversAmount = maneuvers.Sum(m => m.TotalPayable);

            decimal compliancePercentage = 100m;
            if (reconciliations.Count > 0)
            {
                decimal reconciledCount = reconciliations.Count(r => r.ReconciliationStatus == "CONCILIADO");
                compliancePercentage = Math.Round((reconciledCount / reconciliations.Count) * 100m, 1);
            }

            var summary = new FuelCardsAndVouchersSummaryDto(
                totalActiveCards,
                totalCreditAssigned,
                totalVouchersIssued,
                totalLitersAuthorized,
                totalFuelExpenseAmount,
                pendingReconciliations,
                totalManeuvers,
                totalManeuversAmount,
                compliancePercentage
            );

            return Result<FuelCardsAndVouchersSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<FuelCardsAndVouchersSummaryDto>.Failure($"Error al calcular el resumen de combustible y vales: {ex.Message}");
        }
    }

    private async Task LogAuditAsync(
        string entityType,
        int entityId,
        string folio,
        string actionType,
        string detailsJson,
        string digest,
        CancellationToken cancellationToken)
    {
        var audit = new FuelCardVoucherAuditLog
        {
            CompanyId = CurrentCompanyId,
            EntityType = entityType,
            EntityId = entityId,
            Folio = folio,
            ActionType = actionType,
            EventTimestampUtc = DateTime.UtcNow,
            PerformedByUser = "SISTEMA",
            DetailsJson = detailsJson,
            SecurityVerificationDigest = digest,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        _dbContext.FuelCardVoucherAuditLogs.Add(audit);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static ElectronicFuelCardDto MapCardToDto(ElectronicFuelCard c) => new(
        c.Id,
        c.CompanyId,
        c.CardNumber,
        c.CardProvider,
        c.CardAlias,
        c.AssignedOperatorId,
        c.AssignedOperatorName,
        c.AssignedUnitCode,
        c.DedicatedAccountName,
        c.CardStatus,
        c.CreditLimit,
        c.DailyLimit,
        c.BalanceAvailable,
        c.ExpirationDateUtc,
        c.AssignmentDateUtc,
        c.TokenId,
        c.CardNotes,
        c.CreatedAtUtc,
        c.CreatedBy
    );

    private static DieselFuelVoucherDto MapVoucherToDto(ElectronicDieselVoucher v) => new(
        v.Id,
        v.CompanyId,
        v.Folio,
        v.VoucherType,
        v.VoucherDateUtc,
        v.TripAssignmentId,
        v.WaybillNumber,
        v.OperatorId,
        v.OperatorName,
        v.TractorUnitCode,
        v.ReeferUnitCode,
        v.FuelType,
        v.AuthorizedLiters,
        v.DispatchedLiters,
        v.PricePerLiter,
        v.TotalAmount,
        v.CurrentOdometerKm,
        v.PreviousOdometerKm,
        v.EstimatedYieldKmPerLiter,
        v.FuelAgreementId,
        v.StationOrVendorName,
        v.StationLocation,
        v.Status,
        v.AuthorizationToken,
        v.AuthorizedBy,
        v.AuthorizedAtUtc,
        v.DispatchedAtUtc,
        v.DispatchedBy,
        v.VoidReason,
        v.SecurityVerificationDigest,
        v.CreatedAtUtc,
        v.CreatedBy
    );

    private static FuelDispensationReconciliationDto MapReconciliationToDto(FuelDispensationReconciliation r) => new(
        r.Id,
        r.CompanyId,
        r.Folio,
        r.DieselFuelVoucherId,
        r.VoucherFolio,
        r.FuelInvoiceUuid,
        r.InvoiceSeriesAndFolio,
        r.InvoiceDateUtc,
        r.VendorName,
        r.VendorRfc,
        r.InvoicedLiters,
        r.InvoicedUnitPrice,
        r.InvoicedTotalAmount,
        r.VolumeVarianceLiters,
        r.AmountVariance,
        r.ReconciliationStatus,
        r.DiscrepancyReason,
        r.ReconciledBy,
        r.ReconciledAtUtc,
        r.CreatedAtUtc,
        r.CreatedBy
    );

    private static ManeuverYardVoucherDto MapManeuverToDto(ManeuverYardVoucher m) => new(
        m.Id,
        m.CompanyId,
        m.Folio,
        m.VoucherDateUtc,
        m.TripAssignmentId,
        m.WaybillNumber,
        m.YardOrStationLocation,
        m.OperatorId,
        m.OperatorName,
        m.CrewLeaderName,
        m.ManeuverCategory,
        m.Description,
        m.RateAmount,
        m.TaxAmount,
        m.TotalPayable,
        m.Status,
        m.AuthorizedBy,
        m.AuthorizedAtUtc,
        m.CreatedAtUtc,
        m.CreatedBy
    );

    private static FuelCardVoucherAuditLogDto MapAuditToDto(FuelCardVoucherAuditLog a) => new(
        a.Id,
        a.CompanyId,
        a.EntityType,
        a.EntityId,
        a.Folio,
        a.ActionType,
        a.EventTimestampUtc,
        a.PerformedByUser,
        a.DetailsJson,
        a.SecurityVerificationDigest
    );
}
