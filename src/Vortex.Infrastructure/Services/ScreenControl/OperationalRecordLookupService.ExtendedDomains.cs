using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ScreenControl;

namespace Vortex.Infrastructure.Services.ScreenControl;

public sealed partial class OperationalRecordLookupService
{
    private async Task<List<OperationalRecordItemDto>> QueryTripLogsAsync(
        int companyId, string? search, string? status, int maxRows, CancellationToken ct)
    {
        var q = _db.TripMasterLogs.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null)
        {
            q = q.Where(x =>
                x.Folio.ToLower().Contains(search) ||
                x.UnitEconomicNumber.ToLower().Contains(search) ||
                x.PrimaryOperatorName.ToLower().Contains(search) ||
                x.OriginTerminal.ToLower().Contains(search) ||
                x.DestinationTerminal.ToLower().Contains(search));
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x => new OperationalRecordItemDto(
            "trip_logs",
            $"{x.Series}-{x.Folio}",
            $"{x.OriginTerminal} -> {x.DestinationTerminal} ({x.UnitEconomicNumber})",
            x.Status,
            new Dictionary<string, string?>
            {
                ["Unit"] = x.UnitEconomicNumber,
                ["Operator"] = x.PrimaryOperatorName,
                ["TripType"] = x.TripType
            })).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryPurchaseOrdersAsync(
        int companyId, string? search, string? status, int maxRows, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.PurchaseOrders.AsNoTracking().Include(x => x.Totals).Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null)
        {
            q = q.Where(x =>
                x.Folio.ToLower().Contains(search) ||
                x.SupplierName.ToLower().Contains(search) ||
                x.WarehouseName.ToLower().Contains(search));
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?>
            {
                ["Supplier"] = x.SupplierName,
                ["Warehouse"] = x.WarehouseName,
                ["Currency"] = x.Currency
            };
            if (allowRestricted && x.Totals != null)
                fields["Total"] = x.Totals.Total.ToString("F2", CultureInfo.InvariantCulture);

            return new OperationalRecordItemDto("purchase_orders", x.Folio, x.SupplierName, x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryTiresAsync(
        int companyId, string? search, string? status, int maxRows, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.TireAssets.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (status != null) q = q.Where(x => x.ConditionStatus.ToUpper() == status);
        if (search != null)
        {
            q = q.Where(x =>
                x.TireCode.ToLower().Contains(search) ||
                x.SerialNumber.ToLower().Contains(search) ||
                x.Brand.ToLower().Contains(search) ||
                x.CurrentUnitNumber.ToLower().Contains(search));
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?>
            {
                ["Brand"] = x.Brand,
                ["Size"] = x.Size,
                ["Unit"] = x.CurrentUnitNumber,
                ["AxlePosition"] = x.AxlePosition,
                ["TreadDepthMm"] = x.CurrentTreadDepthMm.ToString("F1", CultureInfo.InvariantCulture)
            };
            if (allowRestricted)
                fields["CostPerKm"] = x.CostPerKilometer.ToString("F4", CultureInfo.InvariantCulture);

            return new OperationalRecordItemDto("tires", x.TireCode, $"{x.Brand} {x.Model} ({x.Size})", x.ConditionStatus, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryBankMovementsAsync(
        int companyId, string? search, string? status, int maxRows, bool allowPii, bool allowRestricted, CancellationToken ct)
    {
        var q = _db.BankMovements.AsNoTracking().Where(x => x.CompanyId == companyId);
        if (status != null) q = q.Where(x => x.Status.ToUpper() == status);
        if (search != null)
        {
            q = q.Where(x =>
                x.MovementFolio.ToLower().Contains(search) ||
                x.Concept.ToLower().Contains(search) ||
                x.ReferenceNumber.ToLower().Contains(search) ||
                (x.BeneficiaryOrClientName ?? "").ToLower().Contains(search));
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        return rows.Select(x =>
        {
            var fields = new Dictionary<string, string?>
            {
                ["MovementType"] = x.MovementType,
                ["Category"] = x.Category,
                ["Currency"] = x.Currency
            };
            if (allowPii && !string.IsNullOrWhiteSpace(x.BeneficiaryRfc))
                fields["Rfc"] = x.BeneficiaryRfc;
            if (allowRestricted)
                fields["Amount"] = x.Amount.ToString("F2", CultureInfo.InvariantCulture);

            return new OperationalRecordItemDto("bank_movements", x.MovementFolio, x.Concept, x.Status, fields);
        }).ToList();
    }

    private async Task<List<OperationalRecordItemDto>> QueryTripTrackingAsync(
        int companyId, string? search, string? status, int maxRows, CancellationToken ct)
    {
        var q = _db.TripTrackingControlMasters.AsNoTracking().Where(x => x.CompanyId == companyId && !x.IsDeleted);
        if (search != null)
        {
            q = q.Where(x =>
                x.Folio.ToLower().Contains(search) ||
                x.AssignmentOrderFolio.ToLower().Contains(search) ||
                x.VehicleEconomicNumber.ToLower().Contains(search) ||
                x.EmployeeFullName.ToLower().Contains(search) ||
                x.OriginCity.ToLower().Contains(search) ||
                x.DestinationCity.ToLower().Contains(search));
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(maxRows).ToListAsync(ct);
        if (status != null)
        {
            rows = rows.Where(x => x.Status.ToString().Equals(status, System.StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return rows.Select(x => new OperationalRecordItemDto(
            "trip_tracking",
            x.Folio,
            $"{x.OriginCity} -> {x.DestinationCity} ({x.VehicleEconomicNumber})",
            x.Status.ToString(),
            new Dictionary<string, string?>
            {
                ["AssignmentOrder"] = x.AssignmentOrderFolio,
                ["Unit"] = x.VehicleEconomicNumber,
                ["Operator"] = x.EmployeeFullName,
                ["LastLocation"] = x.LastLocationDescription,
                ["DelayMinutes"] = x.DelayMinutes.ToString(CultureInfo.InvariantCulture)
            })).ToList();
    }
}
