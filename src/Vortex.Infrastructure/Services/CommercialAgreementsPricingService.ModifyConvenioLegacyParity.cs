using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<ModifyConvenioAmountResponse>> ModifyConvenioAmountLegacyAsync(
        int companyId,
        ModifyConvenioAmountRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.Id <= 0)
        {
            return Result<ModifyConvenioAmountResponse>.Failure("ID de convenio requerido.");
        }

        var agreement = await _dbContext.CommercialFreightAgreements
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.Id, cancellationToken);

        if (agreement == null)
        {
            return Result<ModifyConvenioAmountResponse>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        // Validación legacy: El importe no puede ser menor al monto liquidado
        decimal liquidatedAmount = agreement.MinimumMonthlyBillingAmount > 0 && request.Importe < (decimal)0.01
            ? agreement.MinimumMonthlyBillingAmount
            : 0;

        if (request.Importe < 0 || (liquidatedAmount > 0 && request.Importe < liquidatedAmount))
        {
            return Result<ModifyConvenioAmountResponse>.Failure("El importe  no puede ser menor al monto liquidado.");
        }

        agreement.MinimumMonthlyBillingAmount = request.Importe;
        agreement.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        agreement.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        string message = $"El registro {agreement.Id} fue actualizado!.";
        return Result<ModifyConvenioAmountResponse>.Success(new ModifyConvenioAmountResponse(true, message, agreement.Id));
    }
}
