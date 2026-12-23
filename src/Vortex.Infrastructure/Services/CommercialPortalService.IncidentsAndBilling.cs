using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPortalService
{
    public async Task<Result<List<CommercialIncidentDto>>> GetCommercialIncidentsAsync(
        int? accountId = null,
        CommercialIncidentStatus? status = null,
        int? companyId = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.B2bCommercialIncidents
                .AsNoTracking()
                .Include(i => i.CommercialAccount)
                .Where(i => i.CompanyId == cid);

            if (accountId.HasValue)
            {
                query = query.Where(i => i.CommercialAccountId == accountId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(i => i.Status == status.Value);
            }

            var incidents = await query
                .OrderByDescending(i => i.CreatedAtUtc)
                .Select(i => new CommercialIncidentDto(
                    i.Id,
                    i.CompanyId,
                    i.CommercialAccountId,
                    i.CommercialAccount != null ? i.CommercialAccount.LegalBusinessName : "N/A",
                    i.Folio,
                    i.Title,
                    i.IncidentCategory,
                    i.Severity,
                    i.Status,
                    i.AssociatedOrderOrInvoiceFolio,
                    i.ReportedBy,
                    i.IncidentDescription,
                    i.AssignedRepresentativeName,
                    i.ResolutionNotes,
                    i.ResolvedAtUtc,
                    i.FinancialImpactAmount,
                    i.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<CommercialIncidentDto>>.Success(incidents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incidencias comerciales");
            return Result<List<CommercialIncidentDto>>.Failure($"Error al obtener incidencias: {ex.Message}");
        }
    }

    public async Task<Result<CommercialIncidentDto>> ReportCommercialIncidentAsync(
        ReportCommercialIncidentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _context.B2bCommercialAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CommercialAccountId && a.CompanyId == companyId, ct);

            if (account == null)
            {
                return Result<CommercialIncidentDto>.Failure($"La cuenta comercial especificada no existe.");
            }

            var folio = $"INC-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var incident = new B2bCommercialIncident
            {
                CompanyId = companyId,
                CommercialAccountId = request.CommercialAccountId,
                Folio = folio,
                Title = request.Title.Trim(),
                IncidentCategory = request.IncidentCategory.Trim(),
                Severity = request.Severity,
                Status = CommercialIncidentStatus.Open,
                AssociatedOrderOrInvoiceFolio = request.AssociatedOrderOrInvoiceFolio?.Trim(),
                ReportedBy = request.ReportedBy.Trim(),
                IncidentDescription = request.IncidentDescription.Trim(),
                AssignedRepresentativeName = "Atención a Clientes",
                FinancialImpactAmount = request.FinancialImpactAmount,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.B2bCommercialIncidents.Add(incident);
            await _context.SaveChangesAsync(ct);

            var dto = new CommercialIncidentDto(
                incident.Id,
                incident.CompanyId,
                incident.CommercialAccountId,
                account.LegalBusinessName,
                incident.Folio,
                incident.Title,
                incident.IncidentCategory,
                incident.Severity,
                incident.Status,
                incident.AssociatedOrderOrInvoiceFolio,
                incident.ReportedBy,
                incident.IncidentDescription,
                incident.AssignedRepresentativeName,
                incident.ResolutionNotes,
                incident.ResolvedAtUtc,
                incident.FinancialImpactAmount,
                incident.CreatedAtUtc
            );

            return Result<CommercialIncidentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reportar incidencia comercial para cuenta {AccountId}", request.CommercialAccountId);
            return Result<CommercialIncidentDto>.Failure($"Error al registrar incidencia: {ex.Message}");
        }
    }

    public async Task<Result<CommercialIncidentDto>> ResolveCommercialIncidentAsync(
        ResolveCommercialIncidentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var incident = await _context.B2bCommercialIncidents
                .Include(i => i.CommercialAccount)
                .FirstOrDefaultAsync(i => i.Id == request.IncidentId && i.CompanyId == companyId, ct);

            if (incident == null)
            {
                return Result<CommercialIncidentDto>.Failure($"No se encontró la incidencia comercial con ID {request.IncidentId}.");
            }

            incident.Status = request.FinalStatus;
            incident.ResolutionNotes = request.ResolutionNotes.Trim();
            incident.ResolvedAtUtc = DateTime.UtcNow;
            incident.UpdatedBy = user;
            incident.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new CommercialIncidentDto(
                incident.Id,
                incident.CompanyId,
                incident.CommercialAccountId,
                incident.CommercialAccount != null ? incident.CommercialAccount.LegalBusinessName : "N/A",
                incident.Folio,
                incident.Title,
                incident.IncidentCategory,
                incident.Severity,
                incident.Status,
                incident.AssociatedOrderOrInvoiceFolio,
                incident.ReportedBy,
                incident.IncidentDescription,
                incident.AssignedRepresentativeName,
                incident.ResolutionNotes,
                incident.ResolvedAtUtc,
                incident.FinancialImpactAmount,
                incident.CreatedAtUtc
            );

            return Result<CommercialIncidentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver incidencia comercial {IncidentId}", request.IncidentId);
            return Result<CommercialIncidentDto>.Failure($"Error al resolver incidencia: {ex.Message}");
        }
    }

    public async Task<Result<ClientBillingRequirementDto>> GetClientBillingRequirementAsync(int accountId, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var req = await _context.B2bClientBillingRequirements
                .AsNoTracking()
                .Include(r => r.CommercialAccount)
                .FirstOrDefaultAsync(r => r.CommercialAccountId == accountId && r.CompanyId == cid, ct);

            if (req == null)
            {
                var account = await _context.B2bCommercialAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == accountId && a.CompanyId == cid, ct);
                var fallback = new ClientBillingRequirementDto(
                    0,
                    cid,
                    accountId,
                    account?.LegalBusinessName ?? "N/A",
                    RequiresPurchaseOrderRef: true,
                    RequiresDeliveryProofPod: true,
                    RequiresXmlAddenda: false,
                    AddendaIdentifier: null,
                    DefaultCfdiUsageCode: "G03",
                    DefaultPaymentMethodCode: "PPD",
                    DefaultPaymentTypeCode: "99",
                    RequiresAdvanceCopyByEmail: true,
                    NotificationEmails: account?.PrimaryEmail ?? string.Empty,
                    SpecificBillingInstructions: null,
                    CreatedAtUtc: DateTime.UtcNow
                );
                return Result<ClientBillingRequirementDto>.Success(fallback);
            }

            var dto = new ClientBillingRequirementDto(
                req.Id,
                req.CompanyId,
                req.CommercialAccountId,
                req.CommercialAccount != null ? req.CommercialAccount.LegalBusinessName : "N/A",
                req.RequiresPurchaseOrderRef,
                req.RequiresDeliveryProofPod,
                req.RequiresXmlAddenda,
                req.AddendaIdentifier,
                req.DefaultCfdiUsageCode,
                req.DefaultPaymentMethodCode,
                req.DefaultPaymentTypeCode,
                req.RequiresAdvanceCopyByEmail,
                req.NotificationEmails,
                req.SpecificBillingInstructions,
                req.CreatedAtUtc
            );

            return Result<ClientBillingRequirementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar requisitos de timbrado para cliente {AccountId}", accountId);
            return Result<ClientBillingRequirementDto>.Failure($"Error al consultar requisitos: {ex.Message}");
        }
    }

    public async Task<Result<ClientBillingRequirementDto>> SetClientBillingRequirementAsync(
        SetClientBillingRequirementRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _context.B2bCommercialAccounts
                .FirstOrDefaultAsync(a => a.Id == request.CommercialAccountId && a.CompanyId == companyId, ct);

            if (account == null)
            {
                return Result<ClientBillingRequirementDto>.Failure("Cuenta comercial no encontrada.");
            }

            var existing = await _context.B2bClientBillingRequirements
                .FirstOrDefaultAsync(r => r.CommercialAccountId == request.CommercialAccountId && r.CompanyId == companyId, ct);

            if (existing == null)
            {
                existing = new B2bClientBillingRequirement
                {
                    CompanyId = companyId,
                    CommercialAccountId = request.CommercialAccountId,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _context.B2bClientBillingRequirements.Add(existing);
            }
            else
            {
                existing.UpdatedBy = user;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }

            existing.RequiresPurchaseOrderRef = request.RequiresPurchaseOrderRef;
            existing.RequiresDeliveryProofPod = request.RequiresDeliveryProofPod;
            existing.RequiresXmlAddenda = request.RequiresXmlAddenda;
            existing.AddendaIdentifier = request.AddendaIdentifier;
            existing.DefaultCfdiUsageCode = request.DefaultCfdiUsageCode;
            existing.DefaultPaymentMethodCode = request.DefaultPaymentMethodCode;
            existing.DefaultPaymentTypeCode = request.DefaultPaymentTypeCode;
            existing.RequiresAdvanceCopyByEmail = request.RequiresAdvanceCopyByEmail;
            existing.NotificationEmails = request.NotificationEmails;
            existing.SpecificBillingInstructions = request.SpecificBillingInstructions;

            await _context.SaveChangesAsync(ct);
            return await GetClientBillingRequirementAsync(request.CommercialAccountId, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar requisitos de timbrado para cuenta {AccountId}", request.CommercialAccountId);
            return Result<ClientBillingRequirementDto>.Failure($"Error al actualizar requisitos de timbrado: {ex.Message}");
        }
    }

    public async Task<Result<List<CommercialStatementItemDto>>> GetStatementItemsAsync(int accountId, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var items = await _context.B2bCommercialStatementItems
                .AsNoTracking()
                .Include(s => s.CommercialAccount)
                .Where(s => s.CommercialAccountId == accountId && s.CompanyId == cid)
                .OrderBy(s => s.DueDateUtc)
                .Select(s => new CommercialStatementItemDto(
                    s.Id,
                    s.CompanyId,
                    s.CommercialAccountId,
                    s.CommercialAccount != null ? s.CommercialAccount.LegalBusinessName : "N/A",
                    s.DocumentFolio,
                    s.DocumentType,
                    s.IssueDateUtc,
                    s.DueDateUtc,
                    s.TotalAmount,
                    s.OutstandingBalance,
                    s.Currency,
                    s.DaysOverdue,
                    s.Status,
                    s.UuidFiscal
                ))
                .ToListAsync(ct);

            return Result<List<CommercialStatementItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar estado de cuenta comercial para ID {AccountId}", accountId);
            return Result<List<CommercialStatementItemDto>>.Failure($"Error al obtener partidas de estado de cuenta: {ex.Message}");
        }
    }
}
