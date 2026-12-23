using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed class ManeuverVoucherLegacyService : IManeuverVoucherLegacyService
{
    private readonly VortexDbContext _db;
    private readonly IValidator<SaveFieldManeuverVoucherLegacyRequest> _fieldValidator;
    private readonly IValidator<SaveYardContainerManeuverVoucherRequest> _containerValidator;

    public ManeuverVoucherLegacyService(
        VortexDbContext db,
        IValidator<SaveFieldManeuverVoucherLegacyRequest> fieldValidator,
        IValidator<SaveYardContainerManeuverVoucherRequest> containerValidator)
    {
        _db = db;
        _fieldValidator = fieldValidator;
        _containerValidator = containerValidator;
    }

    public async Task<Result<FieldManeuverVendorDefaultDto>> GetDefaultFieldVendorAsync(int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FieldManeuverVendorDefaultDto>.Failure("Empresa requerida.", "VALIDATION");

        var param = await _db.CompanyParameterSettings.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && !p.IsDeleted && p.ParameterKey == "PROVEEDOR_DEFAULT_VALE_MANIOBRA", ct);

        int vendorId = int.TryParse(param?.ParameterValue, out var parsed) ? parsed : 0;
        var station = vendorId > 0
            ? await _db.FuelStationConvenios.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == vendorId && !s.IsDeleted, ct)
            : await _db.FuelStationConvenios.IgnoreQueryFilters().AsNoTracking().Where(s => s.CompanyId == companyId && !s.IsDeleted && s.IsActive).OrderBy(s => s.Id).FirstOrDefaultAsync(ct);

        return Result<FieldManeuverVendorDefaultDto>.Success(new FieldManeuverVendorDefaultDto(
            station?.Id ?? vendorId,
            station?.Name ?? "PROVEEDOR DEFAULT MANIOBRAS"));
    }

    public async Task<Result<FieldManeuverVerificationDto>> VerifyFieldVoucherEditableAsync(int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<FieldManeuverVerificationDto>.Failure("Empresa y vale requeridos.", "VALIDATION");

        var voucher = await _db.ManeuverVouchers.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
        if (voucher == null)
            return Result<FieldManeuverVerificationDto>.Failure("Vale de maniobra no encontrado.", "NOT_FOUND");

        bool isAuthorized = voucher.AuthorizedAtUtc.HasValue || voucher.Status == ExtraordinaryManeuverVoucherStatus.AutorizadoOperaciones;
        bool isCancelled = voucher.Status == ExtraordinaryManeuverVoucherStatus.Cancelado;
        bool isEditable = !isAuthorized && !isCancelled && voucher.Status != ExtraordinaryManeuverVoucherStatus.ConciliadoCXP;

        return Result<FieldManeuverVerificationDto>.Success(new FieldManeuverVerificationDto(
            voucher.Id, voucher.Folio, isEditable, isAuthorized, isCancelled, voucher.Status.ToString()));
    }

    public async Task<Result<ManeuverVoucherDto>> SaveFieldVoucherAsync(SaveFieldManeuverVoucherLegacyRequest request, CancellationToken ct = default)
    {
        var vr = await _fieldValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<ManeuverVoucherDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        ManeuverVoucher entity;

        if (request.Id > 0)
        {
            var found = await _db.ManeuverVouchers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
            if (found == null)
                return Result<ManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.", "NOT_FOUND");
            if (found.AuthorizedAtUtc.HasValue || found.Status == ExtraordinaryManeuverVoucherStatus.Cancelado)
                return Result<ManeuverVoucherDto>.Failure("El vale ya se encuentra autorizado o cancelado.", "VOUCHER_LOCKED");
            entity = found;
        }
        else
        {
            var seq = await _db.ManeuverVouchers.IgnoreQueryFilters().CountAsync(v => v.CompanyId == request.CompanyId, ct) + 1;
            entity = new ManeuverVoucher
            {
                CompanyId = request.CompanyId,
                Folio = $"VMN-{DateTime.UtcNow:yyyyMM}-{seq:D5}",
                Status = ExtraordinaryManeuverVoucherStatus.Emitido,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.ManeuverVouchers.Add(entity);
        }

        entity.VendorId = request.VendorId;
        entity.VendorName = string.IsNullOrWhiteSpace(request.VendorName) ? $"PROVEEDOR-{request.VendorId}" : request.VendorName.Trim();
        entity.RelatedToTrip = request.RelatedToTrip;
        entity.TripAssignmentOrderId = request.RelatedToTrip ? request.TripAssignmentOrderId : null;
        entity.TripFolio = request.RelatedToTrip ? (request.TripFolio?.Trim() ?? string.Empty) : string.Empty;
        entity.TractorUnitId = request.TractorUnitId;
        entity.TractorUnitCode = request.TractorUnitCode?.Trim() ?? string.Empty;
        entity.DriverEmployeeId = request.DriverEmployeeId;
        entity.DriverFullName = string.IsNullOrWhiteSpace(request.DriverFullName) ? $"OPERADOR-{request.DriverEmployeeId}" : request.DriverFullName.Trim();
        entity.RequestingDriverId = request.RequestingDriverId;
        entity.RequestingDriverFullName = request.RequestingDriverFullName?.Trim();
        entity.VoucherDateUtc = request.VoucherDateUtc;
        entity.Amount = request.Amount;
        entity.BaseLocationCode = string.IsNullOrWhiteSpace(request.BaseLocationCode) ? "MTY" : request.BaseLocationCode.Trim();
        entity.Comments = request.Comments?.Trim() ?? string.Empty;
        entity.DigitalSignatureSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{entity.CompanyId}|{entity.Folio}|{entity.VendorId}|{entity.Amount}|{entity.VoucherDateUtc:O}");
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<ManeuverVoucherDto>.Success(new ManeuverVoucherDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.VendorId, entity.VendorName, entity.RelatedToTrip,
            entity.TripAssignmentOrderId, entity.TripFolio, entity.TractorUnitId, entity.TractorUnitCode,
            entity.DriverEmployeeId, entity.DriverFullName, entity.RequestingDriverId, entity.RequestingDriverFullName,
            entity.VoucherDateUtc, entity.Amount, entity.Status, entity.AuthorizedBy, entity.AuthorizedAtUtc,
            entity.Comments, entity.BaseLocationCode, entity.DigitalSignatureSha256, entity.CreatedAtUtc));
    }

    public async Task<Result<bool>> NotifyFieldVoucherAsync(int companyId, int id, string actorUser, CancellationToken ct = default)
    {
        var voucher = await _db.ManeuverVouchers.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
        if (voucher == null)
            return Result<bool>.Failure("Vale de maniobra no encontrado.", "NOT_FOUND");

        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = string.IsNullOrWhiteSpace(actorUser) ? "SYSTEM" : actorUser.Trim();
        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<YardContainerManeuverVoucherDto>>> ListContainerVouchersAsync(
        int companyId,
        string? search,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardContainerManeuverVoucherDto>>.Failure("Empresa requerida.", "VALIDATION");

        var query = _db.YardContainerManeuverVouchers.Include(v => v.OperatingBase).IgnoreQueryFilters().AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(v => v.BookingReference.ToLower().Contains(s) || v.ContainerNumber.ToLower().Contains(s));
        }

        var rows = await query.OrderByDescending(v => v.VoucherDateUtc).ThenByDescending(v => v.Id).ToListAsync(ct);
        return Result<IReadOnlyList<YardContainerManeuverVoucherDto>>.Success(rows.Select(MapContainerDto).ToList());
    }

    public async Task<Result<YardContainerManeuverVoucherDto>> GetContainerVoucherByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var row = await _db.YardContainerManeuverVouchers.Include(v => v.OperatingBase).IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
        if (row == null)
            return Result<YardContainerManeuverVoucherDto>.Failure("Vale de maniobra de contenedor no encontrado.", "NOT_FOUND");

        return Result<YardContainerManeuverVoucherDto>.Success(MapContainerDto(row));
    }

    public async Task<Result<YardContainerManeuverVoucherDto>> SaveContainerVoucherAsync(
        SaveYardContainerManeuverVoucherRequest request,
        CancellationToken ct = default)
    {
        var vr = await _containerValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<YardContainerManeuverVoucherDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        YardContainerManeuverVoucher entity;
        if (request.Id > 0)
        {
            var found = await _db.YardContainerManeuverVouchers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
            if (found == null)
                return Result<YardContainerManeuverVoucherDto>.Failure("Vale de maniobra de contenedor no encontrado.", "NOT_FOUND");
            entity = found;
        }
        else
        {
            entity = new YardContainerManeuverVoucher { CompanyId = request.CompanyId, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow, Status = "ACTIVO" };
            _db.YardContainerManeuverVouchers.Add(entity);
        }

        entity.OperatingBaseId = request.OperatingBaseId;
        entity.CustomerShippingOrderId = request.CustomerShippingOrderId;
        entity.EmployeeId = request.EmployeeId;
        entity.BookingReference = request.BookingReference.Trim();
        entity.ContainerNumber = request.ContainerNumber.Trim().ToUpperInvariant();
        entity.Seals = request.Seals?.Trim();
        entity.OrderDateUtc = request.OrderDateUtc;
        entity.VoucherDateUtc = request.VoucherDateUtc;
        entity.VendorId = request.VendorId;
        entity.VendorName = string.IsNullOrWhiteSpace(request.VendorName) ? $"PROVEEDOR-{request.VendorId}" : request.VendorName.Trim();
        entity.ExternalOperatorName = request.ExternalOperatorName?.Trim();
        entity.Observations = request.Observations?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        var baseNav = entity.OperatingBaseId.HasValue
            ? await _db.OperatingBases.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(b => b.Id == entity.OperatingBaseId.Value, ct)
            : null;
        entity.OperatingBase = baseNav;
        return Result<YardContainerManeuverVoucherDto>.Success(MapContainerDto(entity));
    }

    public async Task<Result<bool>> DeleteContainerVoucherAsync(DeleteYardContainerManeuverVoucherRequest request, CancellationToken ct = default)
    {
        var entity = await _db.YardContainerManeuverVouchers.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
        if (entity == null)
            return Result<bool>.Failure("Vale de maniobra de contenedor no encontrado.", "NOT_FOUND");

        var hasConciliation = entity.IsReconciledToInvoice || await _db.YardContainerManeuverInvoiceLinks
            .IgnoreQueryFilters()
            .AnyAsync(l => l.CompanyId == request.CompanyId && l.YardContainerManeuverVoucherId == entity.Id && !l.IsDeleted, ct);
        if (hasConciliation)
            return Result<bool>.Failure(
                "No es posible eliminar el vale porque se encuentra conciliado a una factura.",
                "MANEUVER_VOUCHER_RECONCILED");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static YardContainerManeuverVoucherDto MapContainerDto(YardContainerManeuverVoucher e) =>
        new(
            e.Id, e.CompanyId, e.OperatingBaseId, e.OperatingBase?.Name, e.CustomerShippingOrderId, e.EmployeeId,
            e.BookingReference, e.ContainerNumber, e.Seals, e.OrderDateUtc, e.VoucherDateUtc, e.VendorId,
            e.VendorName, e.ExternalOperatorName, e.Observations, e.IsReconciledToInvoice, e.Status);
}
