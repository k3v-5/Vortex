using System.Linq;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementAdvancedService
{
    private static TripSettlementMasterDto MapToDto(TripSettlementMaster s) =>
        new(
            s.Id,
            s.CompanyId,
            s.Folio,
            s.EmployeeId,
            s.EmployeeNumber,
            s.EmployeeFullName,
            s.VehiclePlate,
            s.VehicleEconomicNumber,
            s.AssignmentOrderId,
            s.AssignmentOrderFolio,
            s.SettlementDateUtc,
            s.TripStartDateUtc,
            s.TripEndDateUtc,
            s.LoadedDistanceKm,
            s.EmptyDistanceKm,
            s.TotalDistanceKm,
            s.GrossFreightBilledAmount,
            s.CommissionPercentage,
            s.CommissionAmount,
            s.EmptyKmEarningsAmount,
            s.TotalBonusesAmount,
            s.TotalPerceptionsAmount,
            s.TotalAdvancesDeductedAmount,
            s.TotalExpensesDeductedAmount,
            s.FuelExcessDeductionAmount,
            s.TotalDeductionsAmount,
            s.NetPayableAmount,
            s.Status,
            s.RequiresDualAuthorization,
            s.FirstAuthorizerName,
            s.SecondAuthorizerName,
            s.AuthorizedAtUtc,
            s.DigitalSealSha256,
            s.Observations,
            s.Expenses.Select(e => new TripSettlementExpenseDetailDto(
                e.Id, e.Category, e.Description, e.Amount, e.ReferenceDocument, e.IsDeductibleFromPayroll, e.Justification
            )).ToList(),
            s.Bonuses.Select(b => new TripSettlementBonusItemDto(
                b.Id, b.BonusType, b.Description, b.CalculatedKpiValue, b.TargetKpiValue, b.BonusAmount, b.IsApproved
            )).ToList()
        );

    private static PartnerSettlementMasterDto MapToDto(PartnerSettlementMaster p) =>
        new(
            p.Id,
            p.CompanyId,
            p.Folio,
            p.PartnerVendorId,
            p.PartnerRfc,
            p.PartnerTradeName,
            p.AssignedTractorPlate,
            p.SettlementDateUtc,
            p.PeriodStartDateUtc,
            p.PeriodEndDateUtc,
            p.GrossFreightAmount,
            p.ManagementFeePercentage,
            p.ManagementFeeAmount,
            p.TaxRetainedIvaAmount,
            p.TaxRetainedIsrAmount,
            p.SubtotalPartnerEarnings,
            p.TotalFuelDeductionsAmount,
            p.TotalTollsDeductionsAmount,
            p.TotalInsuranceAndMaintenanceDeductions,
            p.TotalPartnerDeductionsAmount,
            p.NetPayableToPartner,
            p.Status,
            p.FirstAuthorizerName,
            p.SecondAuthorizerName,
            p.AuthorizedAtUtc,
            p.DigitalSealSha256,
            p.Observations,
            p.TripItems.Select(t => new PartnerSettlementTripDetailDto(
                t.Id, t.AssignmentOrderId, t.AssignmentOrderFolio, t.RouteOrigin, t.RouteDestination, t.DistanceKm, t.FreightBilledAmount, t.ManagementFeeAmount, t.NetTripCredit
            )).ToList(),
            p.PartnerExpenses.Select(e => new PartnerSettlementExpenseDetailDto(
                e.Id, e.ConceptCode, e.Description, e.Amount, e.ReferenceInvoiceFolio
            )).ToList()
        );
}
