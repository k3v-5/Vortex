using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;

namespace Vortex.Infrastructure.Services;

public partial class CreditNoteAndRepService : ICreditNoteAndRepService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<CreditNoteAndRepService> _logger;
    private readonly IPacTimbradoService _pacService;

    public CreditNoteAndRepService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<CreditNoteAndRepService> logger,
        IPacTimbradoService? pacService = null)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
        _pacService = pacService ?? new PacTimbradoEmulatorService();
    }

    public async Task<Result<PagedResult<CreditNoteSummaryDto>>> GetCreditNotesAsync(
        int companyId,
        int page,
        int pageSize,
        string? search,
        CreditNoteStatus? status,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.CreditNotes
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x => x.Folio.ToLower().Contains(term) ||
                                         x.CustomerName.ToLower().Contains(term) ||
                                         x.CustomerRfc.ToLower().Contains(term));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CreditNoteSummaryDto(
                    x.Id,
                    x.CompanyId,
                    x.Folio,
                    x.Serie,
                    x.CustomerId,
                    x.CustomerName,
                    x.CustomerRfc,
                    x.Currency,
                    x.Subtotal,
                    x.VatAmount,
                    x.RetentionVatAmount,
                    x.TotalAmount,
                    x.AvailableBalance,
                    x.Status,
                    x.ConceptType,
                    x.FiscalUuid,
                    x.TimbradoAtUtc,
                    x.PacProvider,
                    x.RequiresDualApproval,
                    x.IsApproved,
                    x.ApprovedByUser,
                    x.SecurityHashSha256,
                    x.CreatedAtUtc))
                .ToListAsync(ct);

            return Result<PagedResult<CreditNoteSummaryDto>>.Success(
                new PagedResult<CreditNoteSummaryDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar notas de crédito para la empresa {CompanyId}", companyId);
            return Result<PagedResult<CreditNoteSummaryDto>>.Failure($"Error al consultar notas de crédito: {ex.Message}");
        }
    }

    public async Task<Result<CreditNoteDetailDto>> GetCreditNoteByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        try
        {
            var note = await _dbContext.CreditNotes
                .AsNoTracking()
                .Include(x => x.Items)
                .Include(x => x.Applications)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (note == null)
            {
                return Result<CreditNoteDetailDto>.Failure($"No se encontró la nota de crédito con ID {id}.");
            }

            var summary = new CreditNoteSummaryDto(
                note.Id,
                note.CompanyId,
                note.Folio,
                note.Serie,
                note.CustomerId,
                note.CustomerName,
                note.CustomerRfc,
                note.Currency,
                note.Subtotal,
                note.VatAmount,
                note.RetentionVatAmount,
                note.TotalAmount,
                note.AvailableBalance,
                note.Status,
                note.ConceptType,
                note.FiscalUuid,
                note.TimbradoAtUtc,
                note.PacProvider,
                note.RequiresDualApproval,
                note.IsApproved,
                note.ApprovedByUser,
                note.SecurityHashSha256,
                note.CreatedAtUtc);

            var items = note.Items.Select(i => new CreditNoteItemDto(
                i.Id,
                i.CreditNoteId,
                i.SatProductCode,
                i.SatUnitCode,
                i.Description,
                i.Quantity,
                i.UnitPrice,
                i.Subtotal,
                i.VatAmount,
                i.RetentionVatAmount,
                i.TotalAmount,
                i.RelatedFreightInvoiceId,
                i.RelatedInvoiceFolio)).ToList();

            var apps = note.Applications.Select(a => new CreditNoteApplicationDto(
                a.Id,
                a.CreditNoteId,
                a.FreightInvoiceId,
                a.InvoiceFolio,
                a.InvoiceFiscalUuid,
                a.PreviousInvoiceBalance,
                a.AppliedAmount,
                a.RemainingInvoiceBalance,
                a.InstallmentNumber,
                a.AppliedAtUtc,
                a.AppliedByUser,
                a.ApplicationNotes,
                a.SecurityTokenSha256)).ToList();

            return Result<CreditNoteDetailDto>.Success(new CreditNoteDetailDto(summary, items, apps));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle de la nota de crédito {Id}", id);
            return Result<CreditNoteDetailDto>.Failure($"Error al obtener la nota de crédito: {ex.Message}");
        }
    }

    public async Task<Result<CreditNoteSummaryDto>> CreateCreditNoteAsync(
        CreateCreditNoteCommand command,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICreditNoteAndRepPolicy>(command.CompanyId);

            var subtotal = command.Items.Sum(i => i.Quantity * i.UnitPrice);
            var taxCalc = policy.CalculateCreditNoteTaxes(subtotal, command.VatRate, command.ApplyRetention);

            var count = await _dbContext.CreditNotes.CountAsync(x => x.CompanyId == command.CompanyId, ct);
            var folio = $"NC-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}";

            var validation = policy.ValidateCreditNoteForStamping(new CreditNote
            {
                CompanyId = command.CompanyId,
                CustomerRfc = command.CustomerRfc,
                TotalAmount = taxCalc.TotalAmount,
                Items = command.Items.Select(i => new CreditNoteItem()).ToList()
            }, 0m);

            var securityHash = SecurityHelper.ComputeSha256Hash(
                $"{command.CompanyId}|{folio}|{command.CustomerRfc}|{taxCalc.TotalAmount}|{DateTime.UtcNow:O}");

            var note = new CreditNote
            {
                CompanyId = command.CompanyId,
                Folio = folio,
                Serie = "NC",
                CustomerId = command.CustomerId,
                CustomerName = command.CustomerName,
                CustomerRfc = command.CustomerRfc,
                CustomerTaxRegime = command.CustomerTaxRegime,
                CustomerZipCode = command.CustomerZipCode,
                Currency = command.Currency,
                ExchangeRate = command.ExchangeRate,
                Subtotal = taxCalc.Subtotal,
                VatRate = taxCalc.VatRate,
                VatAmount = taxCalc.VatAmount,
                RetentionVatAmount = taxCalc.RetentionVatAmount,
                TotalAmount = taxCalc.TotalAmount,
                AvailableBalance = taxCalc.TotalAmount,
                Status = CreditNoteStatus.Draft,
                ConceptType = command.ConceptType,
                ReasonNotes = command.ReasonNotes,
                RequiresDualApproval = validation.RequiresDualApproval,
                IsApproved = !validation.RequiresDualApproval,
                SecurityHashSha256 = securityHash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "MESA_FACTURACION"
            };

            foreach (var itemCmd in command.Items)
            {
                var itemSubtotal = itemCmd.Quantity * itemCmd.UnitPrice;
                var itemVat = Math.Round(itemSubtotal * command.VatRate, 2, MidpointRounding.AwayFromZero);
                var itemRet = command.ApplyRetention
                    ? Math.Round(itemSubtotal * 0.04m, 2, MidpointRounding.AwayFromZero)
                    : 0m;
                var itemTotal = itemSubtotal + itemVat - itemRet;

                note.Items.Add(new CreditNoteItem
                {
                    SatProductCode = itemCmd.SatProductCode,
                    SatUnitCode = itemCmd.SatUnitCode,
                    Description = itemCmd.Description,
                    Quantity = itemCmd.Quantity,
                    UnitPrice = itemCmd.UnitPrice,
                    Subtotal = itemSubtotal,
                    VatAmount = itemVat,
                    RetentionVatAmount = itemRet,
                    TotalAmount = itemTotal,
                    RelatedFreightInvoiceId = itemCmd.RelatedFreightInvoiceId,
                    RelatedInvoiceFolio = itemCmd.RelatedInvoiceFolio,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "MESA_FACTURACION"
                });
            }

            _dbContext.CreditNotes.Add(note);
            await _dbContext.SaveChangesAsync(ct);

            _logger.LogInformation("Nota de crédito {Folio} creada con éxito para la empresa {CompanyId}", folio, command.CompanyId);

            return Result<CreditNoteSummaryDto>.Success(new CreditNoteSummaryDto(
                note.Id,
                note.CompanyId,
                note.Folio,
                note.Serie,
                note.CustomerId,
                note.CustomerName,
                note.CustomerRfc,
                note.Currency,
                note.Subtotal,
                note.VatAmount,
                note.RetentionVatAmount,
                note.TotalAmount,
                note.AvailableBalance,
                note.Status,
                note.ConceptType,
                note.FiscalUuid,
                note.TimbradoAtUtc,
                note.PacProvider,
                note.RequiresDualApproval,
                note.IsApproved,
                note.ApprovedByUser,
                note.SecurityHashSha256,
                note.CreatedAtUtc));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear nota de crédito para la empresa {CompanyId}", command.CompanyId);
            return Result<CreditNoteSummaryDto>.Failure($"Error al crear la nota de crédito: {ex.Message}");
        }
    }
}
