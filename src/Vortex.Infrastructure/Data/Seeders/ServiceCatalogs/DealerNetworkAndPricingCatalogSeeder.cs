using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class DealerNetworkAndPricingCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        var targetCompanyId = companyId == 0 ? 1 : companyId;
        if (await dbContext.AutomotiveDealers.AnyAsync(d => d.CompanyId == targetCompanyId, ct))
            return;

        var dealer1 = new AutomotiveDealer
        {
            CompanyId = targetCompanyId,
            DealerCode = "DLR-AGS-01",
            Name = "Kenworth del Centro Aguascalientes",
            CommercialBrand = "Kenworth",
            SatLocationCode = "LOC-AGS-01",
            FullAddress = "Av. Siglo XXI 1200, Col. Ciudad Industrial, Aguascalientes",
            StateProvince = "Aguascalientes",
            PostalCode = "20200",
            ContactPerson = "Ing. Manuel Ramos",
            PhoneNumber = "4491234567",
            EmailAddress = "mramos@kenworth.mx",
            HasUnloadingBay = true,
            ReceivingHours = "08:00 - 18:00",
            IsActive = true,
            Notes = "Concesionario principal región Bajío-Centro",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var dealer2 = new AutomotiveDealer
        {
            CompanyId = targetCompanyId,
            DealerCode = "DLR-SLP-01",
            Name = "Freightliner del Potosí",
            CommercialBrand = "Freightliner",
            SatLocationCode = "LOC-SLP-01",
            FullAddress = "Carr. 57 KM 195, Zona Industrial, San Luis Potosí",
            StateProvince = "San Luis Potosí",
            PostalCode = "78395",
            ContactPerson = "Lic. Sofia Garza",
            PhoneNumber = "4449876543",
            EmailAddress = "sgarza@freightliner.mx",
            HasUnloadingBay = true,
            ReceivingHours = "07:00 - 19:00",
            IsActive = true,
            Notes = "Concesionario especializado en tractocamiones",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        dbContext.AutomotiveDealers.AddRange(dealer1, dealer2);
        await dbContext.SaveChangesAsync(ct);

        var relationship = new DealerClientRelationship
        {
            CompanyId = targetCompanyId,
            DealerId = dealer1.Id,
            ClientBeneficiaryId = 101,
            ClientName = "Nissan Mexicana S.A. de C.V.",
            OriginSatLocation = "LOC-AGS-01",
            DestinationSatLocation = "LOC-AGS-02",
            ContractReferenceNumber = "CTR-NIS-2026",
            IsPreferredDealer = true,
            IsActive = true,
            Notes = "Vínculo preferente para distribución de autopartes",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var transitUnit = new DealerTransitUnit
        {
            CompanyId = targetCompanyId,
            DealerId = dealer1.Id,
            AssignmentOrderId = 501,
            OrderFolio = "PED-2026-001",
            VehiclePlate = "72-AA-3B",
            VehicleEconomicNumber = "TR-101",
            TrailerEconomicNumber = "REM-201",
            DriverFullName = "Carlos Vega",
            VinNumber = "3ALACWDT8KD998877",
            TransitStatus = "EN_TRANSITO",
            DepartureDateUtc = DateTime.UtcNow.AddHours(-12),
            EstimatedArrivalUtc = DateTime.UtcNow.AddHours(4),
            DeliveryEvidenceSlip = "SLIP-001.PDF",
            DiscrepancyNotes = string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var agreement = new CommercialAgreementPricing
        {
            CompanyId = targetCompanyId,
            AgreementFolio = "CONV-AUTO-2026-01",
            ClientBeneficiaryId = 101,
            ClientName = "Nissan Mexicana S.A. de C.V.",
            RouteDescription = "Aguascalientes - Lázaro Cárdenas",
            PricingScheme = "POR_VIAJE",
            AgreedBaseRateMxn = 24500m,
            HasB1Bonus = true,
            B1BonusPercentage = 5m,
            AuthorizedOverheadExpensesMxn = 1500m,
            ValidFromUtc = DateTime.UtcNow.AddMonths(-1),
            ValidUntilUtc = DateTime.UtcNow.AddMonths(11),
            IsActive = true,
            TermsSummary = "Tarifa pactada para exportación intermodal",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var directPayment = new DirectPaymentAgreement
        {
            CompanyId = targetCompanyId,
            AgreementFolio = "PAGO-DIR-2026-01",
            ClientBeneficiaryId = 101,
            ClientName = "Nissan Mexicana S.A. de C.V.",
            PayorEntityName = "Nissan Mexicana S.A. de C.V.",
            PayorRfc = "NME610927ABC",
            PaymentTermsDays = 45,
            AuthorizedCreditLimitMxn = 10000000m,
            IsDirectSettlementEnabled = true,
            IsActive = true,
            Notes = "Pago centralizado corporativo a 45 días",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var project = new LogisticsProject
        {
            CompanyId = targetCompanyId,
            ProjectCode = "PRJ-COMPAS-2026",
            Name = "Distribución COMPAS Daimler-Nissan",
            ClientBeneficiaryId = 101,
            ClientName = "Nissan Mexicana S.A. de C.V.",
            StartDateUtc = DateTime.UtcNow.AddMonths(-2),
            TargetCompletionDateUtc = DateTime.UtcNow.AddMonths(10),
            AllocatedBudgetMxn = 15000000m,
            ProjectStatus = "ACTIVO",
            ProjectManagerName = "Ing. Roberto Alcocer",
            Description = "Proyecto integral de transporte de autopartes y nodrizas",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var placement = new DistributionPlacementOrder
        {
            CompanyId = targetCompanyId,
            PlacementFolio = "COL-2026-00001",
            DealerId = dealer1.Id,
            OrderId = 501,
            OrderFolio = "PED-2026-001",
            VehicleId = 1,
            VehiclePlate = "72-AA-3B",
            PlacedDateUtc = DateTime.UtcNow.AddHours(-14),
            PlacementStatus = "COLOCADO",
            AssignedDispatcher = "Despachador Central",
            Notes = "Unidad colocada en rampa matriz",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        var pricing = new FreightOrderPricing
        {
            CompanyId = targetCompanyId,
            OrderId = 501,
            OrderFolio = "PED-2026-001",
            BillingConceptId = 1,
            BillingConceptCode = "FLETE-01",
            BillingConceptName = "Servicio Flete Especializado",
            SubtotalMxn = 24500m,
            VatPercentage = 16m,
            VatAmountMxn = 3920m,
            RetentionVatPercentage = 4m,
            RetentionVatAmountMxn = 980m,
            TotalAmountMxn = 27440m,
            CurrencyCode = "MXN",
            ExchangeRate = 1m,
            PricingStatus = "PREFACTURADO",
            AuthorizedBy = "DIRECTOR_OPERACIONES",
            ModificationJustification = "Tarifa base pactada inicial",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM_SEED"
        };

        dbContext.DealerClientRelationships.Add(relationship);
        dbContext.DealerTransitUnits.Add(transitUnit);
        dbContext.CommercialAgreementPricings.Add(agreement);
        dbContext.DirectPaymentAgreements.Add(directPayment);
        dbContext.LogisticsProjects.Add(project);
        dbContext.DistributionPlacementOrders.Add(placement);
        dbContext.FreightOrderPricings.Add(pricing);

        await dbContext.SaveChangesAsync(ct);
    }
}
