using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    public async Task<Result<List<FuelChargeDto>>> GetFuelChargesAsync(int companyId, FuelChargeFilterDto filter, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.FuelCharges
                .Include(c => c.FuelVoucher)
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.Filtro))
            {
                var term = filter.Filtro.Trim().ToLower();
                query = query.Where(c => c.Folio.ToLower().Contains(term) ||
                                         c.TicketNumber.ToLower().Contains(term) ||
                                         c.UnitCode.ToLower().Contains(term) ||
                                         c.StationName.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(filter.UnitCode))
            {
                query = query.Where(c => c.UnitCode == filter.UnitCode);
            }

            if (filter.StationId.HasValue && filter.StationId > 0)
            {
                query = query.Where(c => c.StationId == filter.StationId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(c => c.Status == filter.Status.Value);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(c => c.DispatchedAtUtc >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(c => c.DispatchedAtUtc <= filter.EndDate.Value);
            }

            var charges = await query.OrderByDescending(c => c.Id).ToListAsync(ct);
            var dtos = charges.Select(MapChargeToDto).ToList();
            return Result<List<FuelChargeDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cargas de combustible para empresa {CompanyId}", companyId);
            return Result<List<FuelChargeDto>>.Failure("Error al consultar cargas de combustible.");
        }
    }

    public async Task<Result<FuelChargeDto>> CreateFuelChargeAsync(RegisterFuelChargeDto dto, string user, CancellationToken ct = default)
    {
        try
        {
            decimal subtotal = dto.LitersCharged * dto.UnitPrice;
            decimal ieps = dto.LitersCharged * 0.65m;
            decimal iva = (subtotal + ieps) * 0.16m;
            decimal total = subtotal + ieps + iva;

            var count = await _dbContext.FuelCharges.CountAsync(c => c.CompanyId == dto.CompanyId, ct);
            var folio = $"CRG-{DateTime.UtcNow.Year}-{(count + 1):D4}";

            var charge = new FuelCharge
            {
                CompanyId = dto.CompanyId,
                Folio = folio,
                FuelVoucherId = dto.FuelVoucherId,
                UnitId = dto.UnitId,
                UnitCode = dto.UnitCode,
                DriverId = dto.DriverId,
                DriverFullName = dto.DriverFullName,
                TripId = dto.TripId,
                TripFolio = dto.TripFolio,
                StationId = dto.StationId,
                StationName = dto.StationName,
                TicketNumber = dto.TicketNumber,
                CardNumber = dto.CardNumber,
                FuelType = dto.FuelType,
                LitersCharged = dto.LitersCharged,
                UnitPrice = dto.UnitPrice,
                SubtotalAmount = subtotal,
                IepsAmount = ieps,
                IvaAmount = iva,
                TotalAmount = total,
                Odometer = dto.Odometer,
                Status = dto.FuelVoucherId.HasValue ? FuelChargeStatus.ConciliadoTotal : FuelChargeStatus.Pendiente,
                DispatchedAtUtc = dto.DispatchedAtUtc,
                Notes = dto.Notes,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.FuelCharges.Add(charge);

            if (dto.FuelVoucherId.HasValue)
            {
                var voucher = await _dbContext.DieselFuelVouchers
                    .FirstOrDefaultAsync(v => v.Id == dto.FuelVoucherId.Value && !v.IsDeleted, ct);
                if (voucher != null)
                {
                    voucher.Status = FuelVoucherStatus.Surtido;
                    voucher.UpdatedAtUtc = DateTime.UtcNow;
                }
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<FuelChargeDto>.Success(MapChargeToDto(charge));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar carga de combustible ticket {Ticket}", dto.TicketNumber);
            return Result<FuelChargeDto>.Failure("Error al registrar carga de combustible.");
        }
    }

    public async Task<Result<FuelLayoutImportBatchDto>> ImportFuelLayoutBatchAsync(ImportFuelLayoutBatchDto dto, CancellationToken ct = default)
    {
        try
        {
            var batchCount = await _dbContext.FuelLayoutImportBatches.CountAsync(b => b.CompanyId == dto.CompanyId, ct);
            var batchFolio = $"LAY-{DateTime.UtcNow.Year}-{(batchCount + 1):D4}";

            var totalLiters = dto.Records.Sum(r => r.LitersCharged);
            var totalAmount = dto.Records.Sum(r => r.LitersCharged * r.UnitPrice * 1.16m);

            int matched = 0;
            int unmatched = 0;

            foreach (var rec in dto.Records)
            {
                var matchingVoucher = await _dbContext.DieselFuelVouchers
                    .Where(v => v.CompanyId == dto.CompanyId &&
                                v.UnitCode == rec.UnitCode &&
                                v.Status == FuelVoucherStatus.Emitido &&
                                !v.IsDeleted)
                    .OrderByDescending(v => v.Id)
                    .FirstOrDefaultAsync(ct);

                int? voucherId = matchingVoucher?.Id;
                if (voucherId.HasValue)
                {
                    matched++;
                    matchingVoucher!.Status = FuelVoucherStatus.Surtido;
                }
                else
                {
                    unmatched++;
                }

                var chargeCount = await _dbContext.FuelCharges.CountAsync(c => c.CompanyId == dto.CompanyId, ct);
                var chargeFolio = $"CRG-{DateTime.UtcNow.Year}-{(chargeCount + 1):D4}";

                decimal sub = rec.LitersCharged * rec.UnitPrice;
                decimal ieps = rec.LitersCharged * 0.65m;
                decimal iva = (sub + ieps) * 0.16m;

                var charge = new FuelCharge
                {
                    CompanyId = dto.CompanyId,
                    Folio = chargeFolio,
                    FuelVoucherId = voucherId,
                    UnitId = rec.UnitId,
                    UnitCode = rec.UnitCode,
                    DriverId = rec.DriverId,
                    DriverFullName = rec.DriverFullName,
                    TripId = rec.TripId,
                    TripFolio = rec.TripFolio,
                    StationId = rec.StationId,
                    StationName = rec.StationName,
                    TicketNumber = rec.TicketNumber,
                    CardNumber = rec.CardNumber,
                    FuelType = rec.FuelType,
                    LitersCharged = rec.LitersCharged,
                    UnitPrice = rec.UnitPrice,
                    SubtotalAmount = sub,
                    IepsAmount = ieps,
                    IvaAmount = iva,
                    TotalAmount = sub + ieps + iva,
                    Odometer = rec.Odometer,
                    SourceLayoutBatchFolio = batchFolio,
                    Status = voucherId.HasValue ? FuelChargeStatus.ConciliadoTotal : FuelChargeStatus.Pendiente,
                    DispatchedAtUtc = rec.DispatchedAtUtc,
                    CreatedBy = dto.ProcessedBy,
                    CreatedAtUtc = DateTime.UtcNow
                };

                _dbContext.FuelCharges.Add(charge);
            }

            var batch = new FuelLayoutImportBatch
            {
                CompanyId = dto.CompanyId,
                BatchFolio = batchFolio,
                ProviderType = dto.ProviderType,
                OriginalFileName = dto.OriginalFileName,
                TotalRecords = dto.Records.Count,
                TotalLiters = totalLiters,
                TotalAmount = totalAmount,
                MatchedRecords = matched,
                UnmatchedRecords = unmatched,
                Status = "Procesado",
                ProcessedBy = dto.ProcessedBy,
                ProcessedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.ProcessedBy,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.FuelLayoutImportBatches.Add(batch);
            await _dbContext.SaveChangesAsync(ct);

            var batchDto = new FuelLayoutImportBatchDto(
                batch.Id,
                batch.CompanyId,
                batch.BatchFolio,
                batch.ProviderType,
                batch.OriginalFileName,
                batch.TotalRecords,
                batch.TotalLiters,
                batch.TotalAmount,
                batch.MatchedRecords,
                batch.UnmatchedRecords,
                batch.Status,
                batch.ProcessedBy,
                batch.ProcessedAtUtc,
                batch.ErrorSummary
            );

            return Result<FuelLayoutImportBatchDto>.Success(batchDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al importar layout masivo de combustible");
            return Result<FuelLayoutImportBatchDto>.Failure("Error al procesar el archivo layout de combustible.");
        }
    }

    public async Task<Result<List<FuelLayoutImportBatchDto>>> GetFuelLayoutBatchesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var batches = await _dbContext.FuelLayoutImportBatches
                .Where(b => b.CompanyId == companyId && !b.IsDeleted)
                .OrderByDescending(b => b.Id)
                .ToListAsync(ct);

            var dtos = batches.Select(b => new FuelLayoutImportBatchDto(
                b.Id,
                b.CompanyId,
                b.BatchFolio,
                b.ProviderType,
                b.OriginalFileName,
                b.TotalRecords,
                b.TotalLiters,
                b.TotalAmount,
                b.MatchedRecords,
                b.UnmatchedRecords,
                b.Status,
                b.ProcessedBy,
                b.ProcessedAtUtc,
                b.ErrorSummary
            )).ToList();

            return Result<List<FuelLayoutImportBatchDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar lotes de layout");
            return Result<List<FuelLayoutImportBatchDto>>.Failure("Error al consultar lotes de layout.");
        }
    }
}
