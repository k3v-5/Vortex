using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class SubcontractorCarrierService : ISubcontractorCarrierService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<SubcontractorCarrierService> _logger;
    private readonly IValidator<CreateSubcontractorCarrierRequest> _createCarrierValidator;
    private readonly IValidator<UpdateSubcontractorCarrierRequest> _updateCarrierValidator;
    private readonly IValidator<CreateSubcontractorBankAccountRequest> _bankAccountValidator;
    private readonly IValidator<AssignSubcontractorVehicleRequest> _vehicleAssignmentValidator;
    private readonly IValidator<CreateSubcontractorTripAgreementRequest> _tripAgreementValidator;
    private readonly IValidator<RequestSubcontractorAdvanceRequest> _advanceValidator;
    private readonly IValidator<ReconcileTripInvoiceRequest> _reconcileValidator;

    public SubcontractorCarrierService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<SubcontractorCarrierService> logger,
        IValidator<CreateSubcontractorCarrierRequest> createCarrierValidator,
        IValidator<UpdateSubcontractorCarrierRequest> updateCarrierValidator,
        IValidator<CreateSubcontractorBankAccountRequest> bankAccountValidator,
        IValidator<AssignSubcontractorVehicleRequest> vehicleAssignmentValidator,
        IValidator<CreateSubcontractorTripAgreementRequest> tripAgreementValidator,
        IValidator<RequestSubcontractorAdvanceRequest> advanceValidator,
        IValidator<ReconcileTripInvoiceRequest> reconcileValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _logger = logger;
        _createCarrierValidator = createCarrierValidator;
        _updateCarrierValidator = updateCarrierValidator;
        _bankAccountValidator = bankAccountValidator;
        _vehicleAssignmentValidator = vehicleAssignmentValidator;
        _tripAgreementValidator = tripAgreementValidator;
        _advanceValidator = advanceValidator;
        _reconcileValidator = reconcileValidator;
    }

    public async Task<Result<IReadOnlyList<SubcontractorLogisticsTrackingDto>>> GetTrackingHistoryAsync(int carrierId, int orderId, CancellationToken ct = default)
    {
        var logs = await _context.SubcontractorLogisticsTrackings
            .AsNoTracking()
            .Where(l => (carrierId == 0 || l.SubcontractorCarrierId == carrierId) && (orderId == 0 || l.OrderId == orderId))
            .OrderByDescending(l => l.EventTimestampUtc)
            .ToListAsync(ct);

        var dtos = logs.Select(l => new SubcontractorLogisticsTrackingDto(
            l.Id,
            l.SubcontractorCarrierId,
            l.OrderId,
            l.CheckpointLocation,
            l.EventDescription,
            l.SystemNotes,
            l.EventTimestampUtc
        )).ToList();

        return Result<IReadOnlyList<SubcontractorLogisticsTrackingDto>>.Success(dtos);
    }

    public async Task<Result<SubcontractorLogisticsTrackingDto>> CreateTrackingEventAsync(CreateLogisticsTrackingRequest request, CancellationToken ct = default)
    {
        if (request.SubcontractorCarrierId <= 0 || request.OrderId <= 0)
            return Result<SubcontractorLogisticsTrackingDto>.Failure("El transportista y el pedido son obligatorios.");

        var log = new SubcontractorLogisticsTracking
        {
            SubcontractorCarrierId = request.SubcontractorCarrierId,
            OrderId = request.OrderId,
            CheckpointLocation = request.CheckpointLocation.Trim(),
            EventDescription = request.EventDescription.Trim(),
            SystemNotes = request.SystemNotes?.Trim() ?? string.Empty,
            EventTimestampUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.SubcontractorLogisticsTrackings.Add(log);
        await _context.SaveChangesAsync(ct);

        return Result<SubcontractorLogisticsTrackingDto>.Success(new SubcontractorLogisticsTrackingDto(
            log.Id,
            log.SubcontractorCarrierId,
            log.OrderId,
            log.CheckpointLocation,
            log.EventDescription,
            log.SystemNotes,
            log.EventTimestampUtc
        ));
    }

    public async Task<Result<SubcontractorDashboardKpisDto>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var carriers = await _context.SubcontractorCarriers
                .AsNoTracking()
                .Where(c => companyId == 0 || c.CompanyId == companyId)
                .ToListAsync(ct);

            var agreements = await _context.SubcontractorTripAgreements
                .AsNoTracking()
                .Where(a => companyId == 0 || a.CompanyId == companyId)
                .ToListAsync(ct);

            int totalCarriers = carriers.Count;
            int activeCarriers = carriers.Count(c => c.Status == SubcontractorCarrierStatus.Active);
            int activeAgreements = agreements.Count(a => a.Status != SubcontractorAgreementStatus.Cancelled && a.Status != SubcontractorAgreementStatus.Paid);
            decimal totalAgreedFreight = agreements.Sum(a => a.TotalAgreedAmount);
            decimal totalAdvancesDispersed = agreements.Sum(a => a.AdvancesPaidAmount);
            decimal totalPendingBalance = agreements.Sum(a => a.PendingBalanceAmount);
            int reconciledInvoicesCount = agreements.Count(a => a.IsReconciled);

            return Result<SubcontractorDashboardKpisDto>.Success(new SubcontractorDashboardKpisDto(
                totalCarriers,
                activeCarriers,
                activeAgreements,
                totalAgreedFreight,
                totalAdvancesDispersed,
                totalPendingBalance,
                reconciledInvoicesCount
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs del módulo de permisionarios.");
            return Result<SubcontractorDashboardKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    private static SubcontractorCarrierDto MapToDto(SubcontractorCarrier c) =>
        new(
            c.Id,
            c.CompanyId,
            c.Code,
            c.LegalName,
            c.TradeName,
            c.Rfc,
            c.TaxRegime,
            c.PostalCode,
            c.Street,
            c.ExteriorNumber,
            c.InteriorNumber,
            c.Neighborhood,
            c.Municipality,
            c.State,
            c.Country,
            c.PhoneNumber,
            c.Email,
            c.SctPermitType,
            c.SctPermitNumber,
            c.DefaultCommissionPercentage,
            c.AllowsAdvances,
            c.AllowsFuelVouchers,
            c.Status,
            c.BankAccounts?.Count ?? 0,
            c.TripAgreements?.Count ?? 0,
            c.CreatedAtUtc,
            c.SecurityHashSha256
        );

    private static SubcontractorTripAgreementDto MapAgreementToDto(SubcontractorTripAgreement a) =>
        new(
            a.Id,
            a.CompanyId,
            a.SubcontractorCarrierId,
            a.Carrier?.LegalName ?? "N/D",
            a.Carrier?.Rfc ?? "N/D",
            a.OrderId,
            a.OrderFolio,
            a.RouteDescription,
            a.FreightSubtotal,
            a.VatRate,
            a.VatAmount,
            a.VatRetentionRate,
            a.VatRetentionAmount,
            a.TotalAgreedAmount,
            a.AdvancesPaidAmount,
            a.PendingBalanceAmount,
            a.Currency,
            a.Status,
            a.ProviderInvoiceUuid,
            a.ProviderInvoiceAmount,
            a.IsReconciled,
            a.ReconciledAtUtc,
            a.ReconciledByUser,
            a.SecurityHashSha256,
            a.Advances?.Count ?? 0
        );

    private static SubcontractorTripAdvanceDto MapAdvanceToDto(SubcontractorTripAdvance adv) =>
        new(
            adv.Id,
            adv.SubcontractorTripAgreementId,
            adv.Agreement?.OrderFolio ?? "N/D",
            adv.Amount,
            adv.Concept,
            adv.DisbursementMethod,
            adv.BankReference,
            adv.Status,
            adv.AuthorizedByUser,
            adv.AuthorizedAtUtc,
            adv.CreatedAtUtc,
            adv.SecurityHashSha256
        );

    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }
}
