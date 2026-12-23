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
    private async Task SeedDemoPart26Async(CancellationToken cancellationToken)
    {

        var preset1 = new TripAdvancePresetRate
        {
            Id = 1,
            CompanyId = 1,
            PresetCode = "PRESET-MTY-NLD-T3S2",
            RouteOrigin = "Monterrey, NL",
            RouteDestination = "Nuevo Laredo, Tamps",
            VehicleConfiguration = "T3S2",
            IsLoadedTrip = true,
            SuggestedTollsCash = 850m,
            SuggestedEmergencyFuel = 0m,
            SuggestedMealsAndLodging = 600m,
            SuggestedManeuversAndScale = 250m,
            SuggestedMiscellaneous = 100m,
            TotalSuggestedAmount = 1800m,
            Status = "ACTIVO",
            Notes = "Cuota sugerida estándar para ruta Monterrey - Frontera Nuevo Laredo",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30),
            CreatedBy = "TRAFICO_CENTRAL"
        };

        var preset2 = new TripAdvancePresetRate
        {
            Id = 2,
            CompanyId = 1,
            PresetCode = "PRESET-MTY-CDMX-FULL",
            RouteOrigin = "Monterrey, NL",
            RouteDestination = "Ciudad de México",
            VehicleConfiguration = "T3S2R4",
            IsLoadedTrip = true,
            SuggestedTollsCash = 2800m,
            SuggestedEmergencyFuel = 1500m,
            SuggestedMealsAndLodging = 1200m,
            SuggestedManeuversAndScale = 500m,
            SuggestedMiscellaneous = 200m,
            TotalSuggestedAmount = 6200m,
            Status = "ACTIVO",
            Notes = "Cuota sugerida ruta Carretera 57 full doble semirremolque",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30),
            CreatedBy = "TRAFICO_CENTRAL"
        };

        var adv1 = new TripAdvanceRequest
        {
            Id = 1,
            CompanyId = 1,
            AdvanceFolio = "ANT-2026-00001",
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-0001",
            OperatorEmployeeId = 1,
            OperatorName = "Juan Carlos Pérez Morales",
            UnitEconomicNumber = "TR-101",
            RouteName = "Monterrey - Laredo",
            RequestDateUtc = DateTime.UtcNow.AddDays(-2),
            Currency = "MXN",
            ExchangeRate = 1.0m,
            TollCashAmount = 850m,
            EmergencyFuelAmount = 0m,
            MealsAndLodgingAmount = 600m,
            MinorManeuversAmount = 250m,
            MechanicalTireRepairAmount = 0m,
            CityTransitPermitsAmount = 100m,
            TotalRequestedAmount = 1800m,
            TotalAuthorizedAmount = 1800m,
            TotalDisbursedAmount = 1800m,
            TotalVouchedAmount = 1750m,
            BalanceDifferenceAmount = 50m,
            Status = "EN_COMPROBACION",
            RequiresDualAuthorization = false,
            FirstAuthorizedBy = "control.trafico@vortex.com",
            FirstAuthorizedAtUtc = DateTime.UtcNow.AddDays(-2),
            Observations = "Anticipo viaje frontera autorizado por Torre de Control",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "control.trafico@vortex.com"
        };

        var adv2 = new TripAdvanceRequest
        {
            Id = 2,
            CompanyId = 2,
            AdvanceFolio = "ANT-2026-00002",
            AssignmentOrderId = 2,
            AssignmentOrderFolio = "OA-2026-0002",
            OperatorEmployeeId = 2,
            OperatorName = "Roberto Garza Salinas",
            UnitEconomicNumber = "TR-102",
            RouteName = "Silao - Nuevo Laredo",
            RequestDateUtc = DateTime.UtcNow.AddDays(-1),
            Currency = "USD",
            ExchangeRate = 18.50m,
            TollCashAmount = 0m,
            EmergencyFuelAmount = 0m,
            MealsAndLodgingAmount = 300m,
            MinorManeuversAmount = 150m,
            MechanicalTireRepairAmount = 0m,
            CityTransitPermitsAmount = 150m,
            TotalRequestedAmount = 600m,
            TotalAuthorizedAmount = 600m,
            TotalDisbursedAmount = 600m,
            TotalVouchedAmount = 600m,
            BalanceDifferenceAmount = 0m,
            Status = "COMPROBADO_CUADRADO",
            RequiresDualAuthorization = true,
            FirstAuthorizedBy = "jefe.trafico@vortex.com",
            FirstAuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            SecondAuthorizedBy = "contraloria@vortex.com",
            SecondAuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
            Observations = "Anticipo transfronterizo en dólares con doble firma Seguridad",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "jefe.trafico@vortex.com"
        };

        var advanceDisp1 = new ElectronicDisbursementRecord
        {
            Id = 1,
            CompanyId = 1,
            TripAdvanceRequestId = 1,
            DisbursementFolio = "DISP-2026-00001",
            DisbursementMethod = "TARJETA_VIATICOS",
            ProviderOrBankName = "EDENRED",
            RecipientClabeOrCard = "**** **** **** 4819",
            DisbursedAmount = 1800m,
            Currency = "MXN",
            TransactionTrackingFolio = "EDN-TX-998812",
            DisbursedAtUtc = DateTime.UtcNow.AddDays(-2),
            DisbursedBy = "tesoreria@vortex.com",
            DisbursementStatus = "APLICADO_EXITOSO",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "tesoreria@vortex.com"
        };

        var advanceDisp2 = new ElectronicDisbursementRecord
        {
            Id = 2,
            CompanyId = 2,
            TripAdvanceRequestId = 2,
            DisbursementFolio = "DISP-2026-00002",
            DisbursementMethod = "SPEI_TRANSFER",
            ProviderOrBankName = "BBVA",
            RecipientClabeOrCard = "012580001928374651",
            DisbursedAmount = 600m,
            Currency = "USD",
            TransactionTrackingFolio = "SPEI-BBVA-20260412-9901",
            DisbursedAtUtc = DateTime.UtcNow.AddDays(-1),
            DisbursedBy = "tesoreria@vortex.com",
            DisbursementStatus = "APLICADO_EXITOSO",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "tesoreria@vortex.com"
        };

        var vouch1 = new TripExpenseVoucherExpense
        {
            Id = 1,
            CompanyId = 1,
            TripAdvanceRequestId = 1,
            ExpenseCategory = "ALIMENTOS",
            IsFiscalCfdi = true,
            CfdiUuid = "4F8A6B2C-1E3D-4A5F-9B8C-7E6D5C4B3A21",
            VendorRfc = "RCO950814A12",
            VendorBusinessName = "Restaurante Parador San Pedro SA de CV",
            InvoiceFolio = "F-55410",
            ExpenseDateUtc = DateTime.UtcNow.AddDays(-2),
            SubtotalAmount = 517.24m,
            VatAmount = 82.76m,
            IepsAmount = 0m,
            RetentionAmount = 0m,
            TotalAmount = 600m,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            IsDeductible = true,
            IsFacilidadesAdministrativasRmf = false,
            ReviewStatus = "APROBADO_AUDITORIA",
            ReviewedBy = "auditor.fiscal@vortex.com",
            ReviewedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "OPERADOR"
        };

        var vouch2 = new TripExpenseVoucherExpense
        {
            Id = 2,
            CompanyId = 1,
            TripAdvanceRequestId = 1,
            ExpenseCategory = "BASCULA_PATIO",
            IsFiscalCfdi = false,
            VendorBusinessName = "Báscula Pública La Cuesta",
            InvoiceFolio = "TICKET-9921",
            ExpenseDateUtc = DateTime.UtcNow.AddDays(-2),
            SubtotalAmount = 250m,
            VatAmount = 0m,
            IepsAmount = 0m,
            RetentionAmount = 0m,
            TotalAmount = 250m,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            IsDeductible = true,
            IsFacilidadesAdministrativasRmf = true,
            ReviewStatus = "APROBADO_AUDITORIA",
            ReviewedBy = "auditor.fiscal@vortex.com",
            ReviewedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "OPERADOR"
        };

        var vouch3 = new TripExpenseVoucherExpense
        {
            Id = 3,
            CompanyId = 1,
            TripAdvanceRequestId = 1,
            ExpenseCategory = "CASETAS_EFECTIVO",
            IsFiscalCfdi = true,
            CfdiUuid = "9A8B7C6D-5E4F-3A2B-1C0D-9E8F7A6B5C4D",
            VendorRfc = "CPF6307036N0",
            VendorBusinessName = "Caminos y Puentes Federales (CAPUFE)",
            InvoiceFolio = "CP-990141",
            ExpenseDateUtc = DateTime.UtcNow.AddDays(-1),
            SubtotalAmount = 775.86m,
            VatAmount = 124.14m,
            IepsAmount = 0m,
            RetentionAmount = 0m,
            TotalAmount = 900m,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            IsDeductible = true,
            IsFacilidadesAdministrativasRmf = false,
            ReviewStatus = "APROBADO_AUDITORIA",
            ReviewedBy = "auditor.fiscal@vortex.com",
            ReviewedAtUtc = DateTime.UtcNow.AddHours(-12),
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "OPERADOR"
        };

        var bal2 = new AdvanceLiquidationBalance
        {
            Id = 1,
            CompanyId = 2,
            TripAdvanceRequestId = 2,
            AssignmentOrderId = 2,
            OperatorEmployeeId = 2,
            OperatorName = "Roberto Garza Salinas",
            DisbursedAdvanceTotal = 600m,
            FiscalVouchedTotal = 600m,
            NonFiscalVouchedTotal = 0m,
            TotalVouchedAmount = 600m,
            NetBalanceDifference = 0m,
            BalanceResolutionType = "SQUARE_BALANCED",
            SettlementAction = "SALDADO_EXACTO",
            SettledAtUtc = DateTime.UtcNow.AddHours(-6),
            SettledBy = "auditor.contable@vortex.com",
            Status = "CONCILIADO_CERRADO",
            SettlementNotes = "Anticipo transfronterizo conciliado al 100% con facturas fiscales en dólares.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-6),
            CreatedBy = "auditor.contable@vortex.com"
        };

        _context.TripAdvancePresetRates.AddRange(preset1, preset2);
        _context.TripAdvanceRequests.AddRange(adv1, adv2);
        _context.ElectronicDisbursements.AddRange(advanceDisp1, advanceDisp2);
        _context.TripExpenseVouchers.AddRange(vouch1, vouch2, vouch3);
        _context.AdvanceLiquidationBalances.Add(bal2);
    }
}
