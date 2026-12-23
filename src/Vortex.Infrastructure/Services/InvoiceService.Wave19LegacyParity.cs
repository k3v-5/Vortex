using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<int>> SaveClientStampingRequirementWave19Async(
        ClientStampingRequirementWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.BeneficiarySubType))
            return Result<int>.Failure("Por favor seleccione el subtipo de beneficiario.");

        var existing = await _context.ClientStampingRequirementRecords
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                && d.CustomerId == request.CustomerId
                && !d.IsDeleted, cancellationToken);

        if (existing is not null && !request.ReplaceExisting)
            return Result<int>.Failure("Elimine el registro anterior para poder guardar nuevamente.");

        if (existing is not null)
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
        }

        var record = new ClientStampingRequirementRecord
        {
            CompanyId = request.CompanyId,
            CustomerId = request.CustomerId,
            Folio = $"REQ-CLI-{request.CustomerId}",
            BeneficiarySubType = request.BeneficiarySubType.Trim(),
            AddendaCode = string.IsNullOrWhiteSpace(request.AddendaCode) ? "GENERAL" : request.AddendaCode.Trim(),
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.ClientStampingRequirementRecords.Add(record);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(record.Id);
    }

    public async Task<Result<BillingForecastAndBalanceWave19Dto>> GetBillingForecastAndClientBalancesWave19Async(
        int companyId,
        int? customerId = null,
        CancellationToken cancellationToken = default)
    {
        var invQuery = _context.AccountsReceivableInvoices
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted);

        if (customerId is > 0)
            invQuery = invQuery.Where(i => i.CustomerId == customerId.Value);

        var activeCount = await invQuery.CountAsync(cancellationToken);
        var balance = await invQuery.SumAsync(i => i.OutstandingBalance, cancellationToken);
        var ccpCount = await _context.CfdiCartaPorteDocuments
            .AsNoTracking()
            .CountAsync(c => c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        return Result<BillingForecastAndBalanceWave19Dto>.Success(
            new BillingForecastAndBalanceWave19Dto(activeCount, balance, ccpCount));
    }
}
