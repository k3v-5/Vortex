using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.AccountsPayable.DTOs;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class AccountsPayableService
{
    public async Task<Result<List<VendorContraReciboDto>>> GetContraRecibosAsync(int companyId, string? status, CancellationToken ct = default)
    {
        var query = _dbContext.VendorContraRecibos
            .Include(x => x.Items)
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var entities = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var dtos = entities.Select(MapContraReciboToDto).ToList();
        return Result<List<VendorContraReciboDto>>.Success(dtos);
    }

    public async Task<Result<VendorContraReciboDto>> GetContraReciboByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorContraRecibos
            .Include(x => x.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<VendorContraReciboDto>.Failure($"Contra-recibo con ID {id} no encontrado.", "NOT_FOUND");

        return Result<VendorContraReciboDto>.Success(MapContraReciboToDto(entity));
    }

    public async Task<Result<VendorContraReciboDto>> CreateContraReciboAsync(int companyId, CreateVendorContraReciboRequest request, CancellationToken ct = default)
    {
        if (request.InvoiceIds == null || !request.InvoiceIds.Any())
            return Result<VendorContraReciboDto>.Failure("Debe incluir al menos una factura para generar el contra-recibo.", "VALIDATION_FAILED");

        var invoices = await _dbContext.VendorInvoices
            .Where(x => x.CompanyId == companyId && request.InvoiceIds.Contains(x.Id))
            .ToListAsync(ct);

        if (!invoices.Any())
            return Result<VendorContraReciboDto>.Failure("No se encontraron facturas válidas seleccionadas.", "NOT_FOUND");

        var nextCount = await _dbContext.VendorContraRecibos.CountAsync(x => x.CompanyId == companyId, ct) + 1;
        var folio = $"CR-{DateTime.UtcNow.Year}-{nextCount:D4}";

        var totalAmount = invoices.Sum(x => x.CurrentBalance);
        var scheduledDate = invoices.Any()
            ? invoices.Min(x => x.DueDateUtc)
            : DateTime.UtcNow.AddDays(30);

        var contraRecibo = new VendorContraRecibo
        {
            CompanyId = companyId,
            Folio = folio,
            VendorId = request.VendorId,
            VendorLegalName = request.VendorLegalName,
            VendorRfc = request.VendorRfc,
            ReceptionDateUtc = request.ReceptionDateUtc,
            ScheduledPaymentDateUtc = scheduledDate,
            TotalInvoicesCount = invoices.Count,
            TotalAmount = totalAmount,
            OutstandingAmount = totalAmount,
            Status = "EMITIDO",
            ReceivedBy = request.ReceivedBy,
            Notes = request.Notes
        };

        foreach (var inv in invoices)
        {
            contraRecibo.Items.Add(new VendorContraReciboItem
            {
                VendorInvoiceId = inv.Id,
                InvoiceSeries = inv.Series,
                InvoiceFolio = inv.Folio,
                InvoiceUuid = inv.Uuid,
                OriginalInvoiceAmount = inv.TotalAmount,
                AmountToPay = inv.CurrentBalance,
                RemainingBalance = inv.CurrentBalance,
                InvoiceIssueDateUtc = inv.IssueDateUtc,
                InvoiceDueDateUtc = inv.DueDateUtc
            });

            inv.Status = "EN_CONTRARECIBO";
            inv.ContraReciboFolio = folio;
        }

        _dbContext.VendorContraRecibos.Add(contraRecibo);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorContraReciboDto>.Success(MapContraReciboToDto(contraRecibo));
    }

    public async Task<Result<VendorContraReciboDto>> AuthorizeContraReciboAsync(int companyId, int id, AuthorizeContraReciboRequest request, CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorContraRecibos
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<VendorContraReciboDto>.Failure($"Contra-recibo con ID {id} no encontrado.", "NOT_FOUND");

        entity.Status = "AUTORIZADO_PAGO";
        entity.AuthorizedBy = request.AuthorizedBy;
        entity.PaymentReference = request.PaymentReference;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            entity.Notes = $"{entity.Notes} | {request.Notes}".Trim(' ', '|');
        }

        var invoiceIds = entity.Items.Select(x => x.VendorInvoiceId).ToList();
        var invoices = await _dbContext.VendorInvoices
            .Where(x => x.CompanyId == companyId && invoiceIds.Contains(x.Id))
            .ToListAsync(ct);

        foreach (var inv in invoices)
        {
            inv.Status = "PROGRAMADA_PAGO";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorContraReciboDto>.Success(MapContraReciboToDto(entity));
    }

    public async Task<Result<List<VendorPaymentScheduleDto>>> GetPaymentSchedulesAsync(int companyId, CancellationToken ct = default)
    {
        var entities = await _dbContext.VendorPaymentSchedules
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var dtos = entities.Select(MapScheduleToDto).ToList();
        return Result<List<VendorPaymentScheduleDto>>.Success(dtos);
    }

    public async Task<Result<VendorPaymentScheduleDto>> CreatePaymentScheduleAsync(int companyId, CreateVendorPaymentScheduleRequest request, CancellationToken ct = default)
    {
        var contraRecibos = await _dbContext.VendorContraRecibos
            .Where(x => x.CompanyId == companyId && request.ContraReciboIds.Contains(x.Id))
            .ToListAsync(ct);

        if (!contraRecibos.Any())
            return Result<VendorPaymentScheduleDto>.Failure("Debe seleccionar al menos un contra-recibo autorizado.", "VALIDATION_FAILED");

        var nextCount = await _dbContext.VendorPaymentSchedules.CountAsync(x => x.CompanyId == companyId, ct) + 1;
        var batchFolio = $"PAG-BTH-{DateTime.UtcNow.Year}-{nextCount:D4}";

        var totalAmount = contraRecibos.Sum(x => x.OutstandingAmount);
        var totalInvoices = contraRecibos.Sum(x => x.TotalInvoicesCount);
        var distinctVendors = contraRecibos.Select(x => x.VendorId).Distinct().Count();

        var batch = new VendorPaymentSchedule
        {
            CompanyId = companyId,
            BatchFolio = batchFolio,
            ScheduledDateUtc = request.ScheduledDateUtc,
            BankAccountId = request.BankAccountId,
            BankAccountAlias = request.BankAccountAlias,
            TotalInvoicesCount = totalInvoices,
            TotalVendorsCount = distinctVendors,
            TotalDisbursementAmountMxn = totalAmount,
            Status = "PROGRAMADO",
            AuthorizedBy = request.AuthorizedBy,
            BankSpeiBatchReference = $"SPEI-{DateTime.UtcNow:yyyyMMdd}-{nextCount:D3}",
            Notes = request.Notes
        };

        _dbContext.VendorPaymentSchedules.Add(batch);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorPaymentScheduleDto>.Success(MapScheduleToDto(batch));
    }

    private static VendorContraReciboDto MapContraReciboToDto(VendorContraRecibo x) =>
        new(
            x.Id,
            x.CompanyId,
            x.Folio,
            x.VendorId,
            x.VendorLegalName,
            x.VendorRfc,
            x.ReceptionDateUtc,
            x.ScheduledPaymentDateUtc,
            x.TotalInvoicesCount,
            x.TotalAmount,
            x.OutstandingAmount,
            x.Status,
            x.ReceivedBy,
            x.AuthorizedBy,
            x.PaymentReference,
            x.Notes,
            x.Items.Select(i => new VendorContraReciboItemDto(
                i.Id,
                i.VendorContraReciboId,
                i.VendorInvoiceId,
                i.InvoiceSeries,
                i.InvoiceFolio,
                i.InvoiceUuid,
                i.OriginalInvoiceAmount,
                i.AmountToPay,
                i.RemainingBalance,
                i.InvoiceIssueDateUtc,
                i.InvoiceDueDateUtc
            )).ToList(),
            x.CreatedAtUtc
        );

    private static VendorPaymentScheduleDto MapScheduleToDto(VendorPaymentSchedule x) =>
        new(
            x.Id,
            x.CompanyId,
            x.BatchFolio,
            x.ScheduledDateUtc,
            x.ExecutedDateUtc,
            x.BankAccountId,
            x.BankAccountAlias,
            x.TotalInvoicesCount,
            x.TotalVendorsCount,
            x.TotalDisbursementAmountMxn,
            x.Status,
            x.AuthorizedBy,
            x.BankSpeiBatchReference,
            x.Notes,
            x.CreatedAtUtc
        );
}
