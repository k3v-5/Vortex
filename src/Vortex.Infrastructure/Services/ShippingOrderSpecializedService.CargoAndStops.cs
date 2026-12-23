using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderSpecializedService
{
    public async Task<List<ShippingOrderSpecializedProductDto>> GetOrderProductsAsync(int companyId, int shippingOrderId, CancellationToken ct = default)
    {

        var query = _dbContext.ShippingOrderSpecializedProducts
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (shippingOrderId > 0)
        {
            query = query.Where(p => p.ShippingOrderId == shippingOrderId);
        }

        var products = await query.OrderBy(p => p.Id).ToListAsync(ct);

        var productIds = products.Select(p => p.Id).ToList();
        var cofeprisList = await _dbContext.CofeprisSanitarySectorDetails
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && productIds.Contains(c.ProductId))
            .ToListAsync(ct);

        var internationalList = await _dbContext.InternationalBondedCargoDetails
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && productIds.Contains(i.ProductId))
            .ToListAsync(ct);

        var tankerList = await _dbContext.SpecializedTankerCargoDetails
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && productIds.Contains(t.ProductId))
            .ToListAsync(ct);

        return products.Select(p =>
        {
            var cof = cofeprisList.FirstOrDefault(c => c.ProductId == p.Id);
            var inter = internationalList.FirstOrDefault(i => i.ProductId == p.Id);
            var tanker = tankerList.FirstOrDefault(t => t.ProductId == p.Id);

            return new ShippingOrderSpecializedProductDto(
                p.Id,
                p.CompanyId,
                p.ShippingOrderId,
                p.ProductName,
                p.SatProductCode,
                p.TariffFraction,
                p.Quantity,
                p.UnitOfMeasure,
                p.GrossWeightKg,
                p.NetWeightKg,
                p.PackagingType,
                p.IsHazardousMaterial,
                p.HazardousMaterialCode,
                p.CargoSector,
                cof != null ? new CofeprisSanitarySectorDetailDto(
                    cof.Id, cof.CompanyId, cof.ShippingOrderId, cof.ProductId,
                    cof.SanitaryRegistrationNumber, cof.BatchNumber, cof.ExpirationDate,
                    cof.RequiredTemperatureMinC, cof.RequiredTemperatureMaxC,
                    cof.PharmaceuticalForm, cof.IssuingLaboratory, cof.RequiresArmedEscort
                ) : null,
                inter != null ? new InternationalBondedCargoDetailDto(
                    inter.Id, inter.CompanyId, inter.ShippingOrderId, inter.ProductId,
                    inter.CustomsDeclarationNumber, inter.CustomsOfficeCode,
                    inter.CustomsBrokerPatent, inter.CustomsRegimeCode,
                    inter.CountryOfOrigin, inter.DeclaredCustomsValueUsd, inter.UsCustomsManifestUuid
                ) : null,
                tanker != null ? new SpecializedTankerCargoDetailDto(
                    tanker.Id, tanker.CompanyId, tanker.ShippingOrderId, tanker.ProductId,
                    tanker.TankerType, tanker.CompartmentCount, tanker.VaporPressurePsi,
                    tanker.WashCertificateFolio, tanker.WashCertificateDateUtc,
                    tanker.WashingStationName, tanker.DomeSecuritySeal1,
                    tanker.DischargeValveSecuritySeal, tanker.IsFoodGradeCertified
                ) : null
            );
        }).ToList();
    }

    public async Task<ShippingOrderSpecializedProductDto> AddSpecializedProductAsync(int companyId, AddSpecializedProductRequest request, CancellationToken ct = default)
    {
        var product = new ShippingOrderSpecializedProduct
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            ProductName = request.ProductName,
            SatProductCode = request.SatProductCode,
            TariffFraction = request.TariffFraction,
            Quantity = request.Quantity,
            UnitOfMeasure = request.UnitOfMeasure,
            GrossWeightKg = request.GrossWeightKg,
            NetWeightKg = request.NetWeightKg,
            PackagingType = request.PackagingType,
            IsHazardousMaterial = request.IsHazardousMaterial,
            HazardousMaterialCode = request.HazardousMaterialCode,
            CargoSector = request.CargoSector,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERATIONS"
        };

        _dbContext.ShippingOrderSpecializedProducts.Add(product);
        await _dbContext.SaveChangesAsync(ct);

        return new ShippingOrderSpecializedProductDto(
            product.Id,
            product.CompanyId,
            product.ShippingOrderId,
            product.ProductName,
            product.SatProductCode,
            product.TariffFraction,
            product.Quantity,
            product.UnitOfMeasure,
            product.GrossWeightKg,
            product.NetWeightKg,
            product.PackagingType,
            product.IsHazardousMaterial,
            product.HazardousMaterialCode,
            product.CargoSector,
            null,
            null,
            null
        );
    }

    public async Task<CofeprisSanitarySectorDetailDto> RegisterCofeprisDetailAsync(int companyId, RegisterCofeprisDetailRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IShippingOrderPricingPolicy>(companyId);

        var entity = new CofeprisSanitarySectorDetail
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            ProductId = request.ProductId,
            SanitaryRegistrationNumber = request.SanitaryRegistrationNumber,
            BatchNumber = request.BatchNumber,
            ExpirationDate = request.ExpirationDate,
            RequiredTemperatureMinC = request.RequiredTemperatureMinC,
            RequiredTemperatureMaxC = request.RequiredTemperatureMaxC,
            PharmaceuticalForm = request.PharmaceuticalForm,
            IssuingLaboratory = request.IssuingLaboratory,
            RequiresArmedEscort = request.RequiresArmedEscort,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "REGULATORY_AUDIT"
        };

        var (isValid, reason) = policy.ValidateCofeprisCargo(entity);
        if (!isValid)
        {
            _logger.LogWarning("Alerta COFEPRIS: {Reason}", reason);
        }

        _dbContext.CofeprisSanitarySectorDetails.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new CofeprisSanitarySectorDetailDto(
            entity.Id,
            entity.CompanyId,
            entity.ShippingOrderId,
            entity.ProductId,
            entity.SanitaryRegistrationNumber,
            entity.BatchNumber,
            entity.ExpirationDate,
            entity.RequiredTemperatureMinC,
            entity.RequiredTemperatureMaxC,
            entity.PharmaceuticalForm,
            entity.IssuingLaboratory,
            entity.RequiresArmedEscort
        );
    }

    public async Task<InternationalBondedCargoDetailDto> RegisterInternationalCargoAsync(int companyId, RegisterInternationalCargoRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IShippingOrderPricingPolicy>(companyId);

        var entity = new InternationalBondedCargoDetail
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            ProductId = request.ProductId,
            CustomsDeclarationNumber = request.CustomsDeclarationNumber,
            CustomsOfficeCode = request.CustomsOfficeCode,
            CustomsBrokerPatent = request.CustomsBrokerPatent,
            CustomsRegimeCode = request.CustomsRegimeCode,
            CountryOfOrigin = request.CountryOfOrigin,
            DeclaredCustomsValueUsd = request.DeclaredCustomsValueUsd,
            UsCustomsManifestUuid = request.UsCustomsManifestUuid,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "CUSTOMS_DISPATCH"
        };

        var (isValid, reason) = policy.ValidateInternationalBondedCargo(entity);
        if (!isValid)
        {
            _logger.LogWarning("Alerta Aduanal: {Reason}", reason);
        }

        _dbContext.InternationalBondedCargoDetails.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new InternationalBondedCargoDetailDto(
            entity.Id,
            entity.CompanyId,
            entity.ShippingOrderId,
            entity.ProductId,
            entity.CustomsDeclarationNumber,
            entity.CustomsOfficeCode,
            entity.CustomsBrokerPatent,
            entity.CustomsRegimeCode,
            entity.CountryOfOrigin,
            entity.DeclaredCustomsValueUsd,
            entity.UsCustomsManifestUuid
        );
    }

    public async Task<SpecializedTankerCargoDetailDto> RegisterTankerDetailAsync(int companyId, RegisterTankerDetailRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IShippingOrderPricingPolicy>(companyId);

        var entity = new SpecializedTankerCargoDetail
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            ProductId = request.ProductId,
            TankerType = request.TankerType,
            CompartmentCount = request.CompartmentCount,
            VaporPressurePsi = request.VaporPressurePsi,
            WashCertificateFolio = request.WashCertificateFolio,
            WashCertificateDateUtc = request.WashCertificateDateUtc,
            WashingStationName = request.WashingStationName,
            DomeSecuritySeal1 = request.DomeSecuritySeal1,
            DischargeValveSecuritySeal = request.DischargeValveSecuritySeal,
            IsFoodGradeCertified = request.IsFoodGradeCertified,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TANKER_OPERATIONS"
        };

        bool washValid = policy.IsTankerWashCertificateValid(entity.WashCertificateDateUtc, DateTime.UtcNow);
        if (!washValid)
        {
            _logger.LogWarning("Certificado de lavado vencido para pipa {Folio}", entity.WashCertificateFolio);
        }

        _dbContext.SpecializedTankerCargoDetails.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new SpecializedTankerCargoDetailDto(
            entity.Id,
            entity.CompanyId,
            entity.ShippingOrderId,
            entity.ProductId,
            entity.TankerType,
            entity.CompartmentCount,
            entity.VaporPressurePsi,
            entity.WashCertificateFolio,
            entity.WashCertificateDateUtc,
            entity.WashingStationName,
            entity.DomeSecuritySeal1,
            entity.DischargeValveSecuritySeal,
            entity.IsFoodGradeCertified
        );
    }

    public async Task<List<OrderPickupStopDto>> GetOrderPickupStopsAsync(int companyId, int shippingOrderId, CancellationToken ct = default)
    {

        var query = _dbContext.OrderPickupStops
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId);

        if (shippingOrderId > 0)
        {
            query = query.Where(s => s.ShippingOrderId == shippingOrderId);
        }

        var stops = await query.OrderBy(s => s.SequenceNumber).ToListAsync(ct);
        var stopIds = stops.Select(s => s.Id).ToList();

        var products = await _dbContext.OrderPickupProductItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && stopIds.Contains(p.PickupStopId))
            .ToListAsync(ct);

        return stops.Select(s => new OrderPickupStopDto(
            s.Id,
            s.CompanyId,
            s.ShippingOrderId,
            s.SequenceNumber,
            s.FacilityName,
            s.Address,
            s.PostalCode,
            s.City,
            s.State,
            s.ScheduledPickupDateUtc,
            s.ActualPickupDateUtc,
            s.ContactPerson,
            s.ContactPhone,
            s.StopStatus,
            s.Notes,
            products.Where(p => p.PickupStopId == s.Id).Select(p => new OrderPickupProductItemDto(
                p.Id,
                p.PickupStopId,
                p.ProductId,
                p.PickedUpQuantity,
                p.PickedUpWeightKg,
                p.SealNumber,
                p.ReceptionEvidenceFolio
            )).ToList()
        )).ToList();
    }

    public async Task<OrderPickupStopDto> AddPickupStopAsync(int companyId, AddPickupStopRequest request, CancellationToken ct = default)
    {
        var stop = new OrderPickupStop
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            SequenceNumber = request.SequenceNumber,
            FacilityName = request.FacilityName,
            Address = request.Address,
            PostalCode = request.PostalCode,
            City = request.City,
            State = request.State,
            ScheduledPickupDateUtc = request.ScheduledPickupDateUtc,
            ContactPerson = request.ContactPerson,
            ContactPhone = request.ContactPhone,
            StopStatus = "PENDING",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPATCH"
        };

        _dbContext.OrderPickupStops.Add(stop);
        await _dbContext.SaveChangesAsync(ct);

        return new OrderPickupStopDto(
            stop.Id,
            stop.CompanyId,
            stop.ShippingOrderId,
            stop.SequenceNumber,
            stop.FacilityName,
            stop.Address,
            stop.PostalCode,
            stop.City,
            stop.State,
            stop.ScheduledPickupDateUtc,
            stop.ActualPickupDateUtc,
            stop.ContactPerson,
            stop.ContactPhone,
            stop.StopStatus,
            stop.Notes,
            new List<OrderPickupProductItemDto>()
        );
    }
}
