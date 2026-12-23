using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementAdvancedService
{
    public async Task<Result<PartnerSettlementMasterDto>> CreatePartnerSettlementAsync(CreatePartnerSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _partnerSettlementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<PartnerSettlementMasterDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        int companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<ITripSettlementAdvancedPolicy>(companyId);

        decimal feePercentage = request.ManagementFeePercentage > 0 ? request.ManagementFeePercentage : policy.PartnerManagementFeeRate;
        decimal grossFreight = request.Trips.Sum(t => t.FreightBilledAmount);
        decimal managementFeeAmount = grossFreight * feePercentage;
        decimal taxRetainedIva = grossFreight * policy.PartnerIvaRetentionRate; 
        decimal subtotalEarnings = grossFreight - managementFeeAmount - taxRetainedIva;

        var partnerExpenses = new List<PartnerSettlementExpenseDetail>();
        decimal totalFuel = 0m;
        decimal totalTolls = 0m;
        decimal totalInsuranceMaint = 0m;

        if (request.Expenses != null)
        {
            foreach (var exp in request.Expenses)
            {
                partnerExpenses.Add(new PartnerSettlementExpenseDetail
                {
                    CompanyId = companyId,
                    ConceptCode = exp.ConceptCode.Trim().ToUpperInvariant(),
                    Description = exp.Description.Trim(),
                    Amount = exp.Amount,
                    ReferenceInvoiceFolio = exp.ReferenceInvoiceFolio.Trim()
                });

                if (exp.ConceptCode.Contains("DIESEL") || exp.ConceptCode.Contains("COMB"))
                    totalFuel += exp.Amount;
                else if (exp.ConceptCode.Contains("CASETA") || exp.ConceptCode.Contains("TOLL") || exp.ConceptCode.Contains("TAG"))
                    totalTolls += exp.Amount;
                else
                    totalInsuranceMaint += exp.Amount;
            }
        }

        decimal totalPartnerDeductions = totalFuel + totalTolls + totalInsuranceMaint;
        decimal netPayable = subtotalEarnings - totalPartnerDeductions;

        int count = await _context.PartnerSettlementMasters.CountAsync(cancellationToken) + 1;
        string folio = $"LIQ-SOC-{DateTime.UtcNow:yyyyMM}-{count:D5}";

        var partnerSettlement = new PartnerSettlementMaster
        {
            CompanyId = companyId,
            Folio = folio,
            PartnerVendorId = request.PartnerVendorId,
            PartnerRfc = request.PartnerRfc.Trim().ToUpperInvariant(),
            PartnerTradeName = request.PartnerTradeName.Trim(),
            AssignedTractorPlate = request.AssignedTractorPlate.Trim(),
            SettlementDateUtc = DateTime.UtcNow,
            PeriodStartDateUtc = request.PeriodStartDateUtc,
            PeriodEndDateUtc = request.PeriodEndDateUtc,
            GrossFreightAmount = grossFreight,
            ManagementFeePercentage = feePercentage,
            ManagementFeeAmount = managementFeeAmount,
            TaxRetainedIvaAmount = taxRetainedIva,
            TaxRetainedIsrAmount = 0m,
            SubtotalPartnerEarnings = subtotalEarnings,
            TotalFuelDeductionsAmount = totalFuel,
            TotalTollsDeductionsAmount = totalTolls,
            TotalInsuranceAndMaintenanceDeductions = totalInsuranceMaint,
            TotalPartnerDeductionsAmount = totalPartnerDeductions,
            NetPayableToPartner = netPayable,
            Status = PartnerSettlementStatus.Borrador,
            Observations = request.Observations.Trim(),
            PartnerExpenses = partnerExpenses
        };

        foreach (var t in request.Trips)
        {
            decimal tripFee = t.FreightBilledAmount * feePercentage;
            partnerSettlement.TripItems.Add(new PartnerSettlementTripDetail
            {
                CompanyId = companyId,
                AssignmentOrderId = t.AssignmentOrderId,
                AssignmentOrderFolio = t.AssignmentOrderFolio.Trim(),
                RouteOrigin = t.RouteOrigin.Trim(),
                RouteDestination = t.RouteDestination.Trim(),
                DistanceKm = t.DistanceKm,
                FreightBilledAmount = t.FreightBilledAmount,
                ManagementFeeAmount = tripFee,
                NetTripCredit = t.FreightBilledAmount - tripFee
            });
        }

        _context.PartnerSettlementMasters.Add(partnerSettlement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<PartnerSettlementMasterDto>.Success(MapToDto(partnerSettlement));
    }

    public async Task<Result<PartnerSettlementMasterDto>> AuthorizePartnerSettlementAsync(int settlementId, AuthorizePartnerSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var partnerSettlement = await _context.PartnerSettlementMasters
            .Include(p => p.TripItems)
            .Include(p => p.PartnerExpenses)
            .FirstOrDefaultAsync(p => p.Id == settlementId, cancellationToken);

        if (partnerSettlement == null)
            return Result<PartnerSettlementMasterDto>.Failure("La liquidación de socio no existe.");

        if (partnerSettlement.Status == PartnerSettlementStatus.Autorizada || partnerSettlement.Status == PartnerSettlementStatus.PagadaCxP)
            return Result<PartnerSettlementMasterDto>.Failure("La liquidación ya se encuentra autorizada o liquidada en CxP.");

        partnerSettlement.FirstAuthorizerName = request.FirstAuthorizerName.Trim();
        partnerSettlement.SecondAuthorizerName = request.SecondAuthorizerName?.Trim() ?? string.Empty;
        partnerSettlement.AuthorizedAtUtc = DateTime.UtcNow;
        partnerSettlement.Status = PartnerSettlementStatus.Autorizada;
        if (!string.IsNullOrWhiteSpace(request.Observations))
            partnerSettlement.Observations = request.Observations.Trim();

        string rawSignature = $"{partnerSettlement.Folio}|{partnerSettlement.PartnerRfc}|{partnerSettlement.NetPayableToPartner:F2}|{partnerSettlement.FirstAuthorizerName}|{partnerSettlement.SecondAuthorizerName}|{partnerSettlement.AuthorizedAtUtc:O}";
                partnerSettlement.DigitalSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<PartnerSettlementMasterDto>.Success(MapToDto(partnerSettlement));
    }

    public async Task<Result<PartnerSettlementMasterDto>> GetPartnerSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default)
    {
        var partnerSettlement = await _context.PartnerSettlementMasters
            .Include(p => p.TripItems)
            .Include(p => p.PartnerExpenses)
            .FirstOrDefaultAsync(p => p.Id == settlementId, cancellationToken);

        if (partnerSettlement == null)
            return Result<PartnerSettlementMasterDto>.Failure("La liquidación de socio no existe.");

        return Result<PartnerSettlementMasterDto>.Success(MapToDto(partnerSettlement));
    }

    public async Task<Result<IReadOnlyList<PartnerSettlementMasterDto>>> GetPartnerSettlementsAsync(int? partnerVendorId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.PartnerSettlementMasters
            .Include(p => p.TripItems)
            .Include(p => p.PartnerExpenses)
            .AsQueryable();

        if (partnerVendorId.HasValue)
            query = query.Where(p => p.PartnerVendorId == partnerVendorId.Value);

        var list = await query
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(MapToDto).ToList();
        return Result<IReadOnlyList<PartnerSettlementMasterDto>>.Success(dtos);
    }

    public async Task<Result<TripSettlementDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var driverSettlements = await _context.TripSettlementMasters.ToListAsync(cancellationToken);
        var partnerSettlements = await _context.PartnerSettlementMasters.ToListAsync(cancellationToken);

        var summary = new TripSettlementDashboardSummaryDto(
            TotalSettlementsCount: driverSettlements.Count,
            TotalGrossFreightBilled: driverSettlements.Sum(s => s.GrossFreightBilledAmount),
            TotalCommissionsPaid: driverSettlements.Sum(s => s.CommissionAmount),
            TotalBonusesPaid: driverSettlements.Sum(s => s.TotalBonusesAmount),
            TotalDeductionsRetained: driverSettlements.Sum(s => s.TotalDeductionsAmount),
            TotalNetDisbursed: driverSettlements.Sum(s => s.NetPayableAmount),
            PendingAuthorizationsCount: driverSettlements.Count(s => s.Status == TripSettlementStatus.PendienteAutorizacion),
            PartnerSettlementsCount: partnerSettlements.Count,
            TotalPartnerNetPaid: partnerSettlements.Sum(p => p.NetPayableToPartner)
        );

        return Result<TripSettlementDashboardSummaryDto>.Success(summary);
    }
}
