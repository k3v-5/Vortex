using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialClausesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ILogger _logger;

    public CommercialClausesService(VortexDbContext dbContext, ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<List<FreightQuoteClauseDto>>> GetClausesAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.FreightQuoteClauses
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(c => new FreightQuoteClauseDto(
                c.Id,
                c.ClauseCode,
                c.ClauseTitle,
                c.ClauseContentText,
                c.IsMandatory,
                c.DisplayOrder,
                c.IsActive
            )).ToList();

            return Result<List<FreightQuoteClauseDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cláusulas de cotización para empresa {CompanyId}", companyId);
            return Result<List<FreightQuoteClauseDto>>.Failure("Error al consultar cláusulas.");
        }
    }

    public async Task<Result<List<PricingSystemParameterDto>>> GetSystemParametersAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.PricingSystemParameters
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .OrderBy(p => p.ParameterKey)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(p => new PricingSystemParameterDto(
                p.Id,
                p.ParameterKey,
                p.ParameterDescription,
                p.NumericValue,
                p.TextValue,
                p.UnitOfMeasure,
                p.IsActive
            )).ToList();

            return Result<List<PricingSystemParameterDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar parámetros del sistema de pricing para empresa {CompanyId}", companyId);
            return Result<List<PricingSystemParameterDto>>.Failure("Error al consultar parámetros.");
        }
    }

    public async Task<Result<bool>> SendQuoteEmailAsync(int companyId, SendQuoteEmailRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var quote = await _dbContext.FreightPricingQuotes
                .FirstOrDefaultAsync(q => q.CompanyId == companyId && q.Id == request.FreightPricingQuoteId && !q.IsDeleted, cancellationToken);

            if (quote == null)
                return Result<bool>.Failure("Cotización no encontrada.");

            var log = new FreightQuoteNotificationLog
            {
                CompanyId = companyId,
                FreightPricingQuoteId = request.FreightPricingQuoteId,
                RecipientEmail = request.RecipientEmail,
                Subject = request.Subject,
                SentAtUtc = DateTime.UtcNow,
                DeliveryStatus = "ENVIADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            quote.Status = "ENVIADA_CLIENTE";
            quote.UpdatedAtUtc = DateTime.UtcNow;

            _dbContext.FreightQuoteNotificationLogs.Add(log);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar envío de cotización {QuoteId} a {Email}", request.FreightPricingQuoteId, request.RecipientEmail);
            return Result<bool>.Failure("Error al enviar cotización.");
        }
    }
}
