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
    private async Task SeedDemoPart10Async(CancellationToken cancellationToken)
    {

        var agr1 = new CommercialAgreement
        {
            Id = 1,
            CompanyId = 1,
            AgreementFolio = "CV-2026-0001",
            CustomerId = 1,
            CustomerName = "Acero Prime del Norte S.A. de C.V.",
            CustomerRfc = "APN980315LK2",
            AgreementType = "DEDICADO",
            Currency = "MXN",
            AgreedFixExchangeRate = 20.00m,
            CreditDays = 30,
            CreditLimit = 2500000.00m,
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-3),
            EffectiveEndDateUtc = DateTime.UtcNow.AddMonths(9),
            PaymentTermCondition = "PPD_TRANSFERENCIA",
            AppliesFuelSurcharge = true,
            BaseDieselPrice = 24.00m,
            FreeGraceHoursLoading = 4,
            FreeGraceHoursUnloading = 4,
            LayoverHourlyRate = 450.00m,
            Status = "VIGENTE",
            AuthorizedBy = "DIR_COMERCIAL_NORTE",
            AuthorizedAtUtc = DateTime.UtcNow.AddMonths(-3),
            Notes = "Convenio marco anual para transporte de planchón y bobina de acero."
        };

        var agr2 = new CommercialAgreement
        {
            Id = 2,
            CompanyId = 2,
            AgreementFolio = "CV-2026-0002",
            CustomerId = 2,
            CustomerName = "Texas CrossBorder Automotive LLC",
            CustomerRfc = "TCA120409US1",
            AgreementType = "CONTRATO_MARCO",
            Currency = "USD",
            AgreedFixExchangeRate = 20.00m,
            CreditDays = 15,
            CreditLimit = 350000.00m,
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-2),
            EffectiveEndDateUtc = DateTime.UtcNow.AddMonths(10),
            PaymentTermCondition = "PUE_TRANSFERENCIA_USD",
            AppliesFuelSurcharge = true,
            BaseDieselPrice = 25.50m,
            FreeGraceHoursLoading = 2,
            FreeGraceHoursUnloading = 2,
            LayoverHourlyRate = 65.00m,
            Status = "VIGENTE",
            AuthorizedBy = "VP_OPERATIONS_VORTEX",
            AuthorizedAtUtc = DateTime.UtcNow.AddMonths(-2),
            Notes = "Convenio binacional Seguridad Nivel 4 con monitoreo satelital en tiempo real."
        };

        var agr3 = new CommercialAgreement
        {
            Id = 3,
            CompanyId = 1,
            AgreementFolio = "CV-2026-0003",
            CustomerId = 3,
            CustomerName = "Cervecería Modelo del Bajío",
            CustomerRfc = "CMB891102XYZ",
            AgreementType = "SPOT",
            Currency = "MXN",
            AgreedFixExchangeRate = 20.00m,
            CreditDays = 45,
            CreditLimit = 1800000.00m,
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-1),
            EffectiveEndDateUtc = DateTime.UtcNow.AddMonths(5),
            PaymentTermCondition = "PPD_TRANSFERENCIA",
            AppliesFuelSurcharge = true,
            BaseDieselPrice = 24.00m,
            FreeGraceHoursLoading = 4,
            FreeGraceHoursUnloading = 4,
            LayoverHourlyRate = 450.00m,
            Status = "VIGENTE",
            AuthorizedBy = "DIR_COMERCIAL_NORTE",
            AuthorizedAtUtc = DateTime.UtcNow.AddMonths(-1),
            Notes = "Rutas de distribución nacional de producto envasado en caja seca de 53 pies."
        };

        var rt1 = new RouteRateItem
        {
            Id = 1,
            CompanyId = 1,
            CommercialAgreementId = 1,
            RouteCode = "RT-MEX-MTY-01",
            OriginState = "Ciudad de México",
            OriginCity = "CDMX",
            DestinationState = "Nuevo León",
            DestinationCity = "Monterrey",
            RouteDescription = "CDMX - Monterrey, NL (Corredor Industrial)",
            DistanceKm = 910.0m,
            VehicleConfiguration = "FULL_DOBLE_ARTICULADO",
            BaseFreightRate = 42500.00m,
            Currency = "MXN",
            TollsAmount = 4850.00m,
            TollsIncludedInBaseRate = true,
            EmptyMovementRate = 24.50m,
            RatePerTonOrPallet = 450.00m,
            TargetProfitMarginPercentage = 26.50m,
            EstimatedCostAmount = 31200.00m,
            RequiresManagerAuthorization = false,
            Status = "ACTIVA",
            AuthorizationNotes = "Tarifa aprobada con margen de 26.5% superior al mínimo de 15%."
        };

        var rt2 = new RouteRateItem
        {
            Id = 2,
            CompanyId = 1,
            CommercialAgreementId = 1,
            RouteCode = "RT-QRO-SLP-02",
            OriginState = "Querétaro",
            OriginCity = "Querétaro",
            DestinationState = "San Luis Potosí",
            DestinationCity = "San Luis Potosí",
            RouteDescription = "Querétaro - San Luis Potosí",
            DistanceKm = 220.0m,
            VehicleConfiguration = "SENCILLO_53",
            BaseFreightRate = 18500.00m,
            Currency = "MXN",
            TollsAmount = 980.00m,
            TollsIncludedInBaseRate = true,
            EmptyMovementRate = 22.00m,
            RatePerTonOrPallet = 300.00m,
            TargetProfitMarginPercentage = 28.00m,
            EstimatedCostAmount = 13320.00m,
            RequiresManagerAuthorization = false,
            Status = "ACTIVA",
            AuthorizationNotes = "Tarifa estándar local con casetas incluidas."
        };

        var rt3 = new RouteRateItem
        {
            Id = 3,
            CompanyId = 2,
            CommercialAgreementId = 2,
            RouteCode = "RT-LAR-QRO-01",
            OriginState = "Tamaulipas",
            OriginCity = "Nuevo Laredo",
            DestinationState = "Querétaro",
            DestinationCity = "Querétaro",
            RouteDescription = "Nuevo Laredo - Querétaro (Corredor Seguridad)",
            DistanceKm = 980.0m,
            VehicleConfiguration = "SENCILLO_53",
            BaseFreightRate = 2600.00m,
            Currency = "USD",
            TollsAmount = 220.00m,
            TollsIncludedInBaseRate = false,
            EmptyMovementRate = 1.85m,
            RatePerTonOrPallet = 45.00m,
            TargetProfitMarginPercentage = 32.50m,
            EstimatedCostAmount = 1755.00m,
            RequiresManagerAuthorization = false,
            Status = "ACTIVA",
            AuthorizationNotes = "Ruta transfronteriza FAST con custodia armada y monitoreo satelital OEA."
        };

        var rt4 = new RouteRateItem
        {
            Id = 4,
            CompanyId = 2,
            CommercialAgreementId = 2,
            RouteCode = "RT-REY-MTY-02",
            OriginState = "Tamaulipas",
            OriginCity = "Reynosa",
            DestinationState = "Nuevo León",
            DestinationCity = "Monterrey",
            RouteDescription = "Reynosa - Monterrey, NL",
            DistanceKm = 230.0m,
            VehicleConfiguration = "PLATAFORMA",
            BaseFreightRate = 950.00m,
            Currency = "USD",
            TollsAmount = 65.00m,
            TollsIncludedInBaseRate = true,
            EmptyMovementRate = 1.50m,
            RatePerTonOrPallet = 25.00m,
            TargetProfitMarginPercentage = 24.00m,
            EstimatedCostAmount = 722.00m,
            RequiresManagerAuthorization = false,
            Status = "ACTIVA",
            AuthorizationNotes = "Tarifa para transferencia de componentes automotrices."
        };

        var chg1 = new RateAccessorialCharge
        {
            Id = 1,
            CompanyId = 1,
            CommercialAgreementId = 1,
            ChargeCode = "ESTADIA_HORA",
            ChargeDescription = "Costo por Hora de Estadía Adicional Carga/Descarga",
            ChargeType = "POR_HORA",
            UnitAmount = 450.00m,
            Currency = "MXN",
            IsMandatory = false,
            FreeUnitsIncluded = 4.0m,
            Notes = "4 horas de gracia incluidas sin cargo."
        };

        var chg2 = new RateAccessorialCharge
        {
            Id = 2,
            CompanyId = 1,
            CommercialAgreementId = 1,
            ChargeCode = "MANIOBRA_CARGA",
            ChargeDescription = "Maniobra Local de Carga y Amarre de Acero",
            ChargeType = "POR_EVENTO",
            UnitAmount = 1800.00m,
            Currency = "MXN",
            IsMandatory = false,
            FreeUnitsIncluded = 0m,
            Notes = "Aplica cuando el cliente no provee cuadrilla de amarre."
        };

        var chg3 = new RateAccessorialCharge
        {
            Id = 3,
            CompanyId = 2,
            CommercialAgreementId = 2,
            ChargeCode = "ESTADIA_HORA",
            ChargeDescription = "Demurrage / Hourly Layover Rate",
            ChargeType = "POR_HORA",
            UnitAmount = 65.00m,
            Currency = "USD",
            IsMandatory = false,
            FreeUnitsIncluded = 2.0m,
            Notes = "Estándar expedito de 2 horas libres en cruce fronterizo."
        };

        var chg4 = new RateAccessorialCharge
        {
            Id = 4,
            CompanyId = 2,
            CommercialAgreementId = 2,
            ChargeCode = "CUSTODIA_ARMADA",
            ChargeDescription = "Escolta y Custodia Armada Preventiva Seguridad",
            ChargeType = "POR_EVENTO",
            UnitAmount = 175.00m,
            Currency = "USD",
            IsMandatory = true,
            FreeUnitsIncluded = 0m,
            Notes = "Obligatoria en corredores de riesgo Nuevo Laredo / Reynosa."
        };

        var fsc1 = new FuelSurchargeMatrix
        {
            Id = 1,
            CompanyId = 1,
            CommercialAgreementId = 1,
            IndexName = "CRE_NACIONAL_PROMEDIO",
            UpdateFrequency = "MENSUAL",
            BaseDieselPrice = 24.00m,
            CurrentDieselPrice = 25.40m,
            PercentageStepPerWeightUnit = 0.80m,
            CalculatedSurchargePercentage = 1.12m,
            EffectiveFromDateUtc = DateTime.UtcNow.AddMonths(-1),
            EffectiveToDateUtc = DateTime.UtcNow.AddMonths(1),
            Status = "VIGENTE"
        };

        var fsc2 = new FuelSurchargeMatrix
        {
            Id = 2,
            CompanyId = 2,
            CommercialAgreementId = 2,
            IndexName = "EIA_WEEKLY_DIESEL",
            UpdateFrequency = "SEMANAL",
            BaseDieselPrice = 25.50m,
            CurrentDieselPrice = 26.30m,
            PercentageStepPerWeightUnit = 1.20m,
            CalculatedSurchargePercentage = 0.96m,
            EffectiveFromDateUtc = DateTime.UtcNow.AddDays(-7),
            EffectiveToDateUtc = DateTime.UtcNow.AddDays(7),
            Status = "VIGENTE"
        };

        _context.CommercialAgreements.AddRange(agr1, agr2, agr3);
        _context.RouteRateItems.AddRange(rt1, rt2, rt3, rt4);
        _context.RateAccessorialCharges.AddRange(chg1, chg2, chg3, chg4);
        _context.FuelSurchargeMatrices.AddRange(fsc1, fsc2);
    }
}
