using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitSubTabsLegacyService
{
    public async Task<Result<IReadOnlyList<UnitTollCardDto>>> ListUnitTollCardsAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitTollCardDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitTollCardLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.UnitId == unitId && !t.IsDeleted)
            .OrderByDescending(t => t.Id)
            .Select(t => new UnitTollCardDto(t.Id, t.CompanyId, t.UnitId, t.SupplierId, t.SupplierName, t.CardNumber, t.Status, t.CreatedAtUtc, t.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitTollCardDto>>.Success(rows);
    }

    public async Task<Result<UnitTollCardDto>> SaveUnitTollCardAsync(
        SaveUnitTollCardRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitTollCardDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.UnitId <= 0)
            return Result<UnitTollCardDto>.Failure("Primero debe guardar la unidad", "VALIDATION_ERROR");
        if (request.SupplierId <= 0)
            return Result<UnitTollCardDto>.Failure("Seleccione un proveedor", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.CardNumber))
            return Result<UnitTollCardDto>.Failure("Indique la tarjeta", "VALIDATION_ERROR");

        bool unitExists = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (!unitExists)
            return Result<UnitTollCardDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var card = request.CardNumber.Trim().ToUpperInvariant();
        bool duplicateCard = await _context.UnitTollCardLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(t => t.CompanyId == request.CompanyId && !t.IsDeleted && t.Id != request.Id && t.CardNumber == card, ct);
        if (duplicateCard)
            return Result<UnitTollCardDto>.Failure("El no. de tarjeta ya esta ligada a una unidad", "CONFLICT");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        UnitTollCardLink entity;

        if (request.Id > 0)
        {
            var existing = await _context.UnitTollCardLinks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.CompanyId == request.CompanyId && t.Id == request.Id && !t.IsDeleted, ct);
            if (existing is null)
                return Result<UnitTollCardDto>.Failure("Tarjeta de peaje no encontrada.", "NOT_FOUND");
            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new UnitTollCardLink
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitTollCardLinks.Add(entity);
        }

        entity.SupplierId = request.SupplierId;
        entity.SupplierName = request.SupplierName?.Trim() ?? string.Empty;
        entity.CardNumber = card;
        await _context.SaveChangesAsync(ct);

        return Result<UnitTollCardDto>.Success(new UnitTollCardDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.SupplierId,
            entity.SupplierName, entity.CardNumber, entity.Status, entity.CreatedAtUtc, entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteUnitTollCardAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.UnitTollCardLinks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == id && !t.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Tarjeta de peaje no encontrada.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarjeta de peaje eliminada.");
    }

    public async Task<Result<IReadOnlyList<UnitAdditionalInsuranceDto>>> ListUnitAdditionalInsurancesAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitAdditionalInsuranceDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitAdditionalInsurances
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(s => s.CompanyId == companyId && s.UnitId == unitId && !s.IsDeleted)
            .OrderByDescending(s => s.Id)
            .Select(s => new UnitAdditionalInsuranceDto(
                s.Id, s.CompanyId, s.UnitId, s.InsuranceCompanyId, s.InsuranceCompanyName,
                s.PolicyNumber, s.CoverageType, s.PolicyValueAmount, s.PolicyValueLabel,
                s.Status, s.CreatedAtUtc, s.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitAdditionalInsuranceDto>>.Success(rows);
    }

    public async Task<Result<UnitAdditionalInsuranceDto>> SaveUnitAdditionalInsuranceAsync(
        SaveUnitAdditionalInsuranceRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitAdditionalInsuranceDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.UnitId <= 0)
            return Result<UnitAdditionalInsuranceDto>.Failure("Primero debe guardar la unidad", "VALIDATION_ERROR");
        if (request.InsuranceCompanyId <= 0)
            return Result<UnitAdditionalInsuranceDto>.Failure("El campo Compañía es obligatorio", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.CoverageType))
            return Result<UnitAdditionalInsuranceDto>.Failure("El campo Cobertura es obligatorio", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.PolicyNumber))
            return Result<UnitAdditionalInsuranceDto>.Failure("El campo No. de póliza es obligatorio", "VALIDATION_ERROR");
        if (request.PolicyValueAmount <= 0m)
            return Result<UnitAdditionalInsuranceDto>.Failure("El campo Valor póliza Seguro es obligatorio", "VALIDATION_ERROR");

        bool unitExists = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (!unitExists)
            return Result<UnitAdditionalInsuranceDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var entity = new UnitAdditionalInsuranceRecord
        {
            CompanyId = request.CompanyId,
            UnitId = request.UnitId,
            InsuranceCompanyId = request.InsuranceCompanyId,
            InsuranceCompanyName = request.InsuranceCompanyName?.Trim() ?? string.Empty,
            PolicyNumber = request.PolicyNumber.Trim().ToUpperInvariant(),
            CoverageType = request.CoverageType.Trim().ToUpperInvariant(),
            PolicyValueAmount = request.PolicyValueAmount,
            PolicyValueLabel = string.IsNullOrWhiteSpace(request.PolicyValueLabel)
                ? request.PolicyValueAmount.ToString("N2")
                : request.PolicyValueLabel.Trim(),
            CreatedBy = actor,
            CreatedAtUtc = now
        };
        _context.UnitAdditionalInsurances.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<UnitAdditionalInsuranceDto>.Success(new UnitAdditionalInsuranceDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.InsuranceCompanyId, entity.InsuranceCompanyName,
            entity.PolicyNumber, entity.CoverageType, entity.PolicyValueAmount, entity.PolicyValueLabel,
            entity.Status, entity.CreatedAtUtc, entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteUnitAdditionalInsuranceAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.UnitAdditionalInsurances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Seguro adicional no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Seguro adicional eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<UnitGpsDeviceDetailDto>>> ListUnitGpsDetailsAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitGpsDeviceDetailDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitGpsDeviceDetails
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(g => g.CompanyId == companyId && g.UnitId == unitId && !g.IsDeleted)
            .OrderByDescending(g => g.Id)
            .Select(g => new UnitGpsDeviceDetailDto(
                g.Id, g.CompanyId, g.UnitId, g.GpsType, g.InstallationDateUtc,
                g.ProviderCompany, g.EquipmentType, g.Network, g.DeviceId, g.SimNumber,
                g.Price, g.InvoiceNumber, g.Observations, g.Status, g.CreatedAtUtc, g.CreatedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitGpsDeviceDetailDto>>.Success(rows);
    }

    public async Task<Result<UnitGpsDeviceDetailDto>> SaveUnitGpsDeviceDetailAsync(
        SaveUnitGpsDeviceDetailRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitGpsDeviceDetailDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.UnitId <= 0)
            return Result<UnitGpsDeviceDetailDto>.Failure("Debe guardar la unidad.", "VALIDATION_ERROR");

        bool unitExists = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (!unitExists)
            return Result<UnitGpsDeviceDetailDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        UnitGpsDeviceDetailRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.UnitGpsDeviceDetails
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(g => g.CompanyId == request.CompanyId && g.Id == request.Id && !g.IsDeleted, ct);
            if (existing is null)
                return Result<UnitGpsDeviceDetailDto>.Failure("Detalle GPS no encontrado.", "NOT_FOUND");
            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new UnitGpsDeviceDetailRecord
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitGpsDeviceDetails.Add(entity);
        }

        entity.GpsType = request.GpsType.Trim();
        entity.InstallationDateUtc = request.InstallationDateUtc;
        entity.ProviderCompany = request.ProviderCompany?.Trim() ?? string.Empty;
        entity.EquipmentType = request.EquipmentType?.Trim() ?? string.Empty;
        entity.Network = request.Network?.Trim() ?? string.Empty;
        entity.DeviceId = request.DeviceId.Trim();
        entity.SimNumber = request.SimNumber?.Trim() ?? string.Empty;
        entity.Price = request.Price;
        entity.InvoiceNumber = request.InvoiceNumber?.Trim() ?? string.Empty;
        entity.Observations = request.Observations?.Trim() ?? string.Empty;
        await _context.SaveChangesAsync(ct);

        return Result<UnitGpsDeviceDetailDto>.Success(new UnitGpsDeviceDetailDto(
            entity.Id, entity.CompanyId, entity.UnitId, entity.GpsType, entity.InstallationDateUtc,
            entity.ProviderCompany, entity.EquipmentType, entity.Network, entity.DeviceId, entity.SimNumber,
            entity.Price, entity.InvoiceNumber, entity.Observations, entity.Status, entity.CreatedAtUtc, entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteUnitGpsDeviceDetailAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.UnitGpsDeviceDetails
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.Id == id && !g.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Detalle GPS no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Detalle eliminado correctamente");
    }
}
