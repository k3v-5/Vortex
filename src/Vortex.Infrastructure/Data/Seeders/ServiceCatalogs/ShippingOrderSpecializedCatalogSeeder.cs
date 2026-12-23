using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class ShippingOrderSpecializedCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.ShippingOrderPricingItems.AnyAsync(p => p.CompanyId == companyId, ct))
            return;

        dbContext.ShippingOrderPricingItems.AddRange(
            new ShippingOrderPricingItem
            {
                CompanyId = companyId,
                ShippingOrderId = 201,
                OrderFolio = "PED-2026-0201",
                ChargeConceptId = 1,
                ChargeConceptCode = "FREIGHT",
                ChargeConceptDescription = "Flete Especializado Grado Químico",
                Subtotal = 42000.0m,
                TaxIva = 6720.0m,
                TaxIvaPercentage = 16.0m,
                TaxRetIva = 1680.0m,
                TaxRetIvaPercentage = 4.0m,
                TotalAmount = 47040.0m,
                Currency = "MXN",
                PricingStatus = "ACTIVE",
                ModificationReason = "Tarifa base de convenio industrial 2026",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            },
            new ShippingOrderPricingItem
            {
                CompanyId = companyId,
                ShippingOrderId = 201,
                OrderFolio = "PED-2026-0201",
                ChargeConceptId = 2,
                ChargeConceptCode = "MANEUVER",
                ChargeConceptDescription = "Lavado y Vaporizado Grado Alimenticio de Tanque",
                Subtotal = 4500.0m,
                TaxIva = 720.0m,
                TaxIvaPercentage = 16.0m,
                TaxRetIva = 180.0m,
                TaxRetIvaPercentage = 4.0m,
                TotalAmount = 5040.0m,
                Currency = "MXN",
                PricingStatus = "ACTIVE",
                ModificationReason = "Certificado de lavado exigido por planta",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            }
        );

        var p201 = new ShippingOrderSpecializedProduct
        {
            CompanyId = companyId,
            ShippingOrderId = 201,
            ProductName = "Ácido Sulfúrico Grado Batería 98%",
            SatProductCode = "12142100",
            TariffFraction = "2807.00.01",
            Quantity = 28000.0m,
            UnitOfMeasure = "KGM",
            GrossWeightKg = 31500.0m,
            NetWeightKg = 28000.0m,
            PackagingType = "TANK",
            IsHazardousMaterial = true,
            HazardousMaterialCode = "UN1830",
            CargoSector = "CHEMICAL_TANKER",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        };
        dbContext.ShippingOrderSpecializedProducts.Add(p201);
        await dbContext.SaveChangesAsync(ct);

        dbContext.SpecializedTankerCargoDetails.Add(new SpecializedTankerCargoDetail
        {
            CompanyId = companyId,
            ShippingOrderId = 201,
            ProductId = p201.Id,
            TankerType = "ISOTANK_316L",
            CompartmentCount = 1,
            VaporPressurePsi = 14.7m,
            WashCertificateFolio = "LAV-QMA-2026-098",
            WashCertificateDateUtc = DateTime.UtcNow.AddHours(-12),
            WashingStationName = "Estación de Lavado Químico del Norte SA",
            DomeSecuritySeal1 = "SEAL-DOMO-7711",
            DischargeValveSecuritySeal = "SEAL-VALV-8822",
            IsFoodGradeCertified = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        });

        dbContext.ShippingOrderPricingItems.AddRange(
            new ShippingOrderPricingItem
            {
                CompanyId = companyId,
                ShippingOrderId = 202,
                OrderFolio = "PED-2026-0202",
                ChargeConceptId = 1,
                ChargeConceptCode = "FREIGHT",
                ChargeConceptDescription = "Flete Termo Cryo - Cadena de Frío Estricta 2-8°C",
                Subtotal = 38500.0m,
                TaxIva = 6160.0m,
                TaxIvaPercentage = 16.0m,
                TaxRetIva = 1540.0m,
                TaxRetIvaPercentage = 4.0m,
                TotalAmount = 43120.0m,
                Currency = "MXN",
                PricingStatus = "ACTIVE",
                ModificationReason = "Tarifa con telemetría de temperatura en tiempo real",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            },
            new ShippingOrderPricingItem
            {
                CompanyId = companyId,
                ShippingOrderId = 202,
                OrderFolio = "PED-2026-0202",
                ChargeConceptId = 3,
                ChargeConceptCode = "ESCORT",
                ChargeConceptDescription = "Custodia Armada Satelital de Alto Valor",
                Subtotal = 12000.0m,
                TaxIva = 1920.0m,
                TaxIvaPercentage = 16.0m,
                TaxRetIva = 480.0m,
                TaxRetIvaPercentage = 4.0m,
                TotalAmount = 13440.0m,
                Currency = "MXN",
                PricingStatus = "ACTIVE",
                ModificationReason = "Protocolo de seguridad farmacéutica Seguridad",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            }
        );

        var p202 = new ShippingOrderSpecializedProduct
        {
            CompanyId = companyId,
            ShippingOrderId = 202,
            ProductName = "Vacunas y Biológicos de Alta Especialidad",
            SatProductCode = "51201600",
            TariffFraction = "3002.20.99",
            Quantity = 4500.0m,
            UnitOfMeasure = "H87",
            GrossWeightKg = 2400.0m,
            NetWeightKg = 1800.0m,
            PackagingType = "CONTAINER",
            IsHazardousMaterial = false,
            CargoSector = "COFEPRIS",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };
        dbContext.ShippingOrderSpecializedProducts.Add(p202);
        await dbContext.SaveChangesAsync(ct);

        dbContext.CofeprisSanitarySectorDetails.Add(new CofeprisSanitarySectorDetail
        {
            CompanyId = companyId,
            ShippingOrderId = 202,
            ProductId = p202.Id,
            SanitaryRegistrationNumber = "COFEPRIS-REG-2024-BIO-091",
            BatchNumber = "LOT-2026-VAC-0044",
            ExpirationDate = DateTime.UtcNow.AddMonths(18),
            RequiredTemperatureMinC = 2.0m,
            RequiredTemperatureMaxC = 8.0m,
            PharmaceuticalForm = "Solución Inyectable Recombinante",
            IssuingLaboratory = "Laboratorios Farmacéuticos de Occidente SA",
            RequiresArmedEscort = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        });

        dbContext.OrderPickupStops.AddRange(
            new OrderPickupStop
            {
                CompanyId = companyId,
                ShippingOrderId = 202,
                SequenceNumber = 1,
                FacilityName = "Almacén Central Planta Farmacéutica",
                Address = "Parque Industrial Stiva Lote 12",
                PostalCode = "66600",
                City = "Apodaca",
                State = "Nuevo León",
                ScheduledPickupDateUtc = DateTime.UtcNow.AddDays(-2),
                ActualPickupDateUtc = DateTime.UtcNow.AddDays(-2).AddHours(1),
                ContactPerson = "QFB. Roberto Garza",
                ContactPhone = "818-990-2011",
                StopStatus = "COMPLETED",
                Notes = "Carga en rampa fría 3",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            },
            new OrderPickupStop
            {
                CompanyId = companyId,
                ShippingOrderId = 202,
                SequenceNumber = 2,
                FacilityName = "Centro de Distribución Hospitalario Noreste",
                Address = "Av. Gonzalitos 1500",
                PostalCode = "64020",
                City = "Monterrey",
                State = "Nuevo León",
                ScheduledPickupDateUtc = DateTime.UtcNow.AddDays(-1),
                ActualPickupDateUtc = DateTime.UtcNow.AddDays(-1).AddHours(2),
                ContactPerson = "Dra. Carmen Villarreal",
                ContactPhone = "818-333-4455",
                StopStatus = "COMPLETED",
                Notes = "Entrega con validación de termógrafo datalogger",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            }
        );

        dbContext.ShippingOrderPricingItems.Add(new ShippingOrderPricingItem
        {
            CompanyId = companyId,
            ShippingOrderId = 203,
            OrderFolio = "PED-2026-0203",
            ChargeConceptId = 1,
            ChargeConceptCode = "FREIGHT",
            ChargeConceptDescription = "Flete Internacional Cruce Laredo Tx a Guadalajara In-Bond",
            Subtotal = 55000.0m,
            TaxIva = 8800.0m,
            TaxIvaPercentage = 16.0m,
            TaxRetIva = 2200.0m,
            TaxRetIvaPercentage = 4.0m,
            TotalAmount = 61600.0m,
            Currency = "MXN",
            PricingStatus = "ACTIVE",
            ModificationReason = "Tarifa especial B1 cruce aduanal rápido",
            IsSpecialB1Tariff = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        });

        var p203 = new ShippingOrderSpecializedProduct
        {
            CompanyId = companyId,
            ShippingOrderId = 203,
            ProductName = "Transmisiones Automotrices y Componentes Electrónicos",
            SatProductCode = "25171700",
            TariffFraction = "8708.40.99",
            Quantity = 120.0m,
            UnitOfMeasure = "H87",
            GrossWeightKg = 18500.0m,
            NetWeightKg = 16200.0m,
            PackagingType = "RACK",
            IsHazardousMaterial = false,
            CargoSector = "INTERNATIONAL",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };
        dbContext.ShippingOrderSpecializedProducts.Add(p203);
        await dbContext.SaveChangesAsync(ct);

        dbContext.InternationalBondedCargoDetails.Add(new InternationalBondedCargoDetail
        {
            CompanyId = companyId,
            ShippingOrderId = 203,
            ProductId = p203.Id,
            CustomsDeclarationNumber = "262439996001234",
            CustomsOfficeCode = "240",
            CustomsBrokerPatent = "3999",
            CustomsRegimeCode = "IN",
            CountryOfOrigin = "USA",
            DeclaredCustomsValueUsd = 145000.0m,
            UsCustomsManifestUuid = "FAST-US-CBP-2026-0919102",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        });

        await dbContext.SaveChangesAsync(ct);
    }
}
