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
    private async Task SeedDemoPart28Async(CancellationToken cancellationToken)
    {

        var driverLiq1 = new DriverTripSettlement
        {
            Id = 1,
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-0001",
            OperatorEmployeeId = 1,
            OperatorName = "Juan Carlos Pérez Morales",
            OperatorRfc = "PEMJ8504128A3",
            SettlementType = "COMISION_FLETE",
            FiscalPeriodYear = 2026,
            FiscalPeriodWeekOrMonth = 42,
            SettlementDateUtc = DateTime.UtcNow.AddDays(-2),
            PeriodStartDateUtc = DateTime.UtcNow.AddDays(-9),
            PeriodEndDateUtc = DateTime.UtcNow.AddDays(-2),
            InitialOdometerKm = 350000m,
            FinalOdometerKm = 350880m,
            TotalLoadedDistanceKm = 440m,
            TotalEmptyDistanceKm = 440m,
            TotalDistanceKm = 880m,
            TotalFreightInvoicedAmount = 35000m,
            BaseSalaryAmount = 3150m,
            TotalPerceptionsAmount = 9642m,
            TotalDeductionsAmount = 3000m,
            NetPayableAmount = 6642m,
            Currency = "MXN",
            TotalDieselLitersReal = 345m,
            TotalDieselLitersExpected = 359m,
            AverageFuelEconomyKmPerLiter = 2.55m,
            FuelBonusOrPenaltyAmount = 450m,
            PaymentMethod = "SPEI",
            BankAccountOrClabe = "012580015928374612",
            BankReference = "LIQ-PAGO-001",
            DisbursedAtUtc = DateTime.UtcNow.AddDays(-1),
            Status = "AUTORIZADO",
            AuthorizedBy = "Gerente de Tráfico",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Liquidación semanal ruta Monterrey - Nuevo Laredo con bono de combustible.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var perc1_1 = new DriverSettlementPerception
        {
            Id = 1,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            PerceptionType = "COMISION_FLETE",
            Description = "15% de comisión sobre flete OA-2026-0001 ($35,000 MXN)",
            Quantity = 1.0m,
            UnitRate = 5250m,
            TotalAmount = 5250m,
            SatPerceptionCode = "001",
            IsFiscalExempt = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var perc1_2 = new DriverSettlementPerception
        {
            Id = 2,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            PerceptionType = "KM_VACIO",
            Description = "Retorno en vacío NLD-MTY (440 Kms x $1.80)",
            Quantity = 440m,
            UnitRate = 1.80m,
            TotalAmount = 792m,
            SatPerceptionCode = "001",
            IsFiscalExempt = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var perc1_3 = new DriverSettlementPerception
        {
            Id = 3,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            PerceptionType = "SUELDO_BASE_GARANTIZADO",
            Description = "Sueldo base garantía (7 días x $450)",
            Quantity = 7m,
            UnitRate = 450m,
            TotalAmount = 3150m,
            SatPerceptionCode = "001",
            IsFiscalExempt = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var perc1_4 = new DriverSettlementPerception
        {
            Id = 4,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            PerceptionType = "BONO_COMBUSTIBLE",
            Description = "Bono por rendimiento diésel (2.55 km/lt vs 2.45 meta)",
            Quantity = 1m,
            UnitRate = 450m,
            TotalAmount = 450m,
            SatPerceptionCode = "038",
            IsFiscalExempt = false,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var ded1_1 = new DriverSettlementDeduction
        {
            Id = 1,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            DeductionType = "AMORTIZACION_ANTICIPO",
            Description = "Amortización de anticipo de ruta (ANT-2026-00001)",
            Amount = 3000m,
            SatDeductionCode = "004",
            IsFiscalDeduction = true,
            SourceEntityId = 1,
            SourceReferenceFolio = "ANT-2026-00001",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var leg1_1 = new DriverRouteLegPayment
        {
            Id = 1,
            CompanyId = 1,
            DriverTripSettlementId = 1,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-0001",
            RouteOrigin = "Monterrey, NL",
            RouteDestination = "Nuevo Laredo, Tamps",
            DistanceKm = 440m,
            IsLoadedLeg = true,
            FreightBilledAmount = 35000m,
            RatePerKmOrPercent = 15.0m,
            SubtotalLegEarnings = 5250m,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "SISTEMAS"
        };

        var driverLiq2 = new DriverTripSettlement
        {
            Id = 2,
            CompanyId = 2,
            SettlementFolio = "LIQ-2026-0002",
            OperatorEmployeeId = 2,
            OperatorName = "Roberto Garza Salinas",
            OperatorRfc = "GASR880923KL2",
            SettlementType = "KILOMETRAJE_DESTADO",
            FiscalPeriodYear = 2026,
            FiscalPeriodWeekOrMonth = 42,
            SettlementDateUtc = DateTime.UtcNow.AddDays(-1),
            PeriodStartDateUtc = DateTime.UtcNow.AddDays(-8),
            PeriodEndDateUtc = DateTime.UtcNow.AddDays(-1),
            InitialOdometerKm = 220000m,
            FinalOdometerKm = 221200m,
            TotalLoadedDistanceKm = 800m,
            TotalEmptyDistanceKm = 400m,
            TotalDistanceKm = 1200m,
            TotalFreightInvoicedAmount = 52000m,
            BaseSalaryAmount = 4200m,
            TotalPerceptionsAmount = 8350m,
            TotalDeductionsAmount = 1500m,
            NetPayableAmount = 6850m,
            Currency = "MXN",
            TotalDieselLitersReal = 430m,
            TotalDieselLitersExpected = 444m,
            AverageFuelEconomyKmPerLiter = 2.79m,
            FuelBonusOrPenaltyAmount = 350m,
            PaymentMethod = "SPEI",
            BankAccountOrClabe = "072580019283746501",
            BankReference = "LIQ-PAGO-002",
            DisbursedAtUtc = DateTime.UtcNow,
            Status = "TIMBRADO",
            AuthorizedBy = "Gerencia de Operaciones Seguridad",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Liquidación por kilometraje nacional y cruce drayage Laredo.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "SISTEMAS"
        };

        var stamp2 = new DriverSettlementFiscalStamp
        {
            Id = 1,
            CompanyId = 2,
            DriverTripSettlementId = 2,
            Uuid = "6D289B88-E04E-4011-807B-8BA4BEACDE21",
            PacCertificateNumber = "30001000000500003412",
            StampedAtUtc = DateTime.UtcNow.AddHours(-12),
            PacProviderName = "EMULADOR_PAC_SAT_VORTEX",
            OriginalChainSat = "||1.1|6D289B88-E04E-4011-807B-8BA4BEACDE21|2026-10-14T02:00:00|SAT970701NN3|6850.00||",
            DigitalSealSat = "MDEyMzQ1Njc4OWFiY2RlZjAxMjM0NTY3ODlhYmNkZWY=",
            DigitalSealEmisor = "YWJjZGVmMDEyMzQ1Njc4OWFiY2RlZjAxMjM0NTY3ODk=",
            StampingStatus = "TIMBRADO_VALIDO",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-12),
            CreatedBy = "SISTEMAS"
        };

        _context.DriverTripSettlements.AddRange(driverLiq1, driverLiq2);
        _context.DriverSettlementPerceptions.AddRange(perc1_1, perc1_2, perc1_3, perc1_4);
        _context.DriverSettlementDeductions.Add(ded1_1);
        _context.DriverRouteLegPayments.Add(leg1_1);
        _context.DriverSettlementFiscalStamps.Add(stamp2);
    }
}
