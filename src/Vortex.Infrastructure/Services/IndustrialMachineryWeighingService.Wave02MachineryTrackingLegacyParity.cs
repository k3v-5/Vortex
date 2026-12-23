using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialMachineryWeighingService
{
    public async Task<Result<MachineryTrackingReportWave02Dto>> QueryMachineryTrackingReportWave02Async(
        int companyId,
        string? orderFolio = null,
        string? unitCode = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<MachineryTrackingReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var units = await _dbContext.IndustrialMachineryUnits
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.CompanyId == companyId)
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        var orders = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId)
            .ToDictionaryAsync(o => o.Id, cancellationToken);

        var query = _dbContext.MachineryWorkOrderTasks
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(t => t.WorkDate >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(t => t.WorkDate <= e);
        }

        var rows = await query.OrderByDescending(t => t.WorkDate).ThenByDescending(t => t.Id).ToListAsync(cancellationToken);

        var items = rows.Select(t =>
        {
            units.TryGetValue(t.MachineryUnitId, out var u);
            CustomerFreightOrder? o = null;
            if (t.ShippingOrderId.HasValue)
                orders.TryGetValue(t.ShippingOrderId.Value, out o);

            return new MachineryTrackingTaskItemWave02Dto(
                t.Id,
                t.MachineryUnitId,
                u?.EconomicNumber ?? string.Empty,
                u?.MachineryType ?? string.Empty,
                t.ShippingOrderId,
                o?.Folio,
                t.TaskCode,
                t.TaskDescription,
                t.WorkDate,
                t.InitialHourMeter,
                t.FinalHourMeter,
                t.TotalHoursWorked,
                t.HourlyRate,
                t.SubtotalAmount,
                t.OperatorEmployeeId,
                t.OperatorName,
                t.Status);
        }).Where(i =>
            (string.IsNullOrWhiteSpace(orderFolio)
                || (!string.IsNullOrWhiteSpace(i.OrderFolio) && i.OrderFolio.Contains(orderFolio.Trim(), StringComparison.OrdinalIgnoreCase)))
            && (string.IsNullOrWhiteSpace(unitCode)
                || i.EconomicNumber.Contains(unitCode.Trim(), StringComparison.OrdinalIgnoreCase)))
            .ToList();

        return Result<MachineryTrackingReportWave02Dto>.Success(
            new MachineryTrackingReportWave02Dto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalHoursWorked),
                items.Sum(i => i.SubtotalAmount),
                items));
    }

    public async Task<Result<MachineryTrackingTaskItemWave02Dto>> SaveMachineryDayTaskWave02Async(
        int companyId,
        SaveMachineryDayTaskWave02Request request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || request.MachineryUnitId <= 0 || string.IsNullOrWhiteSpace(request.TaskCode)
            || request.InitialHourMeter < 0m || request.FinalHourMeter < request.InitialHourMeter)
        {
            return Result<MachineryTrackingTaskItemWave02Dto>.Failure("Favor de llenar todos los datos.", "VALIDATION_ERROR");
        }

        var unit = await _dbContext.IndustrialMachineryUnits
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == request.MachineryUnitId, cancellationToken);

        if (unit is null)
            return Result<MachineryTrackingTaskItemWave02Dto>.Failure("Favor de llenar todos los datos.", "NOT_FOUND");

        var hours = request.FinalHourMeter - request.InitialHourMeter;
        var rate = request.HourlyRate > 0m ? request.HourlyRate : unit.HourlyRentalRate;
        var subtotal = Math.Round(hours * rate, 2);
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        var entity = new MachineryWorkOrderTask
        {
            CompanyId = companyId,
            MachineryUnitId = unit.Id,
            ShippingOrderId = request.ShippingOrderId,
            TaskCode = request.TaskCode.Trim(),
            TaskDescription = request.TaskDescription ?? string.Empty,
            WorkDate = DateTime.SpecifyKind(request.WorkDate, DateTimeKind.Utc),
            InitialHourMeter = request.InitialHourMeter,
            FinalHourMeter = request.FinalHourMeter,
            TotalHoursWorked = hours,
            HourlyRate = rate,
            SubtotalAmount = subtotal,
            OperatorEmployeeId = request.OperatorEmployeeId,
            OperatorName = request.OperatorName ?? string.Empty,
            Status = "REGISTRADA",
            SupervisorNotes = request.SupervisorNotes,
            CreatedBy = user,
            CreatedAtUtc = now
        };

        _dbContext.MachineryWorkOrderTasks.Add(entity);
        if (request.FinalHourMeter > unit.CurrentHourMeter)
        {
            unit.CurrentHourMeter = request.FinalHourMeter;
            unit.UpdatedBy = user;
            unit.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MachineryTrackingTaskItemWave02Dto>.Success(
            new MachineryTrackingTaskItemWave02Dto(
                entity.Id,
                unit.Id,
                unit.EconomicNumber,
                unit.MachineryType,
                entity.ShippingOrderId,
                null,
                entity.TaskCode,
                entity.TaskDescription,
                entity.WorkDate,
                entity.InitialHourMeter,
                entity.FinalHourMeter,
                entity.TotalHoursWorked,
                entity.HourlyRate,
                entity.SubtotalAmount,
                entity.OperatorEmployeeId,
                entity.OperatorName,
                entity.Status));
    }

    public async Task<Result<string>> DeleteMachineryDayTaskWave02Async(
        int companyId,
        int taskId,
        string? performedBy = null,
        CancellationToken cancellationToken = default)
    {
        var task = await _dbContext.MachineryWorkOrderTasks
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == taskId, cancellationToken);

        if (task is null)
            return Result<string>.Failure("Tarea no encontrada.", "NOT_FOUND");

        task.IsDeleted = true;
        task.DeletedAtUtc = DateTime.UtcNow;
        task.DeletedBy = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Tarea eliminada correctamente.");
    }

    public async Task<Result<MachineryOperationalCloseWave02Response>> CloseMachineryOrderOperationallyWave02Async(
        int companyId,
        MachineryOperationalCloseWave02Request request,
        CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return Result<MachineryOperationalCloseWave02Response>.Failure("Pedido no encontrado.", "NOT_FOUND");

        if (order.CustomerId <= 0 || string.IsNullOrWhiteSpace(order.CustomerName))
            return Result<MachineryOperationalCloseWave02Response>.Failure("Favor de configurar el cliente para facturar.", "VALIDATION_ERROR");

        var tasksSubtotal = await _dbContext.MachineryWorkOrderTasks
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.ShippingOrderId == order.Id)
            .SumAsync(t => t.SubtotalAmount, cancellationToken);

        var subtotal = tasksSubtotal > 0m ? tasksSubtotal : order.FreightRateAmount;
        var vat = Math.Round(subtotal * 0.16m, 2);
        var total = subtotal + vat;
        var serie = string.IsNullOrWhiteSpace(request.InvoiceSeries) ? "MAQ" : request.InvoiceSeries.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;
        var folio = $"{serie}-{order.Id}-{now:HHmmssfff}";
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|{folio}|{total}|{now:O}");

        var invoice = new FreightInvoice
        {
            CompanyId = companyId,
            Serie = serie,
            Folio = folio,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            CustomerRfc = "XAXX010101000",
            CustomerTaxRegime = "601",
            CustomerZipCode = "01000",
            CfdiUse = "G03",
            PaymentMethod = "PPD",
            PaymentForm = "99",
            Currency = "MXN",
            ExchangeRate = 1m,
            Subtotal = subtotal,
            VatRate = 16m,
            VatAmount = vat,
            TotalAmount = total,
            Status = FreightInvoiceStatus.Draft,
            SecurityHashSha256 = hash,
            CreatedBy = user,
            CreatedAtUtc = now
        };
        _dbContext.FreightInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(cancellationToken);

        order.InvoiceFolio = invoice.Folio;
        order.Status = FreightOrderStatus.Facturado;
        order.UpdatedBy = user;
        order.UpdatedAtUtc = now;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MachineryOperationalCloseWave02Response>.Success(
            new MachineryOperationalCloseWave02Response(
                order.Id,
                invoice.Id,
                invoice.Folio,
                subtotal,
                total,
                $"Cierre operativo exitoso! Se ha creado la factura: {invoice.Folio}"));
    }

    public async Task<Result<ReopenMachineryOrderWave02Response>> ReopenMachineryOrderWave02Async(
        int companyId,
        ReopenMachineryOrderWave02Request request,
        CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return Result<ReopenMachineryOrderWave02Response>.Failure("Pedido no encontrado.", "NOT_FOUND");

        if (string.IsNullOrWhiteSpace(order.InvoiceFolio))
            return Result<ReopenMachineryOrderWave02Response>.Failure("El pedido no tiene factura relacionada.", "VALIDATION_ERROR");

        var invoice = await _dbContext.FreightInvoices
            .IgnoreQueryFilters()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.Folio == order.InvoiceFolio && i.Status != FreightInvoiceStatus.Cancelled)
            .OrderByDescending(i => i.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (invoice is not null && (invoice.Status == FreightInvoiceStatus.Stamped || !string.IsNullOrWhiteSpace(invoice.FiscalUuid)))
            return Result<ReopenMachineryOrderWave02Response>.Failure("El pedido ha sido timbrado, no es posible reabrirlo.", "VALIDATION_ERROR");

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        if (invoice is not null)
        {
            invoice.Status = FreightInvoiceStatus.Cancelled;
            invoice.CancelledAtUtc = now;
            invoice.CancelledByUser = user;
            invoice.UpdatedBy = user;
            invoice.UpdatedAtUtc = now;
        }

        order.InvoiceFolio = string.Empty;
        order.InvoiceUuid = string.Empty;
        order.Status = FreightOrderStatus.EnTransito;
        order.UpdatedBy = user;
        order.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ReopenMachineryOrderWave02Response>.Success(
            new ReopenMachineryOrderWave02Response(order.Id, order.Folio, order.Status.ToString(), "Pedido reabierto correctamente."));
    }
}
