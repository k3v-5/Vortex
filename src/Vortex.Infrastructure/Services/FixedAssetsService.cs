using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.FixedAssets.Dtos;
using Vortex.Application.Features.FixedAssets.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetsService : IFixedAssetsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateOrUpdateAssetPayload> _assetValidator;
    private readonly IValidator<CreateAssetCategoryPayload> _categoryValidator;
    private readonly IValidator<IngestTelemetryPositionPayload> _telemetryValidator;
    private readonly IValidator<RegisterAssetInvoicePayload> _invoiceValidator;
    private readonly IValidator<CalculateAssetDepreciationPayload> _depreciationValidator;
    private readonly ILogger<FixedAssetsService> _logger;

    public FixedAssetsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateOrUpdateAssetPayload> assetValidator,
        IValidator<CreateAssetCategoryPayload> categoryValidator,
        IValidator<IngestTelemetryPositionPayload> telemetryValidator,
        IValidator<RegisterAssetInvoicePayload> invoiceValidator,
        IValidator<CalculateAssetDepreciationPayload> depreciationValidator,
        ILogger<FixedAssetsService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _assetValidator = assetValidator;
        _categoryValidator = categoryValidator;
        _telemetryValidator = telemetryValidator;
        _invoiceValidator = invoiceValidator;
        _depreciationValidator = depreciationValidator;
        _logger = logger;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId <= 0 ? 1 : _tenantContext.CurrentCompanyId;
    private string GetCurrentUser() => string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser;

    public async Task<Result<CapitalizableAssetDto>> CreateOrUpdateAssetAsync(
        int? id,
        CreateOrUpdateAssetPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _assetValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<CapitalizableAssetDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var category = await _dbContext.FixedAssetCategories
                .FirstOrDefaultAsync(c => c.Id == payload.CategoryId && c.CompanyId == companyId, cancellationToken);
            if (category == null)
                return Result<CapitalizableAssetDto>.Failure("La categoría de activo especificada no existe.");

            CapitalizableAsset? asset;
            if (id.HasValue && id.Value > 0)
            {
                asset = await _dbContext.CapitalizableAssets
                    .FirstOrDefaultAsync(a => a.Id == id.Value && a.CompanyId == companyId, cancellationToken);
                if (asset == null)
                    return Result<CapitalizableAssetDto>.Failure("El activo especificado no existe.");

                asset.CategoryId = payload.CategoryId;
                asset.AssetCode = payload.AssetCode.Trim().ToUpperInvariant();
                asset.EconomicNumber = payload.EconomicNumber.Trim().ToUpperInvariant();
                asset.SerialVinNumber = payload.SerialVinNumber.Trim().ToUpperInvariant();
                asset.LicensePlates = payload.LicensePlates.Trim().ToUpperInvariant();
                asset.Brand = payload.Brand.Trim();
                asset.Model = payload.Model.Trim();
                asset.ModelYear = payload.ModelYear;
                asset.Capacity = payload.Capacity.Trim();
                asset.Description = payload.Description.Trim();
                asset.AcquisitionDate = payload.AcquisitionDate;
                asset.AcquisitionCost = payload.AcquisitionCost;
                asset.Currency = payload.Currency.Trim().ToUpperInvariant();
                asset.ExchangeRate = payload.ExchangeRate <= 0 ? 1.0m : payload.ExchangeRate;
                asset.SalvageValue = payload.SalvageValue;
                asset.Status = (AssetOperationalStatus)payload.Status;
                asset.CurrentLocationOrHub = payload.CurrentLocationOrHub.Trim();
                asset.IsMotorized = payload.IsMotorized;
                asset.HasTelematicsGps = payload.HasTelematicsGps;
                asset.UpdatedAtUtc = DateTime.UtcNow;
                asset.UpdatedBy = user;
            }
            else
            {
                asset = new CapitalizableAsset
                {
                    CompanyId = companyId,
                    CategoryId = payload.CategoryId,
                    AssetCode = payload.AssetCode.Trim().ToUpperInvariant(),
                    EconomicNumber = payload.EconomicNumber.Trim().ToUpperInvariant(),
                    SerialVinNumber = payload.SerialVinNumber.Trim().ToUpperInvariant(),
                    LicensePlates = payload.LicensePlates.Trim().ToUpperInvariant(),
                    Brand = payload.Brand.Trim(),
                    Model = payload.Model.Trim(),
                    ModelYear = payload.ModelYear,
                    Capacity = payload.Capacity.Trim(),
                    Description = payload.Description.Trim(),
                    AcquisitionDate = payload.AcquisitionDate,
                    AcquisitionCost = payload.AcquisitionCost,
                    Currency = payload.Currency.Trim().ToUpperInvariant(),
                    ExchangeRate = payload.ExchangeRate <= 0 ? 1.0m : payload.ExchangeRate,
                    SalvageValue = payload.SalvageValue,
                    Status = (AssetOperationalStatus)payload.Status,
                    CurrentLocationOrHub = payload.CurrentLocationOrHub.Trim(),
                    IsMotorized = payload.IsMotorized,
                    HasTelematicsGps = payload.HasTelematicsGps,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.CapitalizableAssets.Add(asset);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CapitalizableAssetDto(
                asset.Id,
                asset.CompanyId,
                asset.CategoryId,
                category.Name,
                asset.AssetCode,
                asset.EconomicNumber,
                asset.SerialVinNumber,
                asset.LicensePlates,
                asset.Brand,
                asset.Model,
                asset.ModelYear,
                asset.Capacity,
                asset.Description,
                asset.AcquisitionDate,
                asset.AcquisitionCost,
                asset.Currency,
                asset.ExchangeRate,
                asset.SalvageValue,
                asset.Status.ToString(),
                asset.CurrentLocationOrHub,
                asset.IsMotorized,
                asset.HasTelematicsGps,
                asset.CreatedAtUtc
            );

            return Result<CapitalizableAssetDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear o actualizar activo capitalizable.");
            return Result<CapitalizableAssetDto>.Failure($"Error al persistir activo: {ex.Message}");
        }
    }

    public async Task<Result<FixedAssetCategoryDto>> CreateCategoryAsync(
        CreateAssetCategoryPayload payload,
        CancellationToken cancellationToken = default)
    {
        var validation = await _categoryValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
            return Result<FixedAssetCategoryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            int companyId = GetCurrentCompanyId();
            string user = GetCurrentUser();

            var category = new FixedAssetCategory
            {
                CompanyId = companyId,
                Code = payload.Code.Trim().ToUpperInvariant(),
                Name = payload.Name.Trim(),
                Description = payload.Description.Trim(),
                AnnualDepreciationRatePercent = payload.AnnualDepreciationRatePercent,
                AccountingTemplateCode = payload.AccountingTemplateCode.Trim().ToUpperInvariant(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.FixedAssetCategories.Add(category);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new FixedAssetCategoryDto(
                category.Id,
                category.CompanyId,
                category.Code,
                category.Name,
                category.Description,
                category.AnnualDepreciationRatePercent,
                category.AccountingTemplateCode,
                category.IsActive
            );

            return Result<FixedAssetCategoryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear categoría de activo.");
            return Result<FixedAssetCategoryDto>.Failure($"Error al crear categoría: {ex.Message}");
        }
    }

    public async Task<List<CapitalizableAssetDto>> GetAssetsAsync(
        int? categoryId = null,
        int? status = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            var query = _dbContext.CapitalizableAssets
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId);

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(a => a.CategoryId == categoryId.Value);

            if (status.HasValue)
            {
                var s = (AssetOperationalStatus)status.Value;
                query = query.Where(a => a.Status == s);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToUpperInvariant();
                query = query.Where(a => a.EconomicNumber.Contains(term) || a.AssetCode.Contains(term) || a.SerialVinNumber.Contains(term) || a.Brand.Contains(term));
            }

            var list = await query
                .OrderBy(a => a.EconomicNumber)
                .ToListAsync(cancellationToken);

            var categories = await _dbContext.FixedAssetCategories
                .Where(c => c.CompanyId == companyId)
                .ToDictionaryAsync(c => c.Id, c => c.Name, cancellationToken);

            return list.Select(a => new CapitalizableAssetDto(
                a.Id,
                a.CompanyId,
                a.CategoryId,
                categories.TryGetValue(a.CategoryId, out var cName) ? cName : "General",
                a.AssetCode,
                a.EconomicNumber,
                a.SerialVinNumber,
                a.LicensePlates,
                a.Brand,
                a.Model,
                a.ModelYear,
                a.Capacity,
                a.Description,
                a.AcquisitionDate,
                a.AcquisitionCost,
                a.Currency,
                a.ExchangeRate,
                a.SalvageValue,
                a.Status.ToString(),
                a.CurrentLocationOrHub,
                a.IsMotorized,
                a.HasTelematicsGps,
                a.CreatedAtUtc
            )).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar activos.");
            return new List<CapitalizableAssetDto>();
        }
    }

    public async Task<List<FixedAssetCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();
            return await _dbContext.FixedAssetCategories
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && c.IsActive)
                .OrderBy(c => c.Code)
                .Select(c => new FixedAssetCategoryDto(
                    c.Id,
                    c.CompanyId,
                    c.Code,
                    c.Name,
                    c.Description,
                    c.AnnualDepreciationRatePercent,
                    c.AccountingTemplateCode,
                    c.IsActive
                ))
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar categorías de activos.");
            return new List<FixedAssetCategoryDto>();
        }
    }

    public async Task<FixedAssetsSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            int companyId = GetCurrentCompanyId();

            int totalAssets = await _dbContext.CapitalizableAssets.CountAsync(a => a.CompanyId == companyId, cancellationToken);
            int activeMotorized = await _dbContext.CapitalizableAssets.CountAsync(a => a.CompanyId == companyId && a.IsMotorized && a.Status == AssetOperationalStatus.ACTIVO, cancellationToken);
            int activeTrailers = await _dbContext.CapitalizableAssets.CountAsync(a => a.CompanyId == companyId && !a.IsMotorized && a.Status == AssetOperationalStatus.ACTIVO, cancellationToken);
            int inMaintenance = await _dbContext.CapitalizableAssets.CountAsync(a => a.CompanyId == companyId && a.Status == AssetOperationalStatus.EN_MANTENIMIENTO, cancellationToken);
            int telematicsGps = await _dbContext.CapitalizableAssets.CountAsync(a => a.CompanyId == companyId && a.HasTelematicsGps, cancellationToken);

            decimal totalCapitalized = await _dbContext.CapitalizableAssets
                .Where(a => a.CompanyId == companyId)
                .SumAsync(a => a.AcquisitionCost * a.ExchangeRate, cancellationToken);

            decimal totalDepreciation = await _dbContext.AssetDepreciationPeriods
                .Where(d => d.CompanyId == companyId)
                .SumAsync(d => d.PeriodDepreciationAmount, cancellationToken);

            int activeInvoices = await _dbContext.AssetBillingInvoices.CountAsync(i => i.CompanyId == companyId && !i.IsCancelled, cancellationToken);

            return new FixedAssetsSummaryDto(
                totalAssets,
                activeMotorized,
                activeTrailers,
                inMaintenance,
                telematicsGps,
                totalCapitalized,
                totalDepreciation,
                activeInvoices
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular resumen de activos fijos.");
            return new FixedAssetsSummaryDto(0, 0, 0, 0, 0, 0, 0, 0);
        }
    }
}
