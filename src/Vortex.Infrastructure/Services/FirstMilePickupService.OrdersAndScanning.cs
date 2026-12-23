using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FirstMilePickupService
{
    public async Task<Result<FirstMilePickupOrderDto>> CreatePickupOrderAsync(CreateFirstMilePickupOrderDto dto, CancellationToken ct = default)
    {
        var exists = await _context.FirstMilePickupOrders
            .AnyAsync(x => x.CompanyId == dto.CompanyId && x.PickupFolio == dto.PickupFolio, ct);

        if (exists)
            return Result<FirstMilePickupOrderDto>.Failure($"Ya existe una orden de recolección con el folio {dto.PickupFolio}.");

        var policy = _policyProvider.GetPolicy<IFirstMilePickupPolicy>(dto.CompanyId);

        var order = new FirstMilePickupOrder
        {
            CompanyId = dto.CompanyId,
            PickupFolio = dto.PickupFolio,
            OrderId = dto.OrderId,
            CustomerId = dto.CustomerId,
            CustomerRfc = dto.CustomerRfc,
            CustomerBusinessName = dto.CustomerBusinessName,
            OriginLocationCode = dto.OriginLocationCode,
            OriginAddress = dto.OriginAddress,
            ContactPerson = dto.ContactPerson,
            ContactPhone = dto.ContactPhone,
            ScheduledPickupDateUtc = dto.ScheduledPickupDateUtc,
            TimeWindowStart = dto.TimeWindowStart,
            TimeWindowEnd = dto.TimeWindowEnd,
            Status = FirstMilePickupStatus.Scheduled,
            AssignedDriverEmployeeId = dto.AssignedDriverEmployeeId,
            AssignedDriverName = dto.AssignedDriverName,
            AssignedTractorEconomicNumber = dto.AssignedTractorEconomicNumber,
            ServiceAgreedAmount = dto.ServiceAgreedAmount,
            Currency = dto.Currency ?? "MXN",
            GeneralNotes = dto.GeneralNotes,
            CreatedBy = "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        decimal totalGrossWeight = 0m;
        decimal totalVolumetricWeight = 0m;

        foreach (var p in dto.Packages)
        {
            var volWeight = policy.CalculateVolumetricWeight(p.LengthCm, p.WidthCm, p.HeightCm);
            var billableWeight = policy.CalculateBillableWeight(p.GrossWeightKg, volWeight);

            totalGrossWeight += p.GrossWeightKg;
            totalVolumetricWeight += volWeight;

            order.Packages.Add(new PickupWaybillPackageItem
            {
                WaybillTrackingCode = p.WaybillTrackingCode,
                ProductDescription = p.ProductDescription,
                PackagingTypeCode = p.PackagingTypeCode,
                QuantityPieces = p.QuantityPieces,
                GrossWeightKg = p.GrossWeightKg,
                LengthCm = p.LengthCm,
                WidthCm = p.WidthCm,
                HeightCm = p.HeightCm,
                VolumetricWeightKg = volWeight,
                BillableWeightKg = billableWeight,
                SatProductServiceCode = p.SatProductServiceCode,
                IsHazardousMaterial = p.IsHazardousMaterial,
                UnHazardousCode = p.UnHazardousCode,
                DeclaredCommercialValue = p.DeclaredCommercialValue,
                IsScannedAtPickup = false,
                BarcodeToken = $"BC-{p.WaybillTrackingCode}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        order.TotalPackagesCount = order.Packages.Count;
        order.TotalGrossWeightKg = totalGrossWeight;
        order.TotalVolumetricWeightKg = totalVolumetricWeight;

        _context.FirstMilePickupOrders.Add(order);
        await _context.SaveChangesAsync(ct);

        return Result<FirstMilePickupOrderDto>.Success(MapToOrderDto(order));
    }

    public async Task<Result<FirstMilePickupOrderDto>> ScanPackageAtPickupAsync(int packageId, int companyId, string scannedByUser, CancellationToken ct = default)
    {
        var package = await _context.PickupWaybillPackageItems
            .Include(p => p.FirstMilePickupOrder)
            .FirstOrDefaultAsync(p => p.Id == packageId && p.FirstMilePickupOrder!.CompanyId == companyId, ct);

        if (package == null)
            return Result<FirstMilePickupOrderDto>.Failure("No se encontró el paquete o bulto especificado.");

        package.IsScannedAtPickup = true;
        package.ScannedAtPickupDateUtc = DateTime.UtcNow;
        package.UpdatedBy = scannedByUser;
        package.UpdatedAtUtc = DateTime.UtcNow;

        var order = package.FirstMilePickupOrder!;
        if (order.Status == FirstMilePickupStatus.Scheduled || order.Status == FirstMilePickupStatus.EnRouteToOrigin)
        {
            order.Status = FirstMilePickupStatus.AtOriginLoading;
            if (!order.ActualArrivalDateUtc.HasValue)
                order.ActualArrivalDateUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);

        return await GetPickupOrderByIdAsync(order.Id, companyId, ct);
    }

    public async Task<Result<FirstMilePickupOrderDto>> CompletePickupOrderAsync(CompletePickupOrderDto dto, int companyId, CancellationToken ct = default)
    {
        var order = await _context.FirstMilePickupOrders
            .Include(x => x.Packages)
            .Include(x => x.Incidents)
            .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId, ct);

        if (order == null)
            return Result<FirstMilePickupOrderDto>.Failure("No se encontró la orden de recolección especificada.");

        if (order.Status == FirstMilePickupStatus.Completed)
            return Result<FirstMilePickupOrderDto>.Failure("La orden de recolección ya se encuentra completada.");

        var policy = _policyProvider.GetPolicy<IFirstMilePickupPolicy>(companyId);
        if (!policy.CanFinalizePickup(order, out var reason))
            return Result<FirstMilePickupOrderDto>.Failure(reason);

        order.Status = FirstMilePickupStatus.Completed;
        order.ActualDepartureDateUtc = dto.ActualDepartureDateUtc;
        order.ReceiverSignatureName = dto.ReceiverSignatureName;
        order.DigitalProofOfDeliveryPodToken = dto.DigitalProofOfDeliveryPodToken;
        order.UpdatedBy = dto.CompletedByUser;
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<FirstMilePickupOrderDto>.Success(MapToOrderDto(order));
    }

    public async Task<Result<FirstMilePickupOrderDto>> CancelPickupOrderAsync(int id, int companyId, string cancelledByUser, string reason, CancellationToken ct = default)
    {
        var order = await _context.FirstMilePickupOrders
            .Include(x => x.Packages)
            .Include(x => x.Incidents)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (order == null)
            return Result<FirstMilePickupOrderDto>.Failure("No se encontró la orden de recolección especificada.");

        if (order.Status == FirstMilePickupStatus.Completed)
            return Result<FirstMilePickupOrderDto>.Failure("No se puede cancelar una orden de recolección completada.");

        order.Status = FirstMilePickupStatus.Cancelled;
        order.GeneralNotes = $"{order.GeneralNotes} [Cancelada por {cancelledByUser}: {reason}]";
        order.UpdatedBy = cancelledByUser;
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<FirstMilePickupOrderDto>.Success(MapToOrderDto(order));
    }
}
