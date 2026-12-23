using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PricingMatrixAndCustomerAgreementService
{
    public async Task<Result<List<CommercialCustomerIncidentDto>>> GetIncidentsAsync(string? status = null, string? customerSearch = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialCustomerIncidents.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status.ToLower() == status.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(customerSearch))
            {
                var term = customerSearch.Trim().ToLower();
                query = query.Where(i => i.CustomerName.ToLower().Contains(term) || i.IncidentFolio.ToLower().Contains(term) || i.TravelFolio.ToLower().Contains(term));
            }

            var items = await query
                .OrderByDescending(i => i.CreatedAtUtc)
                .Select(i => new CommercialCustomerIncidentDto(
                    i.Id,
                    i.CompanyId,
                    i.IncidentFolio,
                    i.CustomerId,
                    i.CustomerName,
                    i.TravelFolio,
                    i.IncidentType,
                    i.Severity,
                    i.ClaimAmount,
                    i.IndemnificationAgreedAmount,
                    i.Description,
                    i.ResolutionNotes,
                    i.Status,
                    i.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<List<CommercialCustomerIncidentDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incidencias de clientes.");
            return Result<List<CommercialCustomerIncidentDto>>.Failure("No fue posible obtener las incidencias comerciales.");
        }
    }

    public async Task<Result<CommercialCustomerIncidentDto>> CreateIncidentAsync(RegisterCommercialCustomerIncidentPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _incidentValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialCustomerIncidentDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            var folio = string.IsNullOrWhiteSpace(payload.IncidentFolio)
                ? $"INC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}"
                : payload.IncidentFolio.Trim().ToUpper();

            var entity = new CommercialCustomerIncident
            {
                CompanyId = companyId,
                IncidentFolio = folio,
                CustomerId = payload.CustomerId,
                CustomerName = payload.CustomerName.Trim(),
                TravelFolio = payload.TravelFolio.Trim().ToUpper(),
                IncidentType = payload.IncidentType.Trim().ToUpper(),
                Severity = payload.Severity.Trim().ToUpper(),
                ClaimAmount = payload.ClaimAmount,
                IndemnificationAgreedAmount = 0m,
                Description = payload.Description.Trim(),
                ResolutionNotes = string.Empty,
                Status = "ABIERTO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.CommercialCustomerIncidents.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialCustomerIncidentDto>.Success(new CommercialCustomerIncidentDto(
                entity.Id,
                entity.CompanyId,
                entity.IncidentFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.TravelFolio,
                entity.IncidentType,
                entity.Severity,
                entity.ClaimAmount,
                entity.IndemnificationAgreedAmount,
                entity.Description,
                entity.ResolutionNotes,
                entity.Status,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar la incidencia de cliente.");
            return Result<CommercialCustomerIncidentDto>.Failure("No fue posible registrar la incidencia comercial.");
        }
    }

    public async Task<Result<CommercialCustomerIncidentDto>> ResolveIncidentAsync(ResolveCommercialCustomerIncidentPayload payload, string user, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.CommercialCustomerIncidents
                .FirstOrDefaultAsync(i => i.Id == payload.IncidentId, cancellationToken);

            if (entity == null)
                return Result<CommercialCustomerIncidentDto>.Failure($"No se encontró la incidencia con ID {payload.IncidentId}.");

            entity.IndemnificationAgreedAmount = payload.IndemnificationAgreedAmount;
            entity.ResolutionNotes = payload.ResolutionNotes.Trim();
            entity.Status = payload.Status.Trim().ToUpper();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialCustomerIncidentDto>.Success(new CommercialCustomerIncidentDto(
                entity.Id,
                entity.CompanyId,
                entity.IncidentFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.TravelFolio,
                entity.IncidentType,
                entity.Severity,
                entity.ClaimAmount,
                entity.IndemnificationAgreedAmount,
                entity.Description,
                entity.ResolutionNotes,
                entity.Status,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resolver la incidencia comercial {Id}.", payload.IncidentId);
            return Result<CommercialCustomerIncidentDto>.Failure("Ocurrió un error al actualizar la resolución de la incidencia.");
        }
    }
}
