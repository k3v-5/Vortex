using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<string>> CancelOrUncancelCustomerBalanceWave15Async(
        int companyId, CancelCustomerBalanceWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var inv = await _dbContext.AccountsReceivableInvoices
            .FirstOrDefaultAsync(x => x.Id == request.InvoiceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (inv == null)
            return Result<string>.Failure("Factura de saldo cliente no encontrada.", "CUSTOMER_BALANCE_NOT_FOUND");

        if (request.Uncancel)
        {
            inv.OutstandingBalance += request.CancelAmount;
            inv.PaidAmount = Math.Max(0m, inv.PaidAmount - request.CancelAmount);
            inv.Notes = $"[DES_CANCELA_SALDO] {request.Reason.Trim()}";
        }
        else
        {
            var applied = Math.Min(inv.OutstandingBalance, request.CancelAmount);
            inv.PaidAmount += applied;
            inv.OutstandingBalance -= applied;
            inv.Notes = $"[CANCELA_SALDO] {request.Reason.Trim()}";
        }

        inv.UpdatedAtUtc = DateTime.UtcNow;
        inv.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Saldo de factura {inv.InvoiceFolio} actualizado: {inv.OutstandingBalance:0.00}.");
    }

    public async Task<Result<string>> ManageOrAuthorizeAgreementWave15Async(
        int companyId, AuthorizeAgreementWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var kind = request.AgreementKind.Trim().ToUpperInvariant();
        var action = request.ActionType.Trim().ToUpperInvariant();

        if (kind == "PROVEEDOR")
        {
            var ally = await _dbContext.AllyCarrierCommercialAgreementRecords
                .FirstOrDefaultAsync(x => x.Id == request.AgreementId && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (ally == null)
                return Result<string>.Failure("Convenio de proveedor no encontrado.", "VENDOR_AGREEMENT_NOT_FOUND");

            if (action == "DELETE")
            {
                ally.IsDeleted = true;
                ally.IsActive = false;
                ally.Status = "ELIMINADO";
            }
            else
            {
                ally.IsActive = action != "REJECT";
                ally.Status = action == "REJECT" ? "RECHAZADO" : "AUTORIZADO";
            }

            ally.UpdatedAtUtc = DateTime.UtcNow;
            ally.UpdatedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Convenio proveedor {ally.AgreementCode} actualizado a {ally.Status}.");
        }

        var agreement = await _dbContext.CommercialAgreements
            .FirstOrDefaultAsync(x => x.Id == request.AgreementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (agreement == null)
            return Result<string>.Failure("Convenio comercial no encontrado.", "AGREEMENT_NOT_FOUND");

        agreement.Status = action == "DELETE" ? "ELIMINADO" : (action == "REJECT" ? "RECHAZADO" : "AUTORIZADO");
        if (action == "DELETE") agreement.IsDeleted = true;
        agreement.AuthorizedBy = user;
        agreement.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Notes))
            agreement.Notes = request.Notes.Trim();
        agreement.UpdatedAtUtc = DateTime.UtcNow;
        agreement.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Convenio {agreement.AgreementFolio} actualizado a {agreement.Status}.");
    }
}
