using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialMachineryWeighingService : IIndustrialMachineryWeighingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;

    public IndustrialMachineryWeighingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<WeighingScaleTicketDto>> CreateWeighingTicketAsync(CreateWeighingScaleTicketRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialMachineryWeighingPolicy>(CurrentCompanyId);

        decimal netWeight = request.GrossWeightKg - request.TareWeightKg;
        if (netWeight <= 0)
        {
            return Result<WeighingScaleTicketDto>.Failure("El peso neto resultante debe ser estrictamente positivo.");
        }

        decimal totalAmount = (netWeight / 1000m) * request.PricePerTon;

        var entity = new WeighingScaleTicketRecord
        {
            CompanyId = CurrentCompanyId,
            TicketFolio = request.TicketFolio,
            WeighingType = request.WeighingType,
            GrossWeightKg = request.GrossWeightKg,
            TareWeightKg = request.TareWeightKg,
            NetWeightKg = netWeight,
            PricePerTon = request.PricePerTon,
            TotalAmount = totalAmount,
            ClientId = request.ClientId,
            ClientBusinessName = request.ClientBusinessName,
            VehiclePlates = request.VehiclePlates,
            DriverName = request.DriverName,
            ProductName = request.ProductName,
            ScaleTerminalCode = request.ScaleTerminalCode ?? "BASCULA-01",
            Status = "COMPLETO",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.WeighingScaleTicketRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<WeighingScaleTicketDto>.Success(MapTicket(entity));
    }

    public async Task<Result<WeighingScaleTicketDto>> GetWeighingTicketByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _dbContext.WeighingScaleTicketRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == CurrentCompanyId, cancellationToken);

        if (ticket == null)
            return Result<WeighingScaleTicketDto>.Failure($"No se encontró el ticket de báscula con ID {id}.");

        return Result<WeighingScaleTicketDto>.Success(MapTicket(ticket));
    }

    public async Task<Result<IReadOnlyList<WeighingScaleTicketDto>>> GetRecentWeighingTicketsAsync(int limit = 50, CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.WeighingScaleTicketRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == CurrentCompanyId)
            .OrderByDescending(t => t.Id)
            .Take(limit)
            .Select(t => MapTicket(t))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WeighingScaleTicketDto>>.Success(list);
    }

    public async Task<Result<MaterialCollectionOrderDto>> CreateCollectionOrderAsync(CreateMaterialCollectionOrderRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new MaterialCollectionOrder
        {
            CompanyId = CurrentCompanyId,
            CollectionFolio = request.CollectionFolio,
            ShippingOrderId = request.ShippingOrderId,
            ClientId = request.ClientId,
            ClientName = request.ClientName,
            ScheduledDate = request.ScheduledDate,
            CollectionAddress = request.CollectionAddress,
            RouteOrder = request.RouteOrder,
            EstimatedWeightKg = request.EstimatedWeightKg,
            AgreedAmount = request.AgreedAmount,
            Status = "PROGRAMADA",
            AssignedVehiclePlates = request.AssignedVehiclePlates,
            DriverName = request.DriverName,
            Observation = request.Observation,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MaterialCollectionOrders.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var itemDtos = new List<CollectionItemCargoManifestDto>();
        if (request.Items != null && request.Items.Count > 0)
        {
            foreach (var item in request.Items)
            {
                var manifestItem = new CollectionItemCargoManifest
                {
                    CompanyId = CurrentCompanyId,
                    CollectionOrderId = entity.Id,
                    SatProductCode = item.SatProductCode,
                    SatUnitCode = item.SatUnitCode,
                    ProductDescription = item.ProductDescription,
                    LoadingQuantity = item.LoadingQuantity,
                    UnloadingQuantity = item.UnloadingQuantity,
                    UnitOfMeasure = item.UnitOfMeasure,
                    StccHazardousCode = item.StccHazardousCode,
                    IsHazardousMaterial = item.IsHazardousMaterial,
                    CofeprisSectorCode = item.CofeprisSectorCode,
                    ActiveIngredientName = item.ActiveIngredientName,
                    ChemicalName = item.ChemicalName,
                    BatchNumber = item.BatchNumber,
                    ExpirationDate = item.ExpirationDate,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.CollectionItemCargoManifests.Add(manifestItem);
                itemDtos.Add(MapManifestItem(manifestItem));
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result<MaterialCollectionOrderDto>.Success(MapCollectionOrder(entity, itemDtos));
    }

    public async Task<Result<MaterialCollectionOrderDto>> GetCollectionOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.MaterialCollectionOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == CurrentCompanyId, cancellationToken);

        if (order == null)
            return Result<MaterialCollectionOrderDto>.Failure($"No se encontró la orden de recolección con ID {id}.");

        var items = await _dbContext.CollectionItemCargoManifests
            .AsNoTracking()
            .Where(m => m.CollectionOrderId == id && m.CompanyId == CurrentCompanyId)
            .Select(m => MapManifestItem(m))
            .ToListAsync(cancellationToken);

        return Result<MaterialCollectionOrderDto>.Success(MapCollectionOrder(order, items));
    }

    public async Task<Result<IReadOnlyList<MaterialCollectionOrderDto>>> GetPendingCollectionsAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _dbContext.MaterialCollectionOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == CurrentCompanyId && o.Status != "RECOLECTADA" && o.Status != "CANCELADA")
            .OrderBy(o => o.ScheduledDate)
            .ToListAsync(cancellationToken);

        var orderIds = orders.Select(o => o.Id).ToList();
        var allItems = await _dbContext.CollectionItemCargoManifests
            .AsNoTracking()
            .Where(m => orderIds.Contains(m.CollectionOrderId) && m.CompanyId == CurrentCompanyId)
            .ToListAsync(cancellationToken);

        var list = orders.Select(o =>
        {
            var items = allItems.Where(i => i.CollectionOrderId == o.Id).Select(MapManifestItem).ToList();
            return MapCollectionOrder(o, items);
        }).ToList();

        return Result<IReadOnlyList<MaterialCollectionOrderDto>>.Success(list);
    }

    public async Task<Result<bool>> CreateCollectionItemManifestAsync(int collectionOrderId, CreateCollectionItemRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.MaterialCollectionOrders
            .FirstOrDefaultAsync(o => o.Id == collectionOrderId && o.CompanyId == CurrentCompanyId, cancellationToken);

        if (order == null)
            return Result<bool>.Failure($"No existe la orden de recolección con ID {collectionOrderId}.");

        var item = new CollectionItemCargoManifest
        {
            CompanyId = CurrentCompanyId,
            CollectionOrderId = collectionOrderId,
            SatProductCode = request.SatProductCode,
            SatUnitCode = request.SatUnitCode,
            ProductDescription = request.ProductDescription,
            LoadingQuantity = request.LoadingQuantity,
            UnloadingQuantity = request.UnloadingQuantity,
            UnitOfMeasure = request.UnitOfMeasure,
            StccHazardousCode = request.StccHazardousCode,
            IsHazardousMaterial = request.IsHazardousMaterial,
            CofeprisSectorCode = request.CofeprisSectorCode,
            ActiveIngredientName = request.ActiveIngredientName,
            ChemicalName = request.ChemicalName,
            BatchNumber = request.BatchNumber,
            ExpirationDate = request.ExpirationDate,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CollectionItemCargoManifests.Add(item);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    public async Task<Result<IndustrialMachineryKpiSummaryDto>> GetKpiSummaryAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;

        var totalTonsToday = await _dbContext.WeighingScaleTicketRecords
            .Where(t => t.CompanyId == CurrentCompanyId && t.CreatedAtUtc >= today)
            .SumAsync(t => (decimal?)t.NetWeightKg, cancellationToken) ?? 0m;
        totalTonsToday /= 1000m;

        var activeCollections = await _dbContext.MaterialCollectionOrders
            .CountAsync(o => o.CompanyId == CurrentCompanyId && o.Status != "RECOLECTADA" && o.Status != "CANCELADA", cancellationToken);

        var availableMachinery = await _dbContext.IndustrialMachineryUnits
            .CountAsync(u => u.CompanyId == CurrentCompanyId && u.Status == "DISPONIBLE", cancellationToken);

        var ferryBooked = await _dbContext.FerryCrossingTransitRecords
            .CountAsync(f => f.CompanyId == CurrentCompanyId && f.Status == "RESERVADO", cancellationToken);

        var validatedCofepris = await _dbContext.CofeprisSanitaryRegulatoryProfiles
            .CountAsync(p => p.CompanyId == CurrentCompanyId && p.Status == "VALIDADO", cancellationToken);

        var kpis = new IndustrialMachineryKpiSummaryDto(
            TotalWeighingNetTonsToday: totalTonsToday,
            ActiveCollectionOrdersCount: activeCollections,
            AvailableMachineryUnitsCount: availableMachinery,
            FerryCrossingsBookedCount: ferryBooked,
            ValidatedCofeprisProfilesCount: validatedCofepris
        );

        return Result<IndustrialMachineryKpiSummaryDto>.Success(kpis);
    }

    private static WeighingScaleTicketDto MapTicket(WeighingScaleTicketRecord t) =>
        new(t.Id, t.CompanyId, t.TicketFolio, t.WeighingType, t.GrossWeightKg, t.TareWeightKg, t.NetWeightKg,
            t.PricePerTon, t.TotalAmount, t.ClientId, t.ClientBusinessName, t.VehiclePlates, t.DriverName,
            t.ProductName, t.ScaleTerminalCode, t.Status, t.Notes, t.CreatedAtUtc);

    private static MaterialCollectionOrderDto MapCollectionOrder(MaterialCollectionOrder o, List<CollectionItemCargoManifestDto> items) =>
        new(o.Id, o.CompanyId, o.CollectionFolio, o.ShippingOrderId, o.ClientId, o.ClientName, o.ScheduledDate,
            o.CollectionAddress, o.RouteOrder, o.EstimatedWeightKg, o.AgreedAmount, o.Status,
            o.AssignedVehiclePlates, o.DriverName, o.Observation, items, o.CreatedAtUtc);

    private static CollectionItemCargoManifestDto MapManifestItem(CollectionItemCargoManifest m) =>
        new(m.Id, m.CollectionOrderId, m.SatProductCode, m.SatUnitCode, m.ProductDescription,
            m.LoadingQuantity, m.UnloadingQuantity, m.UnitOfMeasure, m.StccHazardousCode, m.IsHazardousMaterial,
            m.CofeprisSectorCode, m.ActiveIngredientName, m.ChemicalName, m.BatchNumber, m.ExpirationDate, m.Status);
}
