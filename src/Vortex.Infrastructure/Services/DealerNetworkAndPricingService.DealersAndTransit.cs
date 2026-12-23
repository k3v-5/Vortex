using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DealerNetworkAndPricingService
{
    public async Task<List<AutomotiveDealerDto>> GetDealersAsync(int companyId, CancellationToken ct = default)
    {

        var dealers = await _dbContext.AutomotiveDealers
            .Where(d => (companyId == 0 || d.CompanyId == companyId) && !d.IsDeleted)
            .OrderBy(d => d.DealerCode)
            .ToListAsync(ct);

        return dealers.Select(d => new AutomotiveDealerDto(
            d.Id,
            d.CompanyId,
            d.DealerCode,
            d.Name,
            d.CommercialBrand,
            d.SatLocationCode,
            d.FullAddress,
            d.StateProvince,
            d.PostalCode,
            d.ContactPerson,
            d.PhoneNumber,
            d.EmailAddress,
            d.HasUnloadingBay,
            d.ReceivingHours,
            d.IsActive,
            d.Notes
        )).ToList();
    }

    public async Task<AutomotiveDealerDto> CreateDealerAsync(int companyId, CreateAutomotiveDealerRequest request, CancellationToken ct = default)
    {
        await _dealerValidator.ValidateAndThrowAsync(request, ct);

        var policy = _policyProvider.GetPolicy<IDealerNetworkAndPricingPolicy>(companyId);
        if (!policy.ValidateDealerRegistration(request.SatLocationCode, request.PostalCode))
        {
            throw new InvalidOperationException("La ubicación SAT o Código Postal del concesionario no cumple la política activa.");
        }

        var dealer = new AutomotiveDealer
        {
            CompanyId = companyId,
            DealerCode = request.DealerCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            CommercialBrand = request.CommercialBrand.Trim(),
            SatLocationCode = request.SatLocationCode.Trim().ToUpperInvariant(),
            FullAddress = request.FullAddress.Trim(),
            StateProvince = request.StateProvince.Trim(),
            PostalCode = request.PostalCode.Trim(),
            ContactPerson = request.ContactPerson.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            EmailAddress = request.EmailAddress.Trim(),
            HasUnloadingBay = request.HasUnloadingBay,
            ReceivingHours = request.ReceivingHours.Trim(),
            IsActive = true,
            Notes = request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DEALER_ADMIN"
        };

        _dbContext.AutomotiveDealers.Add(dealer);
        await _dbContext.SaveChangesAsync(ct);

        return new AutomotiveDealerDto(
            dealer.Id,
            dealer.CompanyId,
            dealer.DealerCode,
            dealer.Name,
            dealer.CommercialBrand,
            dealer.SatLocationCode,
            dealer.FullAddress,
            dealer.StateProvince,
            dealer.PostalCode,
            dealer.ContactPerson,
            dealer.PhoneNumber,
            dealer.EmailAddress,
            dealer.HasUnloadingBay,
            dealer.ReceivingHours,
            dealer.IsActive,
            dealer.Notes
        );
    }

    public async Task<List<DealerClientRelationshipDto>> GetDealerClientRelationshipsAsync(int companyId, int? dealerId = null, CancellationToken ct = default)
    {
        var query = _dbContext.DealerClientRelationships
            .Where(r => (companyId == 0 || r.CompanyId == companyId) && !r.IsDeleted);

        if (dealerId.HasValue && dealerId.Value > 0)
        {
            query = query.Where(r => r.DealerId == dealerId.Value);
        }

        var list = await query.OrderByDescending(r => r.Id).ToListAsync(ct);

        return list.Select(r => new DealerClientRelationshipDto(
            r.Id,
            r.CompanyId,
            r.DealerId,
            r.ClientBeneficiaryId,
            r.ClientName,
            r.OriginSatLocation,
            r.DestinationSatLocation,
            r.ContractReferenceNumber,
            r.IsPreferredDealer,
            r.IsActive,
            r.Notes
        )).ToList();
    }

    public async Task<DealerClientRelationshipDto> CreateDealerClientRelationshipAsync(int companyId, CreateDealerClientRelationshipRequest request, CancellationToken ct = default)
    {
        await _relationshipValidator.ValidateAndThrowAsync(request, ct);

        var relationship = new DealerClientRelationship
        {
            CompanyId = companyId,
            DealerId = request.DealerId,
            ClientBeneficiaryId = request.ClientBeneficiaryId,
            ClientName = request.ClientName.Trim(),
            OriginSatLocation = request.OriginSatLocation.Trim(),
            DestinationSatLocation = request.DestinationSatLocation.Trim(),
            ContractReferenceNumber = request.ContractReferenceNumber.Trim(),
            IsPreferredDealer = request.IsPreferredDealer,
            IsActive = true,
            Notes = request.Notes.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DEALER_ADMIN"
        };

        _dbContext.DealerClientRelationships.Add(relationship);
        await _dbContext.SaveChangesAsync(ct);

        return new DealerClientRelationshipDto(
            relationship.Id,
            relationship.CompanyId,
            relationship.DealerId,
            relationship.ClientBeneficiaryId,
            relationship.ClientName,
            relationship.OriginSatLocation,
            relationship.DestinationSatLocation,
            relationship.ContractReferenceNumber,
            relationship.IsPreferredDealer,
            relationship.IsActive,
            relationship.Notes
        );
    }

    public async Task<List<DealerTransitUnitDto>> GetTransitUnitsAsync(int companyId, int? dealerId = null, CancellationToken ct = default)
    {
        var query = _dbContext.DealerTransitUnits
            .Where(u => (companyId == 0 || u.CompanyId == companyId) && !u.IsDeleted);

        if (dealerId.HasValue && dealerId.Value > 0)
        {
            query = query.Where(u => u.DealerId == dealerId.Value);
        }

        var units = await query.OrderByDescending(u => u.DepartureDateUtc).ToListAsync(ct);

        return units.Select(u => new DealerTransitUnitDto(
            u.Id,
            u.CompanyId,
            u.DealerId,
            u.AssignmentOrderId,
            u.OrderFolio,
            u.VehiclePlate,
            u.VehicleEconomicNumber,
            u.TrailerEconomicNumber,
            u.DriverFullName,
            u.VinNumber,
            u.TransitStatus,
            u.DepartureDateUtc,
            u.EstimatedArrivalUtc,
            u.ActualArrivalUtc,
            u.DeliveryEvidenceSlip,
            u.DiscrepancyNotes
        )).ToList();
    }

    public async Task<DealerTransitUnitDto> RegisterTransitUnitAsync(int companyId, RegisterDealerTransitUnitRequest request, CancellationToken ct = default)
    {
        await _transitValidator.ValidateAndThrowAsync(request, ct);

        var unit = new DealerTransitUnit
        {
            CompanyId = companyId,
            DealerId = request.DealerId,
            AssignmentOrderId = request.AssignmentOrderId,
            OrderFolio = request.OrderFolio.Trim().ToUpperInvariant(),
            VehiclePlate = request.VehiclePlate.Trim().ToUpperInvariant(),
            VehicleEconomicNumber = request.VehicleEconomicNumber.Trim(),
            TrailerEconomicNumber = request.TrailerEconomicNumber.Trim(),
            DriverFullName = request.DriverFullName.Trim(),
            VinNumber = request.VinNumber.Trim().ToUpperInvariant(),
            TransitStatus = "EN_TRANSITO",
            DepartureDateUtc = DateTime.UtcNow,
            EstimatedArrivalUtc = request.EstimatedArrivalUtc ?? DateTime.UtcNow.AddHours(24),
            DeliveryEvidenceSlip = request.DeliveryEvidenceSlip.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPATCHER"
        };

        _dbContext.DealerTransitUnits.Add(unit);
        await _dbContext.SaveChangesAsync(ct);

        return new DealerTransitUnitDto(
            unit.Id,
            unit.CompanyId,
            unit.DealerId,
            unit.AssignmentOrderId,
            unit.OrderFolio,
            unit.VehiclePlate,
            unit.VehicleEconomicNumber,
            unit.TrailerEconomicNumber,
            unit.DriverFullName,
            unit.VinNumber,
            unit.TransitStatus,
            unit.DepartureDateUtc,
            unit.EstimatedArrivalUtc,
            unit.ActualArrivalUtc,
            unit.DeliveryEvidenceSlip,
            unit.DiscrepancyNotes
        );
    }

    public async Task<DealerTransitUnitDto> UpdateTransitStatusAsync(int companyId, UpdateTransitStatusRequest request, CancellationToken ct = default)
    {
        var unit = await _dbContext.DealerTransitUnits
            .FirstOrDefaultAsync(u => u.Id == request.Id && (companyId == 0 || u.CompanyId == companyId) && !u.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"No se encontró la unidad en tránsito con ID {request.Id}.");

        unit.TransitStatus = request.TransitStatus;
        if (request.ActualArrivalUtc.HasValue)
        {
            unit.ActualArrivalUtc = request.ActualArrivalUtc.Value;
        }
        else if (request.TransitStatus == "ENTREGADO")
        {
            unit.ActualArrivalUtc = DateTime.UtcNow;
        }

        if (!string.IsNullOrWhiteSpace(request.DiscrepancyNotes))
        {
            unit.DiscrepancyNotes = request.DiscrepancyNotes.Trim();
        }

        unit.UpdatedAtUtc = DateTime.UtcNow;
        unit.UpdatedBy = "DISPATCHER";

        await _dbContext.SaveChangesAsync(ct);

        return new DealerTransitUnitDto(
            unit.Id,
            unit.CompanyId,
            unit.DealerId,
            unit.AssignmentOrderId,
            unit.OrderFolio,
            unit.VehiclePlate,
            unit.VehicleEconomicNumber,
            unit.TrailerEconomicNumber,
            unit.DriverFullName,
            unit.VinNumber,
            unit.TransitStatus,
            unit.DepartureDateUtc,
            unit.EstimatedArrivalUtc,
            unit.ActualArrivalUtc,
            unit.DeliveryEvidenceSlip,
            unit.DiscrepancyNotes
        );
    }
}
