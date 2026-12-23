using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorte31Service : ICartaPorte31Service
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<CartaPorte31Service> _logger;
    private readonly IValidator<CreateCartaPorteComprobanteDto> _createValidator;
    private readonly IValidator<UpdateCartaPorteStatusDto> _updateStatusValidator;
    private readonly IValidator<AddCartaPorteLocationDto> _addLocationValidator;
    private readonly IValidator<AddCartaPorteStretchDto> _addStretchValidator;
    private readonly IValidator<AddCartaPorteGoodItemDto> _addGoodItemValidator;
    private readonly IValidator<StampCartaPorte31Dto> _stampValidator;
    private readonly IValidator<CancelCartaPorte31Dto> _cancelValidator;
    private readonly IValidator<ReorderCartaPorteStretchesDto> _reorderValidator;

    public CartaPorte31Service(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<CartaPorte31Service> logger,
        IValidator<CreateCartaPorteComprobanteDto> createValidator,
        IValidator<UpdateCartaPorteStatusDto> updateStatusValidator,
        IValidator<AddCartaPorteLocationDto> addLocationValidator,
        IValidator<AddCartaPorteStretchDto> addStretchValidator,
        IValidator<AddCartaPorteGoodItemDto> addGoodItemValidator,
        IValidator<StampCartaPorte31Dto> stampValidator,
        IValidator<CancelCartaPorte31Dto> cancelValidator,
        IValidator<ReorderCartaPorteStretchesDto> reorderValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
        _createValidator = createValidator;
        _updateStatusValidator = updateStatusValidator;
        _addLocationValidator = addLocationValidator;
        _addStretchValidator = addStretchValidator;
        _addGoodItemValidator = addGoodItemValidator;
        _stampValidator = stampValidator;
        _cancelValidator = cancelValidator;
        _reorderValidator = reorderValidator;
    }

    public async Task<Result<CartaPorteSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var comprobantes = await _dbContext.CartaPorteComprobantes
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .ToListAsync(ct);

        var total = comprobantes.Count;
        var borrador = comprobantes.Count(c => c.Status == CartaPorte31Status.Borrador);
        var validado = comprobantes.Count(c => c.Status == CartaPorte31Status.ValidadoListoTimbrar);
        var timbrado = comprobantes.Count(c => c.Status == CartaPorte31Status.TimbradoSat);
        var error = comprobantes.Count(c => c.Status == CartaPorte31Status.ErrorTimbrado);
        var cancelado = comprobantes.Count(c => c.Status == CartaPorte31Status.Cancelado);

        var totalDistancia = comprobantes.Sum(c => c.TotalDistanceKm);
        var totalMonto = comprobantes.Where(c => c.Status == CartaPorte31Status.TimbradoSat).Sum(c => c.TotalAmount);

        return Result<CartaPorteSummaryDto>.Success(new CartaPorteSummaryDto(
            total,
            borrador,
            validado,
            timbrado,
            error,
            cancelado,
            totalDistancia,
            totalMonto
        ));
    }

    public async Task<Result<List<CartaPorte31ComprobanteDto>>> GetComprobantesAsync(int companyId, string? filter = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations.Where(l => !l.IsDeleted))
            .Include(c => c.HighwayStretches.Where(s => !s.IsDeleted))
            .Include(c => c.Goods.Where(g => !g.IsDeleted))
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(c =>
                c.Folio.ToLower().Contains(term) ||
                c.CustomerLegalName.ToLower().Contains(term) ||
                c.CustomerRfc.ToLower().Contains(term) ||
                c.OriginLocationName.ToLower().Contains(term) ||
                c.DestinationLocationName.ToLower().Contains(term) ||
                c.TractorUnitCode.ToLower().Contains(term) ||
                c.DriverFullName.ToLower().Contains(term) ||
                (c.PacUuid != null && c.PacUuid.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "Todos")
        {
            if (Enum.TryParse<CartaPorte31Status>(status, true, out var st))
            {
                query = query.Where(c => c.Status == st);
            }
        }

        var list = await query.OrderByDescending(c => c.CreatedAtUtc).ToListAsync(ct);
        var dtos = list.Select(MapToDto).ToList();
        return Result<List<CartaPorte31ComprobanteDto>>.Success(dtos);
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> GetComprobanteByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations.Where(l => !l.IsDeleted))
            .Include(c => c.HighwayStretches.Where(s => !s.IsDeleted))
            .Include(c => c.Goods.Where(g => !g.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

        if (entity == null)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante Carta Porte no fue encontrado.");

        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> CreateComprobanteAsync(CreateCartaPorteComprobanteDto dto, CancellationToken ct = default)
    {
        var val = await _createValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorte31ComprobanteDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ICartaPorte31Policy>(dto.CompanyId);

        if (policy.RequiresEnvironmentalInsurance(false) && string.IsNullOrWhiteSpace(dto.EnvironmentalPolicyNumber))
        {
            return Result<CartaPorte31ComprobanteDto>.Failure("La política de la empresa exige registrar póliza de seguro de medio ambiente.");
        }

        if (policy.RequiresCargoInsurance(dto.Subtotal) && string.IsNullOrWhiteSpace(dto.CargoPolicyNumber))
        {
            return Result<CartaPorte31ComprobanteDto>.Failure("La política de la empresa exige registrar póliza de seguro de carga para este importe.");
        }

        var year = DateTime.UtcNow.Year;
        var count = await _dbContext.CartaPorteComprobantes.CountAsync(c => c.CompanyId == dto.CompanyId, ct) + 1;
        var folio = $"CP-{year}-{count:D5}";

        var vatAmount = dto.TipoComprobante == "I" ? Math.Round(dto.Subtotal * 0.16m, 2) : 0m;
        var vatRetentionAmount = dto.TipoComprobante == "I" ? Math.Round(dto.Subtotal * 0.04m, 2) : 0m;
        var totalAmount = dto.TipoComprobante == "I" ? Math.Round(dto.Subtotal + vatAmount - vatRetentionAmount, 2) : 0m;

        var entity = new CartaPorte31Comprobante
        {
            CompanyId = dto.CompanyId,
            Folio = folio,
            Serie = "CP",
            Version = "3.1",
            IdCCP = Guid.NewGuid(),
            TipoComprobante = dto.TipoComprobante,
            AssignmentOrderId = dto.AssignmentOrderId,
            AssignmentOrderFolio = dto.AssignmentOrderFolio ?? string.Empty,
            CustomerId = dto.CustomerId,
            CustomerRfc = dto.CustomerRfc.Trim().ToUpperInvariant(),
            CustomerLegalName = dto.CustomerLegalName.Trim(),
            OriginLocationCode = dto.OriginLocationCode,
            OriginLocationName = dto.OriginLocationName.Trim(),
            DestinationLocationCode = dto.DestinationLocationCode,
            DestinationLocationName = dto.DestinationLocationName.Trim(),
            TotalDistanceKm = dto.TotalDistanceKm,
            TotalWeightKg = dto.TotalWeightKg,
            TotalGrossVehicleWeightKg = dto.TotalGrossVehicleWeightKg,
            IsInternationalTransport = dto.IsInternationalTransport,
            CustomsRegimeSat = dto.CustomsRegimeSat,
            HasReverseLogistics = dto.HasReverseLogistics,
            TractorUnitId = dto.TractorUnitId,
            TractorUnitCode = dto.TractorUnitCode.Trim(),
            TractorLicensePlate = dto.TractorLicensePlate.Trim().ToUpperInvariant(),
            SctPermitNumber = dto.SctPermitNumber.Trim(),
            SctPermitType = dto.SctPermitType,
            VehicleConfigurationSat = dto.VehicleConfigurationSat,
            Trailer1Id = dto.Trailer1Id,
            Trailer1Code = dto.Trailer1Code,
            Trailer1LicensePlate = dto.Trailer1LicensePlate?.Trim().ToUpperInvariant(),
            Trailer1SubtypeSat = dto.Trailer1SubtypeSat,
            Trailer2Id = dto.Trailer2Id,
            Trailer2Code = dto.Trailer2Code,
            Trailer2LicensePlate = dto.Trailer2LicensePlate?.Trim().ToUpperInvariant(),
            Trailer2SubtypeSat = dto.Trailer2SubtypeSat,
            DriverEmployeeId = dto.DriverEmployeeId,
            DriverFullName = dto.DriverFullName.Trim(),
            DriverRfc = dto.DriverRfc.Trim().ToUpperInvariant(),
            DriverFederalLicense = dto.DriverFederalLicense.Trim(),
            CivilLiabilityInsurer = dto.CivilLiabilityInsurer.Trim(),
            CivilLiabilityPolicyNumber = dto.CivilLiabilityPolicyNumber.Trim(),
            EnvironmentalInsurer = dto.EnvironmentalInsurer?.Trim(),
            EnvironmentalPolicyNumber = dto.EnvironmentalPolicyNumber?.Trim(),
            CargoInsurer = dto.CargoInsurer?.Trim(),
            CargoPolicyNumber = dto.CargoPolicyNumber?.Trim(),
            Subtotal = dto.Subtotal,
            VatPercentage = dto.TipoComprobante == "I" ? 16.0m : 0m,
            VatAmount = vatAmount,
            VatRetentionPercentage = dto.TipoComprobante == "I" ? 4.0m : 0m,
            VatRetentionAmount = vatRetentionAmount,
            TotalAmount = totalAmount,
            Currency = dto.Currency ?? "MXN",
            Status = CartaPorte31Status.Borrador,
            Notes = dto.Notes,
            CreatedBy = dto.CreatedByUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CartaPorteComprobantes.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Comprobante Carta Porte 3.1 {Folio} creado exitosamente con IdCCP {IdCCP}.", entity.Folio, entity.IdCCP);
        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CartaPorte31ComprobanteDto>> UpdateStatusAsync(UpdateCartaPorteStatusDto dto, CancellationToken ct = default)
    {
        var val = await _updateStatusValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorte31ComprobanteDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var entity = await _dbContext.CartaPorteComprobantes
            .Include(c => c.Locations)
            .Include(c => c.HighwayStretches)
            .Include(c => c.Goods)
            .FirstOrDefaultAsync(c => c.Id == dto.Id && !c.IsDeleted, ct);

        if (entity == null)
            return Result<CartaPorte31ComprobanteDto>.Failure("El comprobante no existe.");

        entity.Status = dto.NewStatus;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            entity.Notes = string.IsNullOrWhiteSpace(entity.Notes) ? dto.Notes : $"{entity.Notes} | {dto.Notes}";
        }
        entity.UpdatedBy = dto.UpdatedByUser;
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CartaPorte31ComprobanteDto>.Success(MapToDto(entity));
    }
}
