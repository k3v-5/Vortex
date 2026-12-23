using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    public async Task<Result<List<YardInternalMoveOrderDto>>> GetInternalMoveOrdersAsync(int? terminalId, string? status, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var query = _dbContext.YardInternalMoveOrders
            .Include(m => m.StayRecord)
            .Where(m => m.CompanyId == companyId);

        if (terminalId.HasValue && terminalId.Value > 0)
            query = query.Where(m => m.StayRecord != null && m.StayRecord.TerminalId == terminalId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(m => m.MoveStatus == status);

        var moves = await query.OrderByDescending(m => m.RequestedTimeUtc).ToListAsync(ct);

        var dtos = moves.Select(m => new YardInternalMoveOrderDto(
            m.Id,
            m.CompanyId,
            m.StayRecordId,
            m.MoveFolio,
            m.VehicleEconomicNumber,
            m.SourceSlotNumber,
            m.TargetSlotNumber,
            m.YardDriverEmployeeName,
            m.MoveReason,
            m.Priority,
            m.MoveStatus,
            m.RequestedTimeUtc,
            m.CompletedTimeUtc,
            m.Remarks ?? string.Empty
        )).ToList();

        return Result<List<YardInternalMoveOrderDto>>.Success(dtos);
    }

    public async Task<Result<YardInternalMoveOrderDto>> CreateInternalMoveOrderAsync(CreateInternalMoveOrderRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var stay = await _dbContext.YardVehicleStayRecords.FirstOrDefaultAsync(s => s.Id == request.StayRecordId && s.CompanyId == companyId, ct);
        if (stay == null)
            return Result<YardInternalMoveOrderDto>.Failure($"Estancia con ID {request.StayRecordId} no encontrada.");

        var count = await _dbContext.YardInternalMoveOrders.CountAsync(m => m.CompanyId == companyId, ct) + 1;
        var folio = $"YMO-{DateTime.UtcNow:yyyy}-{count:D4}";

        var move = new YardInternalMoveOrder
        {
            CompanyId = companyId,
            StayRecordId = request.StayRecordId,
            MoveFolio = folio,
            VehicleEconomicNumber = stay.EconomicNumber,
            SourceSlotNumber = stay.AssignedSlotNumber ?? string.Empty,
            TargetSlotNumber = request.TargetSlotNumber,
            YardDriverEmployeeName = request.YardDriverEmployeeName,
            MoveReason = request.MoveReason,
            Priority = request.Priority,
            MoveStatus = "PENDING",
            RequestedTimeUtc = DateTime.UtcNow,
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardInternalMoveOrders.Add(move);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardInternalMoveOrderDto(
            move.Id,
            move.CompanyId,
            move.StayRecordId,
            move.MoveFolio,
            move.VehicleEconomicNumber,
            move.SourceSlotNumber,
            move.TargetSlotNumber,
            move.YardDriverEmployeeName,
            move.MoveReason,
            move.Priority,
            move.MoveStatus,
            move.RequestedTimeUtc,
            move.CompletedTimeUtc,
            move.Remarks ?? string.Empty
        );

        return Result<YardInternalMoveOrderDto>.Success(dto);
    }

    public async Task<Result<YardInternalMoveOrderDto>> CompleteInternalMoveOrderAsync(CompleteInternalMoveOrderRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var move = await _dbContext.YardInternalMoveOrders
            .Include(m => m.StayRecord)
            .FirstOrDefaultAsync(m => m.Id == request.MoveOrderId && m.CompanyId == companyId, ct);

        if (move == null)
            return Result<YardInternalMoveOrderDto>.Failure($"Orden de movimiento {request.MoveOrderId} no encontrada.");

        move.MoveStatus = "COMPLETED";
        move.CompletedTimeUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Remarks))
            move.Remarks = $"{move.Remarks} | Cierre: {request.Remarks}";

        if (move.StayRecord != null)
        {
            move.StayRecord.AssignedSlotNumber = move.TargetSlotNumber;
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardInternalMoveOrderDto(
            move.Id,
            move.CompanyId,
            move.StayRecordId,
            move.MoveFolio,
            move.VehicleEconomicNumber,
            move.SourceSlotNumber,
            move.TargetSlotNumber,
            move.YardDriverEmployeeName,
            move.MoveReason,
            move.Priority,
            move.MoveStatus,
            move.RequestedTimeUtc,
            move.CompletedTimeUtc,
            move.Remarks ?? string.Empty
        );

        return Result<YardInternalMoveOrderDto>.Success(dto);
    }

    public async Task<Result<List<YardManeuverVoucherDto>>> GetManeuverVouchersAsync(int? terminalId, string? status, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var query = _dbContext.YardManeuverVouchers.Where(v => v.CompanyId == companyId);

        if (terminalId.HasValue && terminalId.Value > 0)
            query = query.Where(v => v.TerminalId == terminalId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(v => v.VoucherStatus == status);

        var vouchers = await query.OrderByDescending(v => v.CreatedAtUtc).ToListAsync(ct);

        var dtos = vouchers.Select(v => new YardManeuverVoucherDto(
            v.Id,
            v.CompanyId,
            v.TerminalId,
            v.VoucherFolio,
            v.RelatedOrderFolio,
            v.ManeuverProviderName,
            v.ManeuverType,
            v.LaborPersonnelCount,
            v.AgreedAmount,
            v.VatAmount,
            v.TotalAmount,
            v.Currency,
            v.AuthorizedByUserName,
            v.ApprovalSignatureToken,
            v.VoucherStatus,
            v.Remarks ?? string.Empty,
            v.CreatedAtUtc
        )).ToList();

        return Result<List<YardManeuverVoucherDto>>.Success(dtos);
    }

    public async Task<Result<YardManeuverVoucherDto>> CreateManeuverVoucherAsync(CreateYardManeuverVoucherRequest request, CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;

        var count = await _dbContext.YardManeuverVouchers.CountAsync(v => v.CompanyId == companyId, ct) + 1;
        var folio = $"MAN-{DateTime.UtcNow:yyyy}-{count:D4}";

        var vat = Math.Round(request.AgreedAmount * 0.16m, 2);
        var total = request.AgreedAmount + vat;
        var token = GenerateHmacToken(folio, total);

        var voucher = new YardManeuverVoucher
        {
            CompanyId = companyId,
            TerminalId = request.TerminalId,
            VoucherFolio = folio,
            RelatedOrderFolio = request.RelatedOrderFolio ?? string.Empty,
            ManeuverProviderName = request.ManeuverProviderName,
            ManeuverType = request.ManeuverType,
            LaborPersonnelCount = request.LaborPersonnelCount,
            AgreedAmount = request.AgreedAmount,
            VatAmount = vat,
            TotalAmount = total,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency,
            AuthorizedByUserName = request.AuthorizedByUserName,
            ApprovalSignatureToken = token,
            VoucherStatus = "ISSUED",
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "API_USER"
        };

        _dbContext.YardManeuverVouchers.Add(voucher);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardManeuverVoucherDto(
            voucher.Id,
            voucher.CompanyId,
            voucher.TerminalId,
            voucher.VoucherFolio,
            voucher.RelatedOrderFolio,
            voucher.ManeuverProviderName,
            voucher.ManeuverType,
            voucher.LaborPersonnelCount,
            voucher.AgreedAmount,
            voucher.VatAmount,
            voucher.TotalAmount,
            voucher.Currency,
            voucher.AuthorizedByUserName,
            voucher.ApprovalSignatureToken,
            voucher.VoucherStatus,
            voucher.Remarks,
            voucher.CreatedAtUtc
        );

        return Result<YardManeuverVoucherDto>.Success(dto);
    }
}
