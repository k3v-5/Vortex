using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SubcontractorCarrierService
{
    public async Task<Result<IReadOnlyList<SubcontractorTripAgreementDto>>> GetTripAgreementsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var agreements = await _context.SubcontractorTripAgreements
                .AsNoTracking()
                .Where(a => companyId == 0 || a.CompanyId == companyId)
                .Include(a => a.Carrier)
                .Include(a => a.Advances)
                .OrderByDescending(a => a.Id)
                .ToListAsync(ct);

            var dtos = agreements.Select(MapAgreementToDto).ToList();
            return Result<IReadOnlyList<SubcontractorTripAgreementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios de viaje para empresa {CompanyId}.", companyId);
            return Result<IReadOnlyList<SubcontractorTripAgreementDto>>.Failure($"Error al consultar convenios: {ex.Message}");
        }
    }

    public async Task<Result<SubcontractorTripAgreementDto>> GetTripAgreementByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var agreement = await _context.SubcontractorTripAgreements
                .AsNoTracking()
                .Include(a => a.Carrier)
                .Include(a => a.Advances)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (agreement == null)
                return Result<SubcontractorTripAgreementDto>.Failure($"No se encontró el convenio de viaje con Id {id}.");

            return Result<SubcontractorTripAgreementDto>.Success(MapAgreementToDto(agreement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenio de viaje {Id}.", id);
            return Result<SubcontractorTripAgreementDto>.Failure($"Error al consultar convenio: {ex.Message}");
        }
    }

    public async Task<Result<SubcontractorTripAgreementDto>> CreateTripAgreementAsync(CreateSubcontractorTripAgreementRequest request, CancellationToken ct = default)
    {
        var valResult = await _tripAgreementValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorTripAgreementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var carrier = await _context.SubcontractorCarriers.FirstOrDefaultAsync(c => c.Id == request.SubcontractorCarrierId, ct);
        if (carrier == null)
            return Result<SubcontractorTripAgreementDto>.Failure($"No se encontró el transportista permisionario con Id {request.SubcontractorCarrierId}.");

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(request.CompanyId);

        decimal vatAmount = Math.Round(request.FreightSubtotal * request.VatRate, 2);
        decimal vatRetentionAmount = Math.Round(request.FreightSubtotal * request.VatRetentionRate, 2);
        decimal totalAgreed = request.FreightSubtotal + vatAmount - vatRetentionAmount;

        var agreement = new SubcontractorTripAgreement
        {
            CompanyId = request.CompanyId,
            SubcontractorCarrierId = request.SubcontractorCarrierId,
            OrderId = request.OrderId,
            OrderFolio = request.OrderFolio.Trim(),
            RouteDescription = request.RouteDescription.Trim(),
            FreightSubtotal = request.FreightSubtotal,
            VatRate = request.VatRate,
            VatAmount = vatAmount,
            VatRetentionRate = request.VatRetentionRate,
            VatRetentionAmount = vatRetentionAmount,
            TotalAgreedAmount = totalAgreed,
            AdvancesPaidAmount = 0m,
            Currency = "MXN",
            Status = SubcontractorAgreementStatus.Draft,
            CreatedAtUtc = DateTime.UtcNow
        };

        var policyCheck = policy.ValidateTripAgreement(agreement);
        if (!policyCheck.IsSuccess)
            return Result<SubcontractorTripAgreementDto>.Failure(policyCheck.Error);

        agreement.SecurityHashSha256 = ComputeSha256($"{agreement.CompanyId}|{agreement.SubcontractorCarrierId}|{agreement.OrderFolio}|{agreement.TotalAgreedAmount}|{agreement.CreatedAtUtc:O}");

        _context.SubcontractorTripAgreements.Add(agreement);
        await _context.SaveChangesAsync(ct);

        agreement.Carrier = carrier;
        return Result<SubcontractorTripAgreementDto>.Success(MapAgreementToDto(agreement));
    }

    public async Task<Result<IReadOnlyList<SubcontractorTripAdvanceDto>>> GetAdvancesByAgreementAsync(int agreementId, CancellationToken ct = default)
    {
        var advances = await _context.SubcontractorTripAdvances
            .AsNoTracking()
            .Include(a => a.Agreement)
            .Where(a => a.SubcontractorTripAgreementId == agreementId)
            .OrderByDescending(a => a.Id)
            .ToListAsync(ct);

        var dtos = advances.Select(MapAdvanceToDto).ToList();
        return Result<IReadOnlyList<SubcontractorTripAdvanceDto>>.Success(dtos);
    }

    public async Task<Result<SubcontractorTripAdvanceDto>> RequestAdvanceAsync(RequestSubcontractorAdvanceRequest request, CancellationToken ct = default)
    {
        var valResult = await _advanceValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorTripAdvanceDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var agreement = await _context.SubcontractorTripAgreements
            .Include(a => a.Carrier)
            .FirstOrDefaultAsync(a => a.Id == request.SubcontractorTripAgreementId, ct);

        if (agreement == null)
            return Result<SubcontractorTripAdvanceDto>.Failure($"No se encontró el convenio de viaje con Id {request.SubcontractorTripAgreementId}.");

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(agreement.CompanyId);

        var policyCheck = policy.ValidateAdvancePayment(agreement, request.Amount);
        if (!policyCheck.IsSuccess)
            return Result<SubcontractorTripAdvanceDto>.Failure(policyCheck.Error);

        var advance = new SubcontractorTripAdvance
        {
            SubcontractorTripAgreementId = request.SubcontractorTripAgreementId,
            Amount = request.Amount,
            Concept = request.Concept.Trim(),
            DisbursementMethod = request.DisbursementMethod.Trim().ToUpperInvariant(),
            BankReference = request.BankReference.Trim(),
            Status = SubcontractorAdvanceStatus.Requested,
            CreatedAtUtc = DateTime.UtcNow
        };

        advance.SecurityHashSha256 = ComputeSha256($"{advance.SubcontractorTripAgreementId}|{advance.Amount}|{advance.CreatedAtUtc:O}");

        _context.SubcontractorTripAdvances.Add(advance);
        await _context.SaveChangesAsync(ct);

        advance.Agreement = agreement;
        return Result<SubcontractorTripAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<Result<SubcontractorTripAdvanceDto>> AuthorizeAdvanceAsync(int advanceId, string authorizedByUser, CancellationToken ct = default)
    {
        var advance = await _context.SubcontractorTripAdvances
            .Include(a => a.Agreement)
            .FirstOrDefaultAsync(a => a.Id == advanceId, ct);

        if (advance == null)
            return Result<SubcontractorTripAdvanceDto>.Failure($"No se encontró el anticipo con Id {advanceId}.");

        if (advance.Status != SubcontractorAdvanceStatus.Requested)
            return Result<SubcontractorTripAdvanceDto>.Failure($"El anticipo ya se encuentra en estado {advance.Status}.");

        advance.Status = SubcontractorAdvanceStatus.Approved;
        advance.AuthorizedByUser = string.IsNullOrWhiteSpace(authorizedByUser) ? "SYSTEM" : authorizedByUser.Trim();
        advance.AuthorizedAtUtc = DateTime.UtcNow;

        if (advance.Agreement != null)
        {
            advance.Agreement.AdvancesPaidAmount += advance.Amount;
        }

        await _context.SaveChangesAsync(ct);
        return Result<SubcontractorTripAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<Result<SubcontractorTripAgreementDto>> ReconcileTripInvoiceAsync(ReconcileTripInvoiceRequest request, CancellationToken ct = default)
    {
        var valResult = await _reconcileValidator.ValidateAsync(request, ct);
        if (!valResult.IsValid)
            return Result<SubcontractorTripAgreementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var agreement = await _context.SubcontractorTripAgreements
            .Include(a => a.Carrier)
            .Include(a => a.Advances)
            .FirstOrDefaultAsync(a => a.Id == request.AgreementId, ct);

        if (agreement == null)
            return Result<SubcontractorTripAgreementDto>.Failure($"No se encontró el convenio de viaje con Id {request.AgreementId}.");

        var policy = _policyProvider.GetPolicy<ISubcontractorCarrierPolicy>(agreement.CompanyId);
        var reconciliationCheck = policy.ValidateInvoiceReconciliation(agreement, request.ProviderInvoiceAmount);
        if (!reconciliationCheck.IsSuccess)
        {
            return Result<SubcontractorTripAgreementDto>.Failure(reconciliationCheck.Error);
        }

        agreement.ProviderInvoiceUuid = request.ProviderInvoiceUuid.Trim();
        agreement.ProviderInvoiceAmount = request.ProviderInvoiceAmount;
        agreement.IsReconciled = true;
        agreement.ReconciledAtUtc = DateTime.UtcNow;
        agreement.ReconciledByUser = request.User;
        agreement.Status = SubcontractorAgreementStatus.Billed;
        agreement.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<SubcontractorTripAgreementDto>.Success(MapAgreementToDto(agreement));
    }
}
