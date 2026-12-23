using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EquipmentChecklistService
{
    public async Task<Result<IReadOnlyList<YardContainerInventoryDto>>> GetContainersAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var containers = await _dbContext.YardContainerInventories
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderByDescending(c => c.EntryDateUtc)
            .Select(c => new YardContainerInventoryDto(
                c.Id,
                c.CompanyId,
                c.ContainerNumber,
                c.ContainerType,
                c.ShippingLineOwner,
                c.EntryDateUtc,
                c.EntryCondition,
                c.HasStructuralDamage,
                c.DamageDescription,
                c.YardBayLocation,
                c.Status,
                c.InspectedBy
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<YardContainerInventoryDto>>.Success(containers);
    }

    public async Task<Result<YardContainerInventoryDto>> CreateContainerAsync(int companyId, CreateYardContainerInventoryRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.YardContainerInventories
            .AnyAsync(c => c.CompanyId == companyId && c.ContainerNumber == request.ContainerNumber && !c.IsDeleted, cancellationToken);

        if (exists)
            return Result<YardContainerInventoryDto>.Failure("DUPLICATE_CODE", $"El contenedor con matrícula {request.ContainerNumber} ya se encuentra registrado en el patio.");

        var container = new YardContainerInventory
        {
            CompanyId = companyId,
            ContainerNumber = request.ContainerNumber,
            ContainerType = request.ContainerType,
            ShippingLineOwner = request.ShippingLineOwner,
            EntryDateUtc = DateTime.UtcNow,
            EntryCondition = request.EntryCondition,
            HasStructuralDamage = request.HasStructuralDamage,
            DamageDescription = request.DamageDescription,
            YardBayLocation = request.YardBayLocation,
            Status = "AVAILABLE",
            InspectedBy = request.InspectedBy
        };

        _dbContext.YardContainerInventories.Add(container);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new YardContainerInventoryDto(
            container.Id,
            container.CompanyId,
            container.ContainerNumber,
            container.ContainerType,
            container.ShippingLineOwner,
            container.EntryDateUtc,
            container.EntryCondition,
            container.HasStructuralDamage,
            container.DamageDescription,
            container.YardBayLocation,
            container.Status,
            container.InspectedBy
        );

        return Result<YardContainerInventoryDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<ServiceRequestTicketDto>>> GetServiceRequestsAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var requests = await _dbContext.ServiceRequestTickets
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderByDescending(s => s.RequestDateUtc)
            .Select(s => new ServiceRequestTicketDto(
                s.Id,
                s.CompanyId,
                s.Folio,
                s.EquipmentEconomicNumber,
                s.ServiceCategory,
                s.FailureDescription,
                s.ReportedBy,
                s.RequestDateUtc,
                s.Priority,
                s.Status,
                s.CurrentLocationOrKm,
                s.LinkedWorkOrderId
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ServiceRequestTicketDto>>.Success(requests);
    }

    public async Task<Result<ServiceRequestTicketDto>> CreateServiceRequestAsync(int companyId, CreateServiceRequestTicketRequest request, CancellationToken cancellationToken = default)
    {
        var count = await _dbContext.ServiceRequestTickets
            .CountAsync(s => s.CompanyId == companyId, cancellationToken);

        var folio = $"SRQ-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var ticket = new ServiceRequestTicket
        {
            CompanyId = companyId,
            Folio = folio,
            EquipmentEconomicNumber = request.EquipmentEconomicNumber,
            ServiceCategory = request.ServiceCategory,
            FailureDescription = request.FailureDescription,
            ReportedBy = request.ReportedBy,
            RequestDateUtc = DateTime.UtcNow,
            Priority = request.Priority,
            Status = "PENDING",
            CurrentLocationOrKm = request.CurrentLocationOrKm
        };

        _dbContext.ServiceRequestTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new ServiceRequestTicketDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.Folio,
            ticket.EquipmentEconomicNumber,
            ticket.ServiceCategory,
            ticket.FailureDescription,
            ticket.ReportedBy,
            ticket.RequestDateUtc,
            ticket.Priority,
            ticket.Status,
            ticket.CurrentLocationOrKm,
            ticket.LinkedWorkOrderId
        );

        return Result<ServiceRequestTicketDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<AssemblyPreparationBundleDto>>> GetAssemblyBundlesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var bundles = await _dbContext.AssemblyPreparationBundles
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.BundleCode)
            .Select(b => new AssemblyPreparationBundleDto(
                b.Id,
                b.CompanyId,
                b.BundleCode,
                b.Name,
                b.ComponentType,
                b.TotalCostMxn,
                b.PiecesCount,
                b.Status,
                b.PreparedByTechnician,
                b.PreparedDateUtc,
                b.TechnicalSpecifications
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<AssemblyPreparationBundleDto>>.Success(bundles);
    }

    public async Task<Result<AssemblyPreparationBundleDto>> CreateAssemblyBundleAsync(int companyId, CreateAssemblyPreparationBundleRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.AssemblyPreparationBundles
            .AnyAsync(b => b.CompanyId == companyId && b.BundleCode == request.BundleCode && !b.IsDeleted, cancellationToken);

        if (exists)
            return Result<AssemblyPreparationBundleDto>.Failure("DUPLICATE_CODE", $"El código de ensamble {request.BundleCode} ya existe.");

        var bundle = new AssemblyPreparationBundle
        {
            CompanyId = companyId,
            BundleCode = request.BundleCode,
            Name = request.Name,
            ComponentType = request.ComponentType,
            TotalCostMxn = request.TotalCostMxn,
            PiecesCount = request.PiecesCount,
            Status = "READY_FOR_INSTALL",
            PreparedByTechnician = request.PreparedByTechnician,
            PreparedDateUtc = DateTime.UtcNow,
            TechnicalSpecifications = request.TechnicalSpecifications
        };

        _dbContext.AssemblyPreparationBundles.Add(bundle);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new AssemblyPreparationBundleDto(
            bundle.Id,
            bundle.CompanyId,
            bundle.BundleCode,
            bundle.Name,
            bundle.ComponentType,
            bundle.TotalCostMxn,
            bundle.PiecesCount,
            bundle.Status,
            bundle.PreparedByTechnician,
            bundle.PreparedDateUtc,
            bundle.TechnicalSpecifications
        );

        return Result<AssemblyPreparationBundleDto>.Success(dto);
    }
}
