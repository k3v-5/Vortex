using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart66Async(CancellationToken cancellationToken)
    {

        if (!await _context.CommercialPricingQuotations.AnyAsync(cancellationToken))
        {
            var rate1 = new PricingRatePerKilometerConfig
            {
                CompanyId = 1,
                RateMatrixCode = "TARIFA-STD-TRA-01",
                VehicleConfiguration = PricingVehicleConfig.TractorSingleTrailer,
                MinDistanceKm = 0m,
                MaxDistanceKm = 1500m,
                BaseRatePerKm = 24.50m,
                LoadedRatePerKm = 26.50m,
                EmptyRatePerKm = 16.00m,
                MinChargeFlatRate = 5000.00m,
                FuelIndexBasePrice = 23.50m,
                IsActive = true,
                EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-3),
                Description = "Matriz Estándar Nacional - Caja Seca 53ft"
            };

            var rate2 = new PricingRatePerKilometerConfig
            {
                CompanyId = 2,
                RateMatrixCode = "TARIFA-ESP-FULL-02",
                VehicleConfiguration = PricingVehicleConfig.TractorDoubleTrailerFull,
                MinDistanceKm = 0m,
                MaxDistanceKm = 3000m,
                BaseRatePerKm = 36.00m,
                LoadedRatePerKm = 39.50m,
                EmptyRatePerKm = 24.00m,
                MinChargeFlatRate = 9500.00m,
                FuelIndexBasePrice = 24.00m,
                IsActive = true,
                EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-3),
                Description = "Matriz Especializada Full Articulado T3S2R4"
            };

            _context.PricingRatePerKilometerConfigs.AddRange(rate1, rate2);

            var man1 = new CommercialManeuverRate
            {
                CompanyId = 1,
                ConceptCode = "MAN-CARGA-STD",
                ConceptName = "Maniobra de Carga en Andén de Origen",
                ServiceType = CommercialServiceType.LoadingManeuver,
                DefaultChargeAmount = 1200.00m,
                UnitOfMeasurement = "EVENTO",
                RequiresCustomerAuthorization = false,
                IsActive = true,
                Notes = "Aplica para carga manual o con montacargas de cliente"
            };

            var man2 = new CommercialManeuverRate
            {
                CompanyId = 1,
                ConceptCode = "ESTADIA-HORA",
                ConceptName = "Estadía en Rampa por Hora Excedente",
                ServiceType = CommercialServiceType.DemurragePerHour,
                DefaultChargeAmount = 650.00m,
                UnitOfMeasurement = "HORA",
                RequiresCustomerAuthorization = true,
                IsActive = true,
                Notes = "Aplica a partir de la 4ta hora posterior a la cita acordada"
            };

            _context.CommercialManeuverRates.AddRange(man1, man2);

            var clause1 = new CommercialQuotationTemplateClause
            {
                CompanyId = 1,
                ClauseCode = "CLAU-RESP-01",
                Title = "Límites de Responsabilidad por Carga y Seguro",
                ClauseBody = "El flete incluye seguro ordinario de tránsito con deducible del 10% a cargo del cliente para mercancías no peligrosas declaradas.",
                DisplayOrder = 1,
                IsMandatory = true,
                IsActive = true
            };

            var clause2 = new CommercialQuotationTemplateClause
            {
                CompanyId = 1,
                ClauseCode = "CLAU-DIESEL-02",
                Title = "Ajuste por Variación de Combustible (Fuel Surcharge)",
                ClauseBody = "Tarifas sujetas a revisión mensual del precio promedio de diésel nacional publicado por la Comisión Reguladora de Energía.",
                DisplayOrder = 2,
                IsMandatory = true,
                IsActive = true
            };

            _context.CommercialQuotationTemplateClauses.AddRange(clause1, clause2);

            var quote1 = new CommercialPricingQuotation
            {
                CompanyId = 1,
                QuotationFolio = "COT-202610-00101",
                CustomerCode = "CLI-HONDA-001",
                CustomerName = "Honda de México S.A. de C.V.",
                CustomerContactEmail = "logistica.mexico@honda.com",
                CustomerContactPhone = "+52 (55) 5080-2000",
                OriginLocationName = "Celaya, Guanajuato",
                OriginState = "Guanajuato",
                DestinationLocationName = "Nuevo Laredo, Tamaulipas",
                DestinationState = "Tamaulipas",
                DistanceKm = 980.00m,
                VehicleConfigurationType = PricingVehicleConfig.TractorSingleTrailer,
                CargoType = "AUTOPARTES_INDUSTRIAL",
                WeightTons = 18.50m,
                BaseFreightPrice = 28500.00m,
                FuelSurchargeAmount = 1450.00m,
                TollEstimateAmount = 3200.00m,
                ManeuversAmount = 1200.00m,
                AdditionalServicesAmount = 0m,
                TotalFreightOffered = 34350.00m,
                EstimatedTotalCost = 27800.00m,
                TargetMarginPercent = 18.00m,
                QuotedMarginPercent = 19.07m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                ValidityDays = 30,
                QuotationDateUtc = DateTime.UtcNow.AddDays(-2),
                ExpirationDateUtc = DateTime.UtcNow.AddDays(28),
                Status = PricingQuotationStatus.Approved,
                AuthorizedByUser = "GERENTE_PRICING",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
                TermsAndConditionsNotes = "Ruta directa garantizada tiempo de tránsito 16 horas",
                SalesRepresentativeUser = "EJECUTIVO_VENTAS_ZONA_BAJIO",
                DigitalSecurityHashSha256 = "sha256-cotizacion-honda-valid-00101",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "EJECUTIVO_VENTAS_ZONA_BAJIO"
            };

            quote1.RouteStretches.Add(new QuotationRouteStretchItem
            {
                StretchOrder = 1,
                OriginCity = "Celaya, GTO",
                DestinationCity = "San Luis Potosí, SLP",
                StretchDistanceKm = 210.00m,
                TollEstimatedCost = 650.00m,
                FuelEstimatedCost = 2150.00m,
                DriverEstimatedCost = 800.00m,
                StretchPrice = 7500.00m,
                IsEmptyReturnStretch = false
            });

            quote1.RouteStretches.Add(new QuotationRouteStretchItem
            {
                StretchOrder = 2,
                OriginCity = "San Luis Potosí, SLP",
                DestinationCity = "Nuevo Laredo, TAM",
                StretchDistanceKm = 770.00m,
                TollEstimatedCost = 2550.00m,
                FuelEstimatedCost = 7900.00m,
                DriverEstimatedCost = 2950.00m,
                StretchPrice = 26850.00m,
                IsEmptyReturnStretch = false
            });

            var quote2 = new CommercialPricingQuotation
            {
                CompanyId = 2,
                QuotationFolio = "COT-202610-00102",
                CustomerCode = "CLI-PEMEX-002",
                CustomerName = "Petróleos Mexicanos Logística",
                CustomerContactEmail = "abastecimiento@pemex.com",
                CustomerContactPhone = "+52 (55) 1944-2500",
                OriginLocationName = "Cadereyta, Nuevo León",
                OriginState = "Nuevo León",
                DestinationLocationName = "Altamira, Tamaulipas",
                DestinationState = "Tamaulipas",
                DistanceKm = 520.00m,
                VehicleConfigurationType = PricingVehicleConfig.HazmatIsoTank,
                CargoType = "QUIMICOS_HAZMAT_CLASE_3",
                WeightTons = 24.00m,
                BaseFreightPrice = 22000.00m,
                FuelSurchargeAmount = 1800.00m,
                TollEstimateAmount = 1650.00m,
                ManeuversAmount = 1800.00m,
                AdditionalServicesAmount = 2500.00m, 
                TotalFreightOffered = 29750.00m,
                EstimatedTotalCost = 22900.00m,
                TargetMarginPercent = 22.00m,
                QuotedMarginPercent = 23.03m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                ValidityDays = 15,
                QuotationDateUtc = DateTime.UtcNow.AddDays(-1),
                ExpirationDateUtc = DateTime.UtcNow.AddDays(14),
                Status = PricingQuotationStatus.Calculated,
                TermsAndConditionsNotes = "Transporte HazMat con custodia satelital y certificación Seguridad",
                SalesRepresentativeUser = "EJECUTIVO_CUENTAS_CLAVE",
                DigitalSecurityHashSha256 = "sha256-cotizacion-pemex-valid-00102",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "EJECUTIVO_CUENTAS_CLAVE"
            };

            _context.CommercialPricingQuotations.AddRange(quote1, quote2);
        }


        if (!await _context.FreightBillingConfigurations.AnyAsync(cancellationToken))
        {
            var config1 = new FreightBillingConfiguration
            {
                CompanyId = 1,
                DefaultSeries = "FA",
                NextFolio = 1015,
                PrimaryPacProvider = BillingPacProvider.Edicom,
                PrimaryPacUrl = "https://pac1.edicomnet.com/cfdi/ws",
                SecondaryPacProvider = BillingPacProvider.Diverza,
                SecondaryPacUrl = "https://pac2.diverza.com/cfdi/ws",
                EnableAutomaticFailover = true,
                PacTimeoutSeconds = 5,
                CertificateNumber = "30001000000500003416",
                CertificateValidToUtc = DateTime.UtcNow.AddYears(2),
                DefaultPaymentMethod = "PPD",
                DefaultPaymentForm = "99",
                RequiresAddendaStrictValidation = false,
                EnforceNoCancelWithReceiptRule = false,
                CreatedBy = "SYSTEM"
            };

            var config2 = new FreightBillingConfiguration
            {
                CompanyId = 2,
                DefaultSeries = "FB",
                NextFolio = 2024,
                PrimaryPacProvider = BillingPacProvider.Diverza,
                PrimaryPacUrl = "https://pac2.diverza.com/cfdi/ws",
                SecondaryPacProvider = BillingPacProvider.Finkok,
                SecondaryPacUrl = "https://pac3.finkok.com/facturacion",
                EnableAutomaticFailover = true,
                PacTimeoutSeconds = 3,
                CertificateNumber = "30001000000500008892",
                CertificateValidToUtc = DateTime.UtcNow.AddYears(3),
                DefaultPaymentMethod = "PPD",
                DefaultPaymentForm = "99",
                RequiresAddendaStrictValidation = true,
                EnforceNoCancelWithReceiptRule = true,
                CreatedBy = "SYSTEM"
            };

            _context.FreightBillingConfigurations.AddRange(config1, config2);
        }
    }
}
