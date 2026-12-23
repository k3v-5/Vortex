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

public partial class FreightOrderService
{
    public async Task<Result<OrderNewChargeAuthGridResponseDto>> GetOrderNewChargesAuthGridWave04Async(
        int companyId, int? freightOrderId = null, string? search = null, CancellationToken ct = default)
    {
        var query = from c in _dbContext.FreightOrderCommercialCharges.AsNoTracking()
                    join o in _dbContext.CustomerFreightOrders.AsNoTracking() on c.FreightOrderId equals o.Id
                    where !c.IsDeleted && !o.IsDeleted && o.CompanyId == companyId
                    select new { Charge = c, OrderFolio = o.Folio };

        if (freightOrderId.HasValue)
            query = query.Where(x => x.Charge.FreightOrderId == freightOrderId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x =>
                x.OrderFolio.ToLower().Contains(term) ||
                x.Charge.ConceptCode.ToLower().Contains(term) ||
                x.Charge.ConceptDescription.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Charge.Id).Take(300)
            .Select(x => new OrderNewChargeAuthItemDto(
                x.Charge.Id, x.Charge.FreightOrderId, x.OrderFolio,
                x.Charge.ConceptCode, x.Charge.ConceptDescription,
                x.Charge.Subtotal, x.Charge.VatPercentage, x.Charge.VatAmount,
                x.Charge.TotalAmount, x.Charge.Currency,
                x.Charge.BillableToCustomer, x.Charge.IsInvoiced))
            .ToListAsync(ct);

        return Result<OrderNewChargeAuthGridResponseDto>.Success(
            new OrderNewChargeAuthGridResponseDto(rows.Count, rows.Sum(r => r.TotalAmount), rows));
    }

    public async Task<Result<OrderNewChargeAuthResultDto>> SubmitOrderNewChargeAuthWave04Async(
        int companyId, SubmitOrderNewChargeAuthWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order is null)
            return Result<OrderNewChargeAuthResultDto>.Failure("Pedido no encontrado.");
        if (order.Status == FreightOrderStatus.Cancelado)
            return Result<OrderNewChargeAuthResultDto>.Failure("No se pueden autorizar cargos en un pedido cancelado.");

        var vatAmount = Math.Round(request.Subtotal * request.VatPercentage / 100m, 2);
        var total = request.Subtotal + vatAmount;
        var charge = new FreightOrderCommercialCharge
        {
            FreightOrderId = order.Id,
            ConceptCode = request.ConceptCode.Trim(),
            ConceptDescription = request.ConceptDescription.Trim(),
            Subtotal = request.Subtotal,
            VatPercentage = request.VatPercentage,
            VatAmount = vatAmount,
            TotalAmount = total,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            BillableToCustomer = request.BillableToCustomer,
            IsInvoiced = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.FreightOrderCommercialCharges.Add(charge);
        await _dbContext.SaveChangesAsync(ct);

        return Result<OrderNewChargeAuthResultDto>.Success(new OrderNewChargeAuthResultDto(
            charge.Id, order.Id, charge.Subtotal, charge.VatAmount, charge.TotalAmount, "Cambios Guardados"));
    }

    public async Task<Result<LoadPlanUploadResultWave04Dto>> UploadLoadPlanBatchWave04Async(
        int companyId, UploadLoadPlanWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.Rows is null || request.Rows.Count == 0)
            return Result<LoadPlanUploadResultWave04Dto>.Failure("El proceso no produjo ningún resultado, favor de contactar a soporte.");

        var validAgreements = await _dbContext.CustomerCommercialAgreements.AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .Select(a => new { a.Id, Code = a.AgreementFolio })
            .ToListAsync(ct);
        var knownLocations = await _dbContext.MasterRoutes.AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .Select(r => new { r.OriginLocationName, r.DestinationLocationName })
            .ToListAsync(ct);

        var agreementMap = validAgreements.GroupBy(a => a.Code.Trim().ToUpperInvariant()).ToDictionary(g => g.Key, g => g.First().Id);
        var originSet = new HashSet<string>(knownLocations.Select(l => l.OriginLocationName.Trim().ToUpperInvariant()));
        var destSet = new HashSet<string>(knownLocations.Select(l => l.DestinationLocationName.Trim().ToUpperInvariant()));

        var missingAgreements = new List<string>();
        var missingOrigins = new List<string>();
        var missingDestinations = new List<string>();
        var token = $"LP-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var toInsert = new List<LoadPlanOrderGenerationLegacyRecord>();

        foreach (var row in request.Rows)
        {
            var agKey = row.AgreementCode.Trim().ToUpperInvariant();
            if (agreementMap.Count > 0 && !agreementMap.ContainsKey(agKey))
                missingAgreements.Add(row.AgreementCode);
            if (originSet.Count > 0 && !originSet.Contains(row.OriginName.Trim().ToUpperInvariant()))
                missingOrigins.Add(row.OriginName);
            if (destSet.Count > 0 && !destSet.Contains(row.DestinationName.Trim().ToUpperInvariant()))
                missingDestinations.Add(row.DestinationName);

            var agreementId = agreementMap.TryGetValue(agKey, out var agId) ? agId : 0;
            toInsert.Add(new LoadPlanOrderGenerationLegacyRecord
            {
                CompanyId = companyId,
                BatchToken = token,
                AgreementId = agreementId,
                AgreementCode = row.AgreementCode.Trim(),
                ClientId = row.ClientId,
                ClientName = row.ClientName.Trim(),
                OriginName = row.OriginName.Trim(),
                DestinationName = row.DestinationName.Trim(),
                TrailerCode = row.TrailerCode.Trim(),
                UnitCode = row.UnitCode.Trim(),
                LoadAppointmentUtc = row.LoadAppointmentUtc,
                UnloadAppointmentUtc = row.UnloadAppointmentUtc,
                BookingRef = row.BookingRef.Trim(),
                PurchaseOrderRef = row.PurchaseOrderRef.Trim(),
                Status = (missingAgreements.Count + missingOrigins.Count + missingDestinations.Count) > 0 ? "OBSERVADO" : "GENERADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        if (missingAgreements.Count > 0)
            return Result<LoadPlanUploadResultWave04Dto>.Failure($"Los siguientes Convenios no se encontraron: {string.Join(", ", missingAgreements.Distinct())}");
        if (missingOrigins.Count > 0)
            return Result<LoadPlanUploadResultWave04Dto>.Failure($"Los siguientes Distribuidores de origen no se encontraron: {string.Join(", ", missingOrigins.Distinct())}");
        if (missingDestinations.Count > 0)
            return Result<LoadPlanUploadResultWave04Dto>.Failure($"Los siguientes Distribuidores de Destino no se encontraron: {string.Join(", ", missingDestinations.Distinct())}");

        _dbContext.LoadPlanOrderGenerationLegacyRecords.AddRange(toInsert);
        await _dbContext.SaveChangesAsync(ct);

        return Result<LoadPlanUploadResultWave04Dto>.Success(new LoadPlanUploadResultWave04Dto(
            token, toInsert.Count, missingAgreements, missingOrigins, missingDestinations, "Cambios Guardados"));
    }

    public async Task<Result<RouteSegmentsBrowserWave04ResponseDto>> GetRouteSegmentsBrowserWave04Async(
        int companyId, string? search = null, bool? onlyCritical = null, CancellationToken ct = default)
    {
        var query = _dbContext.TripRouteDetailSegmentRecords.AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);
        if (onlyCritical == true)
            query = query.Where(s => s.IsCriticalRoute);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s => s.SegmentName.ToLower().Contains(term) || s.TripReference.ToLower().Contains(term));
        }

        var rows = await query.OrderBy(s => s.BitacoraId).ThenBy(s => s.SegmentOrder).Take(300)
            .Select(s => new RouteSegmentCatalogRowWave04Dto(
                s.Id, s.BitacoraId, s.TripReference, s.SegmentOrder, s.SegmentName,
                s.MovementType, s.Kms, s.IsCriticalRoute, s.FoundRouteId,
                s.LoadedDriverPayKms, s.EmptyDriverPayKms))
            .ToListAsync(ct);

        return Result<RouteSegmentsBrowserWave04ResponseDto>.Success(
            new RouteSegmentsBrowserWave04ResponseDto(rows.Count, rows.Sum(r => r.Kms), rows));
    }

    public async Task<Result<AssignmentRouteOverviewWave04Dto>> GetAssignmentRouteOverviewWave04Async(
        int companyId, int bitacoraId, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && !o.IsDeleted && (o.AssignmentOrderId == bitacoraId || o.Id == bitacoraId), ct);

        var segments = await _dbContext.TripRouteDetailSegmentRecords.AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.BitacoraId == bitacoraId)
            .OrderBy(s => s.SegmentOrder)
            .Select(s => new AssignmentRouteSegmentWave04Dto(
                s.Id, s.SegmentOrder, s.SegmentName, s.MovementType, s.Kms,
                s.IsCriticalRoute, s.LoadedDriverPayKms, s.EmptyDriverPayKms))
            .ToListAsync(ct);

        var tolls = await _dbContext.TripRouteDetailTollRecords.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.BitacoraId == bitacoraId)
            .OrderBy(t => t.Id)
            .Select(t => new AssignmentRouteTollWave04Dto(t.Id, t.SegmentName, t.TollBoothName, t.Amount, t.HasAgreement))
            .ToListAsync(ct);

        return Result<AssignmentRouteOverviewWave04Dto>.Success(new AssignmentRouteOverviewWave04Dto(
            bitacoraId, order?.Folio, order?.FreightRateAmount ?? 0m, order?.TotalAmount ?? 0m, segments, tolls));
    }

    public async Task<Result<AssignmentRouteActionResultWave04Dto>> AddAssignmentRouteSegmentWave04Async(
        int companyId, AddAssignmentRouteSegmentWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var seg = new TripRouteDetailSegmentRecord
        {
            CompanyId = companyId,
            BitacoraId = request.BitacoraId,
            TripReference = request.TripReference.Trim(),
            SegmentOrder = request.SegmentOrder,
            SegmentName = request.SegmentName.Trim(),
            MovementType = request.MovementType.Trim(),
            Kms = request.Kms,
            IsCriticalRoute = request.IsCriticalRoute,
            LoadedDriverPayKms = request.LoadedDriverPayKms,
            EmptyDriverPayKms = request.EmptyDriverPayKms,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _dbContext.TripRouteDetailSegmentRecords.Add(seg);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AssignmentRouteActionResultWave04Dto>.Success(
            new AssignmentRouteActionResultWave04Dto(true, "Cambios Guardados", seg.Id));
    }

    public async Task<Result<AssignmentRouteActionResultWave04Dto>> DeleteAssignmentRouteSegmentWave04Async(
        int companyId, int segmentId, string user = "system", CancellationToken ct = default)
    {
        var seg = await _dbContext.TripRouteDetailSegmentRecords
            .FirstOrDefaultAsync(s => s.Id == segmentId && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (seg is null)
            return Result<AssignmentRouteActionResultWave04Dto>.Failure("Tramo de asignación no encontrado.");

        seg.IsDeleted = true;
        seg.DeletedAtUtc = DateTime.UtcNow;
        seg.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AssignmentRouteActionResultWave04Dto>.Success(
            new AssignmentRouteActionResultWave04Dto(true, "Cambios Guardados", seg.Id));
    }

    public async Task<Result<AssignmentRouteActionResultWave04Dto>> DeleteAssignmentRouteTollWave04Async(
        int companyId, int tollId, string user = "system", CancellationToken ct = default)
    {
        var toll = await _dbContext.TripRouteDetailTollRecords
            .FirstOrDefaultAsync(t => t.Id == tollId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (toll is null)
            return Result<AssignmentRouteActionResultWave04Dto>.Failure("Caseta de asignación no encontrada.");

        toll.IsDeleted = true;
        toll.DeletedAtUtc = DateTime.UtcNow;
        toll.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AssignmentRouteActionResultWave04Dto>.Success(
            new AssignmentRouteActionResultWave04Dto(true, "Caseta Eliminada Correctamente.", toll.Id));
    }

    public async Task<Result<AssignmentRouteActionResultWave04Dto>> UpdateAssignmentOrderTariffWave04Async(
        int companyId, UpdateAssignmentTariffWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order is null)
            return Result<AssignmentRouteActionResultWave04Dto>.Failure("Pedido de asignación no encontrado.");

        order.FreightRateAmount = request.FreightRateAmount;
        order.VatAmount = Math.Round(order.FreightRateAmount * order.VatPercentage / 100m, 2);
        order.VatRetentionAmount = Math.Round(order.FreightRateAmount * order.VatRetentionPercentage / 100m, 2);
        order.TotalAmount = order.FreightRateAmount + order.VatAmount - order.VatRetentionAmount;
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AssignmentRouteActionResultWave04Dto>.Success(
            new AssignmentRouteActionResultWave04Dto(true, "Cambios Guardados", order.Id));
    }
}
