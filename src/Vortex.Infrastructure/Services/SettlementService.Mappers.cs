using System.Linq;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService
{
    private static TripSettlementSummaryDto MapToSummaryDto(TripSettlement s) =>
        new(
            Id: s.Id,
            CompanyId: s.CompanyId,
            Folio: s.Folio,
            AssignmentOrderFolio: s.AssignmentOrderFolio,
            OperatorName: s.OperatorName,
            UnitEconomicNumber: s.UnitEconomicNumber,
            SettlementDateUtc: s.SettlementDateUtc,
            Status: s.Status,
            TotalKmTraveled: s.TotalKmTraveled,
            BaseFreightAmount: s.BaseFreightAmount,
            TotalBonusesAmount: s.TotalBonusesAmount,
            TotalExpensesAmount: s.TotalExpensesAmount,
            TotalAdvancesAmount: s.TotalAdvancesAmount,
            FuelDeductionAmount: s.FuelDeductionAmount,
            NetAmountToPay: s.NetAmountToPay,
            CreatedAtUtc: s.CreatedAtUtc);

    private static TripSettlementDetailDto MapToDetailDto(TripSettlement s) =>
        new(
            Id: s.Id,
            CompanyId: s.CompanyId,
            Folio: s.Folio,
            AssignmentOrderId: s.AssignmentOrderId,
            AssignmentOrderFolio: s.AssignmentOrderFolio,
            OperatorId: s.OperatorId,
            OperatorName: s.OperatorName,
            UnitId: s.UnitId,
            UnitEconomicNumber: s.UnitEconomicNumber,
            SettlementDateUtc: s.SettlementDateUtc,
            Status: s.Status,
            InitialOdometerKm: s.InitialOdometerKm,
            FinalOdometerKm: s.FinalOdometerKm,
            TotalKmTraveled: s.TotalKmTraveled,
            RouteDescription: s.RouteDescription,
            BaseFreightAmount: s.BaseFreightAmount,
            TotalBonusesAmount: s.TotalBonusesAmount,
            TotalExpensesAmount: s.TotalExpensesAmount,
            TotalAdvancesAmount: s.TotalAdvancesAmount,
            FuelDeductionAmount: s.FuelDeductionAmount,
            OtherDeductionsAmount: s.OtherDeductionsAmount,
            NetAmountToPay: s.NetAmountToPay,
            BankDepositReference: s.BankDepositReference,
            PaidAtUtc: s.PaidAtUtc,
            PaidBy: s.PaidBy,
            Comments: s.Comments,
            FuelSummary: s.FuelSummary == null ? null : new TripSettlementFuelSummaryDto(
                TotalLitersLoaded: s.FuelSummary.TotalLitersLoaded,
                TotalFuelCost: s.FuelSummary.TotalFuelCost,
                ExpectedLiters: s.FuelSummary.ExpectedLiters,
                LitersVariance: s.FuelSummary.LitersVariance,
                ActualEfficiencyKmPerLiter: s.FuelSummary.ActualEfficiencyKmPerLiter,
                TargetEfficiencyKmPerLiter: s.FuelSummary.TargetEfficiencyKmPerLiter,
                EfficiencyVariancePercent: s.FuelSummary.EfficiencyVariancePercent,
                FuelDeductionAmount: s.FuelSummary.FuelDeductionAmount,
                FuelBonusAmount: s.FuelSummary.FuelBonusAmount,
                AuditStatus: s.FuelSummary.AuditStatus),
            Expenses: s.Expenses.Select(e => new TripSettlementExpenseDto(
                Id: e.Id,
                ExpenseType: e.ExpenseType,
                Amount: e.Amount,
                VoucherOrTicketNumber: e.VoucherOrTicketNumber,
                ElectronicTagOrUuid: e.ElectronicTagOrUuid,
                HasElectronicInvoice: e.HasElectronicInvoice,
                IsAuthorized: e.IsAuthorized,
                AuthorizedBy: e.AuthorizedBy,
                Notes: e.Notes)).ToList(),
            Advances: s.Advances.Select(a => new TripSettlementAdvanceDto(
                Id: a.Id,
                AdvanceDateUtc: a.AdvanceDateUtc,
                Amount: a.Amount,
                PaymentMethod: a.PaymentMethod,
                ReferenceNumber: a.ReferenceNumber,
                AuthorizedBy: a.AuthorizedBy,
                Comments: a.Comments)).ToList(),
            CreatedAtUtc: s.CreatedAtUtc,
            CreatedBy: s.CreatedBy);

    private static FuelLoadSummaryDto MapToFuelLoadSummaryDto(FuelLoad f) =>
        new(
            Id: f.Id,
            CompanyId: f.CompanyId,
            Folio: f.Folio,
            UnitEconomicNumber: f.UnitEconomicNumber,
            OperatorName: f.OperatorName,
            LoadDateUtc: f.LoadDateUtc,
            FuelType: f.FuelType,
            SourceType: f.SourceType,
            StationName: f.StationName,
            StationCity: f.StationCity,
            OdometerKm: f.OdometerKm,
            Liters: f.Liters,
            PricePerLiter: f.PricePerLiter,
            TotalAmount: f.TotalAmount,
            Status: f.Status,
            CalculatedEfficiencyKmPerLiter: f.CalculatedEfficiencyKmPerLiter,
            CreatedAtUtc: f.CreatedAtUtc);

    private static FuelLoadDetailDto MapToFuelLoadDetailDto(FuelLoad f) =>
        new(
            Id: f.Id,
            CompanyId: f.CompanyId,
            Folio: f.Folio,
            AssignmentOrderId: f.AssignmentOrderId,
            UnitId: f.UnitId,
            UnitEconomicNumber: f.UnitEconomicNumber,
            OperatorId: f.OperatorId,
            OperatorName: f.OperatorName,
            LoadDateUtc: f.LoadDateUtc,
            FuelType: f.FuelType,
            SourceType: f.SourceType,
            StationName: f.StationName,
            StationCity: f.StationCity,
            OdometerKm: f.OdometerKm,
            Liters: f.Liters,
            PricePerLiter: f.PricePerLiter,
            SubtotalAmount: f.SubtotalAmount,
            TaxAmount: f.TaxAmount,
            TotalAmount: f.TotalAmount,
            TicketOrInvoiceUuid: f.TicketOrInvoiceUuid,
            CalculatedEfficiencyKmPerLiter: f.CalculatedEfficiencyKmPerLiter,
            Status: f.Status,
            Voucher: f.Voucher == null ? null : new FuelVoucherDto(
                VoucherNumber: f.Voucher.VoucherNumber,
                AuthorizedLiters: f.Voucher.AuthorizedLiters,
                MaxAmountAuthorized: f.Voucher.MaxAmountAuthorized,
                ExpirationDateUtc: f.Voucher.ExpirationDateUtc,
                IsRedeemed: f.Voucher.IsRedeemed,
                RedeemedAtUtc: f.Voucher.RedeemedAtUtc,
                AuthorizedBy: f.Voucher.AuthorizedBy),
            CreatedAtUtc: f.CreatedAtUtc,
            CreatedBy: f.CreatedBy);
}
