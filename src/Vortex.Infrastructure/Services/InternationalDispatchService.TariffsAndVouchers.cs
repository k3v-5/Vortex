using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class InternationalDispatchService
{
    public async Task<Result<List<BridgeCrossingTariffDto>>> GetTariffsAsync(
        int companyId,
        string? bridge = null,
        ManeuverServiceType? serviceType = null,
        CancellationToken ct = default)
    {
        var query = _context.BridgeCrossingTariffs.Where(t => t.CompanyId == companyId && t.IsActive);

        if (!string.IsNullOrWhiteSpace(bridge))
        {
            var b = bridge.Trim().ToLower();
            query = query.Where(t => t.CustomsBridgeName.ToLower().Contains(b));
        }

        if (serviceType.HasValue)
        {
            query = query.Where(t => t.ServiceType == serviceType.Value);
        }

        var tariffs = await query.OrderBy(t => t.CustomsBridgeName).ToListAsync(ct);
        var dtos = tariffs.Select(MapTariffToDto).ToList();

        return Result<List<BridgeCrossingTariffDto>>.Success(dtos);
    }

    public async Task<Result<BridgeCrossingTariffDto>> GetTariffByIdAsync(int id, CancellationToken ct = default)
    {
        var tariff = await _context.BridgeCrossingTariffs.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tariff == null)
            return Result<BridgeCrossingTariffDto>.Failure("Tarifa no encontrada.");

        return Result<BridgeCrossingTariffDto>.Success(MapTariffToDto(tariff));
    }

    public async Task<Result<BridgeCrossingTariffDto>> CreateTariffAsync(CreateBridgeCrossingTariffDto dto, CancellationToken ct = default)
    {
        var vatAmount = Math.Round(dto.BaseAmount * (dto.VatPercentage / 100.0m), 2);
        var vatRetentionAmount = Math.Round(dto.BaseAmount * (dto.VatRetentionPercentage / 100.0m), 2);
        var total = dto.BaseAmount + vatAmount - vatRetentionAmount;

        var tariff = new BridgeCrossingTariff
        {
            CompanyId = dto.CompanyId,
            ThirdPartyCarrierId = dto.ThirdPartyCarrierId,
            ThirdPartyCarrierName = dto.ThirdPartyCarrierName ?? string.Empty,
            CustomsBridgeName = dto.CustomsBridgeName,
            ServiceType = dto.ServiceType,
            BaseAmount = dto.BaseAmount,
            VatPercentage = dto.VatPercentage,
            VatAmount = vatAmount,
            VatRetentionPercentage = dto.VatRetentionPercentage,
            VatRetentionAmount = vatRetentionAmount,
            TotalAmount = total,
            Currency = dto.Currency,
            BillableToCustomer = dto.BillableToCustomer,
            IsActive = true,
            Notes = dto.Notes
        };

        _context.BridgeCrossingTariffs.Add(tariff);
        await _context.SaveChangesAsync(ct);

        return Result<BridgeCrossingTariffDto>.Success(MapTariffToDto(tariff));
    }

    public async Task<Result<List<CustomsManeuverVoucherDto>>> GetManeuverVouchersAsync(
        int companyId,
        string? filter = null,
        ManeuverVoucherStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        var query = _context.CustomsManeuverVouchers.Where(v => v.CompanyId == companyId);

        if (status.HasValue)
        {
            query = query.Where(v => v.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(v => v.IssueDateUtc >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(v => v.IssueDateUtc <= endDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(v => v.Folio.ToLower().Contains(f) ||
                                     v.ProviderName.ToLower().Contains(f) ||
                                     v.TractorUnitCode.ToLower().Contains(f) ||
                                     v.OperatorFullName.ToLower().Contains(f));
        }

        var vouchers = await query.OrderByDescending(v => v.IssueDateUtc).ToListAsync(ct);
        var dtos = vouchers.Select(MapVoucherToDto).ToList();

        return Result<List<CustomsManeuverVoucherDto>>.Success(dtos);
    }

    public async Task<Result<CustomsManeuverVoucherDto>> GetManeuverVoucherByIdAsync(int id, CancellationToken ct = default)
    {
        var voucher = await _context.CustomsManeuverVouchers.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (voucher == null)
            return Result<CustomsManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

        return Result<CustomsManeuverVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<CustomsManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateCustomsManeuverVoucherDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IInternationalDispatchPolicy>(dto.CompanyId);

        var year = DateTime.UtcNow.Year;
        var count = await _context.CustomsManeuverVouchers.CountAsync(v => v.CompanyId == dto.CompanyId, ct) + 1;
        var folio = $"VALE-{year}-{count:D5}";

        var vatAmount = Math.Round(dto.Subtotal * (dto.VatPercentage / 100.0m), 2);
        var vatRetentionAmount = Math.Round(dto.Subtotal * (dto.VatRetentionPercentage / 100.0m), 2);
        var total = dto.Subtotal + vatAmount - vatRetentionAmount;

        var qr = $"VALE|{folio}|{dto.CompanyId}|{total:N2}|{dto.Currency}|{DateTime.UtcNow:yyyyMMddHHmmss}";

        var voucher = new CustomsManeuverVoucher
        {
            CompanyId = dto.CompanyId,
            Folio = folio,
            ProviderId = dto.ProviderId,
            ProviderName = dto.ProviderName ?? string.Empty,
            AssignmentOrderId = dto.AssignmentOrderId,
            TransferCrossingId = dto.TransferCrossingId,
            TractorUnitId = dto.TractorUnitId,
            TractorUnitCode = dto.TractorUnitCode ?? string.Empty,
            OperatorId = dto.OperatorId,
            OperatorFullName = dto.OperatorFullName ?? string.Empty,
            ServiceType = dto.ServiceType,
            IssueDateUtc = dto.IssueDateUtc,
            Subtotal = dto.Subtotal,
            VatPercentage = dto.VatPercentage,
            VatAmount = vatAmount,
            VatRetentionPercentage = dto.VatRetentionPercentage,
            VatRetentionAmount = vatRetentionAmount,
            TotalAmount = total,
            Currency = dto.Currency,
            Status = ManeuverVoucherStatus.EmitidoPendiente,
            QrCodePayload = qr,
            DigitalSignatureHash = ComputeHash($"{dto.CompanyId}:{folio}:{total:N2}:{dto.IssuedByUser}"),
            Notes = dto.Notes
        };

        var val = policy.ValidateManeuverVoucher(voucher);
        if (!val.IsSuccess)
            return Result<CustomsManeuverVoucherDto>.Failure(val.Error);

        _context.CustomsManeuverVouchers.Add(voucher);
        await _context.SaveChangesAsync(ct);

        return Result<CustomsManeuverVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<CustomsManeuverVoucherDto>> AuthorizeManeuverVoucherAsync(AuthorizeManeuverVoucherDto dto, CancellationToken ct = default)
    {
        var voucher = await _context.CustomsManeuverVouchers.FirstOrDefaultAsync(v => v.Id == dto.VoucherId, ct);
        if (voucher == null)
            return Result<CustomsManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

        if (voucher.Status != ManeuverVoucherStatus.EmitidoPendiente)
            return Result<CustomsManeuverVoucherDto>.Failure($"No se puede autorizar un vale en estatus {voucher.Status}.");

        voucher.Status = ManeuverVoucherStatus.Autorizado;
        voucher.AuthorizedBy = dto.AuthorizedBy;
        voucher.AuthorizedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CustomsManeuverVoucherDto>.Success(MapVoucherToDto(voucher));
    }

    public async Task<Result<CustomsManeuverVoucherDto>> CancelManeuverVoucherAsync(CancelManeuverVoucherDto dto, CancellationToken ct = default)
    {
        var voucher = await _context.CustomsManeuverVouchers.FirstOrDefaultAsync(v => v.Id == dto.VoucherId, ct);
        if (voucher == null)
            return Result<CustomsManeuverVoucherDto>.Failure("Vale de maniobra no encontrado.");

        if (voucher.Status == ManeuverVoucherStatus.ConciliadoFactura)
            return Result<CustomsManeuverVoucherDto>.Failure("No se puede cancelar un vale que ya ha sido conciliado en factura.");

        voucher.Status = ManeuverVoucherStatus.Cancelado;
        voucher.CancellationReason = dto.Reason;
        voucher.CancelledBy = dto.CancelledBy;
        voucher.CancelledAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CustomsManeuverVoucherDto>.Success(MapVoucherToDto(voucher));
    }
}
