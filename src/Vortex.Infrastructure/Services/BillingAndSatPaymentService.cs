using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.BillingAndSat.DTOs;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndSatPaymentService : IBillingAndSatPaymentService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<BillingAndSatPaymentService> _logger;

    public BillingAndSatPaymentService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<BillingAndSatPaymentService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<BillingAndSatKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var creditNotes = await _dbContext.CommercialCreditDebitNotes
                .Where(n => n.NoteType == "NotaCredito" && !n.IsDeleted)
                .ToListAsync(cancellationToken);

            var debitNotes = await _dbContext.CommercialCreditDebitNotes
                .Where(n => n.NoteType == "NotaCargo" && !n.IsDeleted)
                .ToListAsync(cancellationToken);

            var pendingCancellations = await _dbContext.FiscalCancellationNotices
                .CountAsync(c => c.CancellationStatus == "Solicitada" || c.CancellationStatus == "EnProcesoAceptacion", cancellationToken);

            var conceptsCount = await _dbContext.BillingConceptCatalogItems
                .CountAsync(c => c.IsActive && !c.IsDeleted, cancellationToken);

            var mandatoryStampClients = await _dbContext.ClientBillingSchedulePolicies
                .CountAsync(p => p.EnforceStampBeforeDispatch && p.IsActive && !p.IsDeleted, cancellationToken);

            var totalComplementsAmount = await _dbContext.InvoiceComplementAttachmentRecords
                .Where(a => a.IsActive && !a.IsDeleted)
                .SumAsync(a => (decimal?)a.AmountApplied, cancellationToken) ?? 0m;

            var kpi = new BillingAndSatKpiDto(
                ActiveCreditNotesCount: creditNotes.Count,
                TotalCreditNotesAmount: creditNotes.Sum(n => n.TotalAmount),
                ActiveDebitNotesCount: debitNotes.Count,
                TotalDebitNotesAmount: debitNotes.Sum(n => n.TotalAmount),
                PendingCancellationRequestsCount: pendingCancellations,
                ActiveBillingConceptsCount: conceptsCount,
                ClientsWithMandatoryStampCount: mandatoryStampClients,
                TotalComplementsAmount: totalComplementsAmount
            );

            return Result<BillingAndSatKpiDto>.Success(kpi);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de facturación y pagos SAT para empresa {CompanyId}", companyId);
            return Result<BillingAndSatKpiDto>.Failure("No fue posible calcular los KPIs operativos de facturación.");
        }
    }

    public async Task<Result<IReadOnlyList<CreditDebitNoteDto>>> GetCreditDebitNotesAsync(int companyId, string? noteType = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialCreditDebitNotes.Where(n => !n.IsDeleted);

            if (!string.IsNullOrWhiteSpace(noteType))
            {
                query = query.Where(n => n.NoteType == noteType);
            }

            var entities = await query.OrderByDescending(n => n.CreatedAtUtc).ToListAsync(cancellationToken);
            var dtos = entities.Select(MapToDto).ToList();

            return Result<IReadOnlyList<CreditDebitNoteDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar notas de crédito/cargo para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<CreditDebitNoteDto>>.Failure("No fue posible recuperar el listado de notas fiscales.");
        }
    }

    public async Task<Result<CreditDebitNoteDto>> CreateCreditDebitNoteAsync(int companyId, CreateCreditDebitNoteCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IBillingAndSatPaymentPolicy>(companyId);

            var prefix = command.NoteType == "NotaCargo" ? "ND" : "NC";
            var count = await _dbContext.CommercialCreditDebitNotes
                .CountAsync(n => n.NoteType == command.NoteType && n.CompanyId == companyId, cancellationToken);
            var folio = $"{prefix}-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var digitalSeal = policy.ComputeDigitalSeal(folio, command.TotalAmount, command.CustomerRfc, DateTime.UtcNow);

            var initialStatus = "Borrador";
            if (policy.RequiresDualAuthorizationForCreditNotes(companyId, command.TotalAmount))
            {
                initialStatus = "PendienteAprobacionDual";
            }

            var note = new CommercialCreditDebitNote
            {
                CompanyId = companyId,
                Folio = folio,
                NoteType = command.NoteType,
                CustomerId = command.CustomerId,
                CustomerRfc = command.CustomerRfc.Trim().ToUpperInvariant(),
                CustomerBusinessName = command.CustomerBusinessName.Trim(),
                RelatedInvoiceUuid = command.RelatedInvoiceUuid.Trim(),
                RelatedInvoiceFolio = command.RelatedInvoiceFolio.Trim(),
                CfdiRelationType = string.IsNullOrWhiteSpace(command.CfdiRelationType) ? policy.DefaultSatRelationTypeForCreditNote(companyId) : command.CfdiRelationType,
                Currency = string.IsNullOrWhiteSpace(command.Currency) ? "MXN" : command.Currency.ToUpperInvariant(),
                ExchangeRate = command.ExchangeRate <= 0 ? 1.0m : command.ExchangeRate,
                Subtotal = command.Subtotal,
                TaxVatAmount = command.TaxVatAmount,
                TaxRetentionAmount = command.TaxRetentionAmount,
                TotalAmount = command.TotalAmount,
                ConceptReason = command.ConceptReason.Trim(),
                Status = initialStatus,
                DigitalSealSha256 = digitalSeal,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            await _dbContext.CommercialCreditDebitNotes.AddAsync(note, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CreditDebitNoteDto>.Success(MapToDto(note));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear nota fiscal para empresa {CompanyId}", companyId);
            return Result<CreditDebitNoteDto>.Failure("No fue posible registrar la nota fiscal.");
        }
    }

    public async Task<Result<CreditDebitNoteDto>> StampCreditDebitNoteAsync(int companyId, int noteId, CancellationToken cancellationToken = default)
    {
        try
        {
            var note = await _dbContext.CommercialCreditDebitNotes
                .FirstOrDefaultAsync(n => n.Id == noteId && !n.IsDeleted, cancellationToken);

            if (note == null)
            {
                return Result<CreditDebitNoteDto>.Failure("La nota fiscal solicitada no existe.");
            }

            if (note.Status == "Timbrada")
            {
                return Result<CreditDebitNoteDto>.Failure("La nota fiscal ya se encuentra timbrada ante el PAC/SAT.");
            }

            note.PacUuid = Guid.NewGuid().ToString().ToUpperInvariant();
            note.PacStampDateUtc = DateTime.UtcNow;
            note.Status = "Timbrada";
            note.UpdatedAtUtc = DateTime.UtcNow;
            note.UpdatedBy = "PacEmulator";

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CreditDebitNoteDto>.Success(MapToDto(note));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar nota fiscal {NoteId} para empresa {CompanyId}", noteId, companyId);
            return Result<CreditDebitNoteDto>.Failure("Ocurrió un error al procesar el timbrado PAC de la nota.");
        }
    }

    private static CreditDebitNoteDto MapToDto(CommercialCreditDebitNote n)
    {
        return new CreditDebitNoteDto(
            n.Id,
            n.CompanyId,
            n.Folio,
            n.NoteType,
            n.CustomerId,
            n.CustomerRfc,
            n.CustomerBusinessName,
            n.RelatedInvoiceUuid,
            n.RelatedInvoiceFolio,
            n.CfdiRelationType,
            n.Currency,
            n.ExchangeRate,
            n.Subtotal,
            n.TaxVatAmount,
            n.TaxRetentionAmount,
            n.TotalAmount,
            n.ConceptReason,
            n.Status,
            n.PacUuid,
            n.PacStampDateUtc,
            n.DigitalSealSha256,
            n.CreatedAtUtc
        );
    }
}
