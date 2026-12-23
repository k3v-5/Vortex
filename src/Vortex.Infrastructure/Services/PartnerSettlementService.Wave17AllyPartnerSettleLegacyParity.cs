using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PartnerSettlementService
{
    public async Task<Result<decimal>> SettlePartnerOrAllyWave17Async(
        int companyId, PartnerOrAllySettleWave17Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.IsAlly)
        {
            var ally = await _dbContext.AllyCarrierSettlements
                .FirstOrDefaultAsync(x => x.Id == request.TargetSettlementId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (ally == null)
                return Result<decimal>.Failure("Liquidacion de aliado no encontrada.", "ALLY_SETTLEMENT_NOT_FOUND");

            ally.TotalAgreedFreight = request.AdjustedFreightAmount;
            ally.AdvanceDeductionsAmount = request.DeductionAmount;
            ally.NetDisbursementAmount = decimal.Round(request.AdjustedFreightAmount - request.DeductionAmount, 2);
            ally.UpdatedAtUtc = DateTime.UtcNow;
            ally.UpdatedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<decimal>.Success(ally.NetDisbursementAmount);
        }

        var partner = await _dbContext.PartnerSettlementAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.TargetSettlementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (partner == null)
            return Result<decimal>.Failure("Liquidacion de socio no encontrada.", "PARTNER_SETTLEMENT_NOT_FOUND");

        partner.PartnerBalance = decimal.Round(request.AdjustedFreightAmount - request.DeductionAmount, 2);
        partner.Concept = request.Concept.Trim();
        partner.Status = "LIQUIDADO";
        partner.AuthorizedBy = user;
        partner.AuthorizedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<decimal>.Success(partner.PartnerBalance);
    }
}
