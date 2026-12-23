using System.Security.Cryptography;
using System.Text;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class LegalDebtCollectionService
{
    public async Task<PagedResult<CommercialLitigationCaseDto>> GetLitigationCasesAsync(
        int companyId, int pageNumber, int pageSize, string? searchTerm = null, string? stage = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialLitigationCases
                .AsNoTracking()
                .Include(c => c.Invoices)
                .Include(c => c.EmbargoAssets)
                .Include(c => c.RestructuredAgreements)
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(c => c.CaseFolio.ToLower().Contains(term) ||
                                         c.CustomerName.ToLower().Contains(term) ||
                                         c.CustomerRfc.ToLower().Contains(term) ||
                                         c.DocketNumber.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(stage))
            {
                query = query.Where(c => c.LitigationStage == stage);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(c => c.FilingDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CommercialLitigationCaseDto(
                    c.Id,
                    c.CompanyId,
                    c.CaseFolio,
                    c.CustomerId,
                    c.CustomerName,
                    c.CustomerRfc,
                    c.LawFirmOrAttorneyName,
                    c.CourtJurisdiction,
                    c.DocketNumber,
                    c.TotalDebtClaimedMxn,
                    c.InterestRateMoratoriaMonthlyPercentage,
                    c.AccumulatedMoratoriumInterestMxn,
                    c.LitigationStage,
                    c.FilingDateUtc,
                    c.LastActionDateUtc,
                    c.ClosedDateUtc,
                    c.LegalStrategyNotes,
                    c.DigitalSignatureSha256,
                    c.Status,
                    c.Invoices.Count,
                    c.EmbargoAssets.Count,
                    c.RestructuredAgreements.Count
                ))
                .ToListAsync(cancellationToken);

            return new PagedResult<CommercialLitigationCaseDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar expedientes de litigio mercantil para la empresa {CompanyId}", companyId);
            return new PagedResult<CommercialLitigationCaseDto>(new List<CommercialLitigationCaseDto>(), 0, pageNumber, pageSize);
        }
    }

    public async Task<Result<CommercialLitigationCaseDto>> GetLitigationCaseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.CommercialLitigationCases
                .AsNoTracking()
                .Include(c => c.Invoices)
                .Include(c => c.EmbargoAssets)
                .Include(c => c.RestructuredAgreements)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<CommercialLitigationCaseDto>.Failure($"Expediente judicial con ID {id} no encontrado.");

            var dto = new CommercialLitigationCaseDto(
                entity.Id,
                entity.CompanyId,
                entity.CaseFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.LawFirmOrAttorneyName,
                entity.CourtJurisdiction,
                entity.DocketNumber,
                entity.TotalDebtClaimedMxn,
                entity.InterestRateMoratoriaMonthlyPercentage,
                entity.AccumulatedMoratoriumInterestMxn,
                entity.LitigationStage,
                entity.FilingDateUtc,
                entity.LastActionDateUtc,
                entity.ClosedDateUtc,
                entity.LegalStrategyNotes,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Invoices.Count,
                entity.EmbargoAssets.Count,
                entity.RestructuredAgreements.Count
            );

            return Result<CommercialLitigationCaseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar expediente judicial ID {Id}", id);
            return Result<CommercialLitigationCaseDto>.Failure($"Error al consultar expediente judicial: {ex.Message}");
        }
    }

    public async Task<Result<CommercialLitigationCaseDto>> CreateLitigationCaseAsync(
        int companyId, CreateLitigationCaseRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ILegalDebtCollectionPolicy>(companyId);

            var count = await _dbContext.CommercialLitigationCases.CountAsync(c => c.CompanyId == companyId, cancellationToken);
            var caseFolio = $"DEM-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

            var initialInterest = policy.CalculateMoratoriumInterest(request.TotalDebtClaimedMxn, policy.OverdueDaysToLegalThreshold);

            var rawHash = $"{policy.CryptoSealPrefix}|CASE:{caseFolio}|CLI:{request.CustomerId}|DEBT:{request.TotalDebtClaimedMxn:F2}|DOC:{request.DocketNumber}|DATE:{request.FilingDateUtc:yyyyMMdd}";
            var digitalSignature = ComputeSha256(rawHash);

            var entity = new CommercialLitigationCase
            {
                CompanyId = companyId,
                CaseFolio = caseFolio,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName.Trim(),
                CustomerRfc = request.CustomerRfc.Trim().ToUpperInvariant(),
                LawFirmOrAttorneyName = request.LawFirmOrAttorneyName?.Trim() ?? string.Empty,
                CourtJurisdiction = request.CourtJurisdiction.Trim(),
                DocketNumber = request.DocketNumber.Trim(),
                TotalDebtClaimedMxn = request.TotalDebtClaimedMxn,
                InterestRateMoratoriaMonthlyPercentage = request.InterestRateMoratoriaMonthlyPercentage > 0 
                    ? request.InterestRateMoratoriaMonthlyPercentage 
                    : policy.DefaultMonthlyMoratoriumInterestRate,
                AccumulatedMoratoriumInterestMxn = initialInterest,
                LitigationStage = "FiledInCourt",
                FilingDateUtc = request.FilingDateUtc,
                LastActionDateUtc = request.FilingDateUtc,
                LegalStrategyNotes = request.LegalStrategyNotes?.Trim() ?? string.Empty,
                DigitalSignatureSha256 = digitalSignature,
                Status = "ACTIVE",
                CreatedBy = "LEGAL_OFFICER"
            };

            if (request.InvoicesToAttach != null && request.InvoicesToAttach.Count > 0)
            {
                foreach (var inv in request.InvoicesToAttach)
                {
                    entity.Invoices.Add(new LitigationInvoiceAttachment
                    {
                        InvoiceId = inv.InvoiceId,
                        InvoiceSeries = inv.InvoiceSeries,
                        InvoiceFolio = inv.InvoiceFolio,
                        FiscalUuid = inv.FiscalUuid,
                        EmissionDateUtc = inv.EmissionDateUtc,
                        DueDateUtc = inv.DueDateUtc,
                        InvoicedAmountMxn = inv.InvoicedAmountMxn,
                        OutstandingBalanceMxn = inv.OutstandingBalanceMxn,
                        OverdueDaysCount = inv.OverdueDaysCount,
                        IsIncludedInLawsuit = true,
                        CreatedBy = "LEGAL_OFFICER"
                    });
                }
            }

            _dbContext.CommercialLitigationCases.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CommercialLitigationCaseDto(
                entity.Id,
                entity.CompanyId,
                entity.CaseFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.LawFirmOrAttorneyName,
                entity.CourtJurisdiction,
                entity.DocketNumber,
                entity.TotalDebtClaimedMxn,
                entity.InterestRateMoratoriaMonthlyPercentage,
                entity.AccumulatedMoratoriumInterestMxn,
                entity.LitigationStage,
                entity.FilingDateUtc,
                entity.LastActionDateUtc,
                entity.ClosedDateUtc,
                entity.LegalStrategyNotes,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Invoices.Count,
                0,
                0
            );

            return Result<CommercialLitigationCaseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al radicar demanda mercantil para el cliente {CustomerName}", request.CustomerName);
            return Result<CommercialLitigationCaseDto>.Failure($"Error al crear expediente de demanda mercantil: {ex.Message}");
        }
    }

    public async Task<Result<CommercialLitigationCaseDto>> UpdateLitigationStageAsync(
        int id, UpdateLitigationStageRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.CommercialLitigationCases
                .Include(c => c.Invoices)
                .Include(c => c.EmbargoAssets)
                .Include(c => c.RestructuredAgreements)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<CommercialLitigationCaseDto>.Failure($"Expediente judicial ID {id} no encontrado.");

            entity.LitigationStage = request.NewStage;
            entity.LastActionDateUtc = request.ActionDateUtc;
            entity.LegalStrategyNotes = $"{entity.LegalStrategyNotes}\n[{request.ActionDateUtc:yyyy-MM-dd}] ({request.NewStage}): {request.ActionNotes}".Trim();

            if (request.NewStage == "ClosedRecovered" || request.NewStage == "ClosedUncollectibleWriteOff")
            {
                entity.ClosedDateUtc = request.ActionDateUtc;
                entity.Status = "CLOSED";
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CommercialLitigationCaseDto(
                entity.Id,
                entity.CompanyId,
                entity.CaseFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.LawFirmOrAttorneyName,
                entity.CourtJurisdiction,
                entity.DocketNumber,
                entity.TotalDebtClaimedMxn,
                entity.InterestRateMoratoriaMonthlyPercentage,
                entity.AccumulatedMoratoriumInterestMxn,
                entity.LitigationStage,
                entity.FilingDateUtc,
                entity.LastActionDateUtc,
                entity.ClosedDateUtc,
                entity.LegalStrategyNotes,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Invoices.Count,
                entity.EmbargoAssets.Count,
                entity.RestructuredAgreements.Count
            );

            return Result<CommercialLitigationCaseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar etapa procesal del expediente {Id}", id);
            return Result<CommercialLitigationCaseDto>.Failure($"Error al actualizar etapa procesal: {ex.Message}");
        }
    }

    public async Task<Result<CommercialLitigationCaseDto>> AttachInvoicesToLitigationAsync(
        int id, List<AttachInvoiceItemDto> invoices, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.CommercialLitigationCases
                .Include(c => c.Invoices)
                .Include(c => c.EmbargoAssets)
                .Include(c => c.RestructuredAgreements)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, cancellationToken);

            if (entity == null)
                return Result<CommercialLitigationCaseDto>.Failure($"Expediente judicial ID {id} no encontrado.");

            foreach (var inv in invoices)
            {
                if (!entity.Invoices.Any(i => i.InvoiceId == inv.InvoiceId))
                {
                    entity.Invoices.Add(new LitigationInvoiceAttachment
                    {
                        InvoiceId = inv.InvoiceId,
                        InvoiceSeries = inv.InvoiceSeries,
                        InvoiceFolio = inv.InvoiceFolio,
                        FiscalUuid = inv.FiscalUuid,
                        EmissionDateUtc = inv.EmissionDateUtc,
                        DueDateUtc = inv.DueDateUtc,
                        InvoicedAmountMxn = inv.InvoicedAmountMxn,
                        OutstandingBalanceMxn = inv.OutstandingBalanceMxn,
                        OverdueDaysCount = inv.OverdueDaysCount,
                        IsIncludedInLawsuit = true,
                        CreatedBy = "LEGAL_OFFICER"
                    });
                }
            }

            entity.TotalDebtClaimedMxn = entity.Invoices.Where(i => i.IsIncludedInLawsuit).Sum(i => i.OutstandingBalanceMxn);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CommercialLitigationCaseDto(
                entity.Id,
                entity.CompanyId,
                entity.CaseFolio,
                entity.CustomerId,
                entity.CustomerName,
                entity.CustomerRfc,
                entity.LawFirmOrAttorneyName,
                entity.CourtJurisdiction,
                entity.DocketNumber,
                entity.TotalDebtClaimedMxn,
                entity.InterestRateMoratoriaMonthlyPercentage,
                entity.AccumulatedMoratoriumInterestMxn,
                entity.LitigationStage,
                entity.FilingDateUtc,
                entity.LastActionDateUtc,
                entity.ClosedDateUtc,
                entity.LegalStrategyNotes,
                entity.DigitalSignatureSha256,
                entity.Status,
                entity.Invoices.Count,
                entity.EmbargoAssets.Count,
                entity.RestructuredAgreements.Count
            );

            return Result<CommercialLitigationCaseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al vincular facturas al expediente judicial {Id}", id);
            return Result<CommercialLitigationCaseDto>.Failure($"Error al vincular facturas a la demanda: {ex.Message}");
        }
    }
}
