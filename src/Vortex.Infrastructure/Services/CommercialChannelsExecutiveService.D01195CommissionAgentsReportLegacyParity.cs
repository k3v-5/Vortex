using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialChannelsExecutiveService
{
    private static string NormalizeCommissionCurrency(string? currency)
    {
        var raw = (currency ?? string.Empty).Trim().ToUpperInvariant();
        return raw is "DOLA" or "USD" ? "USD" : "MXN";
    }

    public async Task<Result<IReadOnlyList<CommissionAgentOptionLegacyDto>>> GetCommissionAgentOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CommissionAgentOptionLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var options = await _dbContext.ExternalCommissionAgentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO")
            .OrderBy(x => x.AgentFullName)
            .Select(x => new CommissionAgentOptionLegacyDto(
                x.Id,
                x.AgentCode,
                x.AgentFullName,
                x.TaxIdRfc,
                x.BalanceOutstandingMxn))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CommissionAgentOptionLegacyDto>>.Success(options);
    }

    public async Task<Result<CommissionAgentReportResultLegacyDto>> QueryCommissionAgentReportLegacyAsync(
        int companyId,
        int? commissionAgentId,
        string? currency,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CommissionAgentReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        if (commissionAgentId is not > 0 || string.IsNullOrWhiteSpace(currency))
        {
            return Result<CommissionAgentReportResultLegacyDto>.Failure(
                "Es obligatorio seleccionar a un comisionista y el tipo de moneda para ver los registros",
                "VALIDATION_ERROR");
        }

        var agent = await _dbContext.ExternalCommissionAgentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == commissionAgentId.Value, ct);

        if (agent == null)
            return Result<CommissionAgentReportResultLegacyDto>.Failure("Comisionista no encontrado.", "NOT_FOUND");

        var rawCurrency = currency.Trim().ToUpperInvariant();
        var normalizedCurrency = NormalizeCommissionCurrency(rawCurrency);

        var items = new List<CommissionAgentReportItemLegacyDto>();
        if (agent.BalanceOutstandingMxn > 0m)
        {
            items.Add(new CommissionAgentReportItemLegacyDto(
                agent.Id,
                agent.AgentCode,
                agent.AgentFullName,
                agent.TaxIdRfc,
                agent.BankClabe,
                rawCurrency,
                normalizedCurrency,
                agent.TotalSalesAttributedMxn,
                agent.CommissionAccruedMxn,
                agent.CommissionPaidMxn,
                agent.BalanceOutstandingMxn,
                agent.Status));
        }

        var existingInvoicesCount = await _dbContext.VendorPayableInvoices
            .AsNoTracking()
            .CountAsync(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.BeneficiaryId == agent.Id
                && x.Currency == normalizedCurrency, ct);

        return Result<CommissionAgentReportResultLegacyDto>.Success(
            new CommissionAgentReportResultLegacyDto(
                companyId,
                agent.Id,
                rawCurrency,
                normalizedCurrency,
                items.Count,
                items.Sum(i => i.PendingAmount),
                existingInvoicesCount,
                items));
    }

    public async Task<Result<GenerateCommissionPayableResultLegacyDto>> GenerateCommissionAgentPayableLegacyAsync(
        GenerateCommissionPayableLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateCommissionPayableLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var firstError = validation.Errors[0].ErrorMessage;
            var code = firstError.Contains("diferente moneda", StringComparison.OrdinalIgnoreCase)
                ? "MIXED_CURRENCY"
                : "VALIDATION_ERROR";
            return Result<GenerateCommissionPayableResultLegacyDto>.Failure(firstError, code);
        }

        var distinctCurrencies = request.Items
            .Select(i => NormalizeCommissionCurrency(i.Currency))
            .Distinct()
            .ToList();

        if (distinctCurrencies.Count != 1)
        {
            return Result<GenerateCommissionPayableResultLegacyDto>.Failure(
                "No se pueden agrupar comisionistas con diferente moneda en una misma CXP.",
                "MIXED_CURRENCY");
        }

        var targetCurrency = distinctCurrencies[0];
        var agentIds = request.Items.Select(i => i.CommissionAgentId).Distinct().ToList();
        var agents = await _dbContext.ExternalCommissionAgentRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && agentIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);

        if (agents.Count != agentIds.Count)
            return Result<GenerateCommissionPayableResultLegacyDto>.Failure("Uno o más comisionistas no existen.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var totalAmount = request.Items.Sum(i => i.Amount);

        foreach (var item in request.Items)
        {
            var agent = agents[item.CommissionAgentId];
            if (agent.BalanceOutstandingMxn < item.Amount)
            {
                return Result<GenerateCommissionPayableResultLegacyDto>.Failure(
                    $"Saldo pendiente insuficiente para comisionista {agent.AgentFullName}.",
                    "INSUFFICIENT_BALANCE");
            }
            agent.CommissionPaidMxn += item.Amount;
            agent.BalanceOutstandingMxn = Math.Max(0m, agent.CommissionAccruedMxn - agent.CommissionPaidMxn);
            agent.UpdatedAtUtc = nowUtc;
            agent.UpdatedBy = actor;
        }

        var primaryAgent = agents[request.Items[0].CommissionAgentId];
        var invoiceFolio = $"COM-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var invoice = new VendorPayableInvoice
        {
            CompanyId = request.CompanyId,
            BeneficiaryId = primaryAgent.Id,
            VendorRfc = string.IsNullOrWhiteSpace(primaryAgent.TaxIdRfc) ? "XAXX010101000" : primaryAgent.TaxIdRfc,
            VendorName = primaryAgent.AgentFullName,
            InvoiceSeries = "COM",
            InvoiceFolio = invoiceFolio,
            IssueDate = nowUtc,
            DueDate = nowUtc.AddDays(15),
            ReceptionDate = nowUtc,
            Currency = targetCurrency,
            ExchangeRate = targetCurrency == "USD" ? (request.ExchangeRate > 0m ? request.ExchangeRate : 17.50m) : 1.0m,
            Subtotal = totalAmount,
            TaxIva = 0m,
            TaxRetIva = 0m,
            TaxRetIsr = 0m,
            TotalAmount = totalAmount,
            CurrentBalance = totalAmount,
            PaidAmount = 0m,
            Status = "REGISTERED",
            Notes = $"CXP Comisionistas ({request.Items.Count} registros, {targetCurrency})",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.VendorPayableInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GenerateCommissionPayableResultLegacyDto>.Success(
            new GenerateCommissionPayableResultLegacyDto(
                invoice.Id,
                invoice.InvoiceFolio,
                targetCurrency,
                totalAmount,
                request.Items.Count,
                $"Se creó la CXP correctamente con el ID: {invoice.Id}"));
    }
}
