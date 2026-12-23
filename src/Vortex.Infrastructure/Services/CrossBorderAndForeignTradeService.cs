using Vortex.Application.Features.CrossBorderAndForeignTrade.DTOs;
using Vortex.Application.Features.CrossBorderAndForeignTrade.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CrossBorderAndForeignTradeService : ICrossBorderAndForeignTradeService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<CrossBorderAndForeignTradeService> _logger;
    private readonly IConfiguration? _configuration;

    public CrossBorderAndForeignTradeService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<CrossBorderAndForeignTradeService> logger,
        IConfiguration? configuration = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
        _configuration = configuration;
    }

    private bool IsDemoDataEnabled =>
        _configuration is null ||
        (bool.TryParse(_configuration["Seed:DemoData"], out var enabled) && enabled);

    public async Task<Result<CrossBorderForeignTradeKpiDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            int totalPedimentos = await _dbContext.ForeignTradeCustomsDeclarations
                .CountAsync(c => c.CompanyId == companyId && (c.Status == "VALIDATED" || c.Status == "PAID" || c.Status == "CLEARED"), ct);

            decimal totalPedimentosUsd = await _dbContext.ForeignTradeCustomsDeclarations
                .Where(c => c.CompanyId == companyId)
                .SumAsync(c => (decimal?)c.TotalUsdValue, ct) ?? 0m;

            int activeFractions = await _dbContext.CrossBorderTariffClassificationItems
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVE", ct);

            int stampedInvoices = await _dbContext.ForeignTradeCommercialInvoices
                .CountAsync(c => c.CompanyId == companyId && c.SatStampStatus == "TIMBRADO_OK", ct);

            decimal totalReceivablesUsd = await _dbContext.CrossBorderReceivableAccounts
                .Where(c => c.CompanyId == companyId && c.Status != "PAID")
                .SumAsync(c => (decimal?)c.BalanceDueUsd, ct) ?? 0m;

            int pendingInterchanges = await _dbContext.CrossBorderCarrierInterchanges
                .CountAsync(c => c.CompanyId == companyId && c.Status == "OPEN", ct);

            int activeAgencies = await _dbContext.CustomsBrokerAgencyRecords
                .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVE", ct);

            decimal currentRate = 19.8540m;

            var kpis = new CrossBorderForeignTradeKpiDto(
                TotalPedimentosValidated: totalPedimentos,
                TotalPedimentosValueUsd: totalPedimentosUsd,
                ActiveTariffFractionsCount: activeFractions,
                StampedInvoicesCount: stampedInvoices,
                TotalReceivablesBalanceUsd: totalReceivablesUsd,
                PendingInterchangesCount: pendingInterchanges,
                CurrentUsdExchangeRate: currentRate,
                ActiveCustomsAgenciesCount: activeAgencies
            );

            return Result<CrossBorderForeignTradeKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de comercio exterior para empresa {CompanyId}", companyId);
            return Result<CrossBorderForeignTradeKpiDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    public async Task<Result<ForeignTradeCustomsDeclarationDto>> CreateCustomsDeclarationAsync(CreateCustomsDeclarationRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(request.CompanyId);
            var validation = policy.ValidateCustomsDeclarationNumber(request.DeclarationNumber, request.CustomsOfficeCode, request.CustomsBrokerPatent, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<ForeignTradeCustomsDeclarationDto>.Failure(validation.Reason);
            }

            var rateValidation = policy.ValidateExchangeRate(request.ExchangeRate, "USD", request.CompanyId);
            if (!rateValidation.IsValid)
            {
                return Result<ForeignTradeCustomsDeclarationDto>.Failure(rateValidation.Reason);
            }

            var entity = new ForeignTradeCustomsDeclaration
            {
                CompanyId = request.CompanyId,
                DeclarationNumber = request.DeclarationNumber.Trim(),
                CustomsOfficeCode = request.CustomsOfficeCode.Trim(),
                CustomsBrokerPatent = request.CustomsBrokerPatent.Trim(),
                OperationType = request.OperationType.Trim().ToUpperInvariant(),
                CustomsRegimeCode = request.CustomsRegimeCode.Trim().ToUpperInvariant(),
                ValidationDateUtc = DateTime.UtcNow,
                ExchangeRate = request.ExchangeRate,
                TotalCustomsValueMxn = request.TotalCustomsValueMxn,
                TotalUsdValue = request.TotalUsdValue,
                TotalDutiableValueMxn = request.TotalDutiableValueMxn,
                TotalVatMxn = request.TotalVatMxn,
                Status = "VALIDATED",
                Remarks = request.Remarks?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _dbContext.ForeignTradeCustomsDeclarations.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ForeignTradeCustomsDeclarationDto>.Success(MapDeclarationToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear pedimento aduanal");
            return Result<ForeignTradeCustomsDeclarationDto>.Failure($"Error al crear pedimento: {ex.Message}");
        }
    }

    public async Task<Result<ForeignTradeCustomsDeclarationDto>> UpdateCustomsDeclarationStatusAsync(UpdateCustomsDeclarationStatusRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ForeignTradeCustomsDeclarations
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId, ct);

            if (entity == null)
            {
                return Result<ForeignTradeCustomsDeclarationDto>.Failure("No se encontró el pedimento especificado.");
            }

            entity.Status = request.NewStatus.Trim().ToUpperInvariant();
            if (request.PaymentDateUtc.HasValue)
            {
                entity.PaymentDateUtc = request.PaymentDateUtc.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.RectificationNumber))
            {
                entity.RectificationDeclarationNumber = request.RectificationNumber.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.Remarks))
            {
                entity.Remarks = request.Remarks.Trim();
            }

            entity.UpdatedAtUtc = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(ct);

            return Result<ForeignTradeCustomsDeclarationDto>.Success(MapDeclarationToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estatus de pedimento");
            return Result<ForeignTradeCustomsDeclarationDto>.Failure($"Error al actualizar pedimento: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<ForeignTradeCustomsDeclarationDto>>> GetCustomsDeclarationsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.ForeignTradeCustomsDeclarations
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.DeclarationNumber.ToLower().Contains(term)
                    || c.CustomsOfficeCode.ToLower().Contains(term)
                    || c.CustomsBrokerPatent.ToLower().Contains(term)
                    || c.Status.ToLower().Contains(term));
            }

            var list = await query.OrderByDescending(c => c.ValidationDateUtc).ToListAsync(ct);
            return Result<IReadOnlyList<ForeignTradeCustomsDeclarationDto>>.Success(list.Select(MapDeclarationToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pedimentos aduanales");
            return Result<IReadOnlyList<ForeignTradeCustomsDeclarationDto>>.Failure($"Error al consultar pedimentos: {ex.Message}");
        }
    }

    public async Task<Result<ForeignTradeCustomsDeclarationDto>> GetCustomsDeclarationByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.ForeignTradeCustomsDeclarations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

            if (entity == null)
            {
                return Result<ForeignTradeCustomsDeclarationDto>.Failure("Pedimento aduanal no encontrado.");
            }

            return Result<ForeignTradeCustomsDeclarationDto>.Success(MapDeclarationToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pedimento por ID");
            return Result<ForeignTradeCustomsDeclarationDto>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<CrossBorderTariffClassificationItemDto>> CreateTariffClassificationAsync(CreateTariffClassificationRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ICrossBorderAndForeignTradePolicy>(request.CompanyId);
            var validation = policy.ValidateTariffFraction(request.TariffFractionCode, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<CrossBorderTariffClassificationItemDto>.Failure(validation.Reason);
            }

            var entity = new CrossBorderTariffClassificationItem
            {
                CompanyId = request.CompanyId,
                TariffFractionCode = request.TariffFractionCode.Trim(),
                NicoCode = string.IsNullOrWhiteSpace(request.NicoCode) ? "00" : request.NicoCode.Trim(),
                SatProductServiceCode = request.SatProductServiceCode.Trim(),
                SatUnitCode = request.SatUnitCode.Trim(),
                CommercialDescription = request.CommercialDescription.Trim(),
                ImportDutyPercent = request.ImportDutyPercent,
                ExportDutyPercent = request.ExportDutyPercent,
                IsRegulated = request.IsRegulated,
                EffectiveFromDate = DateTime.UtcNow,
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "System"
            };

            _dbContext.CrossBorderTariffClassificationItems.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CrossBorderTariffClassificationItemDto>.Success(MapTariffToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar fracción arancelaria");
            return Result<CrossBorderTariffClassificationItemDto>.Failure($"Error al registrar fracción: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CrossBorderTariffClassificationItemDto>>> GetTariffClassificationsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        try
        {
            await EnsureSeededDemoDataAsync(companyId, ct);

            var query = _dbContext.CrossBorderTariffClassificationItems
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(filter))
            {
                string term = filter.Trim().ToLowerInvariant();
                query = query.Where(c => c.TariffFractionCode.ToLower().Contains(term)
                    || c.SatProductServiceCode.ToLower().Contains(term)
                    || c.CommercialDescription.ToLower().Contains(term));
            }

            var list = await query.OrderBy(c => c.TariffFractionCode).ToListAsync(ct);
            return Result<IReadOnlyList<CrossBorderTariffClassificationItemDto>>.Success(list.Select(MapTariffToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar fracciones arancelarias");
            return Result<IReadOnlyList<CrossBorderTariffClassificationItemDto>>.Failure($"Error: {ex.Message}");
        }
    }

    private static ForeignTradeCustomsDeclarationDto MapDeclarationToDto(ForeignTradeCustomsDeclaration e) => new(
        e.Id, e.CompanyId, e.DeclarationNumber, e.CustomsOfficeCode, e.CustomsBrokerPatent,
        e.OperationType, e.CustomsRegimeCode, e.ValidationDateUtc, e.PaymentDateUtc,
        e.ExchangeRate, e.TotalCustomsValueMxn, e.TotalUsdValue, e.TotalDutiableValueMxn,
        e.TotalVatMxn, e.Status, e.RectificationDeclarationNumber, e.Remarks, e.CreatedAtUtc
    );

    private static CrossBorderTariffClassificationItemDto MapTariffToDto(CrossBorderTariffClassificationItem e) => new(
        e.Id, e.CompanyId, e.TariffFractionCode, e.NicoCode, e.SatProductServiceCode,
        e.SatUnitCode, e.CommercialDescription, e.ImportDutyPercent, e.ExportDutyPercent,
        e.IsRegulated, e.EffectiveFromDate, e.EffectiveToDate, e.Status, e.CreatedAtUtc
    );
}
