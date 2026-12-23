using System.Linq;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripSettlementService
{
    private static PartnerTripSettlementDto MapToDto(PartnerTripSettlement entity) => new()
    {
        Id = entity.Id,
        Folio = entity.Folio,
        SettlementDate = entity.SettlementDate,
        PartnerId = entity.PartnerId,
        PartnerName = entity.PartnerName,
        PartnerTaxId = entity.PartnerTaxId,
        SettlementType = entity.SettlementType,
        Status = entity.Status,
        TotalFreightRevenue = entity.TotalFreightRevenue,
        TotalPerceptions = entity.TotalPerceptions,
        TotalDeductions = entity.TotalDeductions,
        NetPayableAmount = entity.NetPayableAmount,
        Currency = entity.Currency,
        ExchangeRate = entity.ExchangeRate,
        PaymentMethod = entity.PaymentMethod,
        BankAccountClabe = entity.BankAccountClabe,
        Remarks = entity.Remarks,
        CompanyId = entity.CompanyId,
        Details = entity.Details.Select(d => new PartnerTripSettlementDetailDto
        {
            Id = d.Id,
            SettlementId = d.SettlementId,
            TripId = d.TripId,
            AssignmentOrderFolio = d.AssignmentOrderFolio,
            WaybillFolio = d.WaybillFolio,
            TripDate = d.TripDate,
            EconomicNumber = d.EconomicNumber,
            OperatorName = d.OperatorName,
            RouteOrigin = d.RouteOrigin,
            RouteDestination = d.RouteDestination,
            FreightAmount = d.FreightAmount,
            ManeuverCharges = d.ManeuverCharges,
            OperatorSalaryDeduction = d.OperatorSalaryDeduction,
            PartnerCommissionRate = d.PartnerCommissionRate,
            PartnerGrossEarnings = d.PartnerGrossEarnings
        }).ToList(),
        Deductions = entity.Deductions.Select(d => new PartnerSettlementDeductionExpenseDto
        {
            Id = d.Id,
            SettlementId = d.SettlementId,
            ExpenseConceptId = d.ExpenseConceptId,
            ExpenseConceptName = d.ExpenseConceptName,
            ExpenseCategory = d.ExpenseCategory,
            VoucherFolio = d.VoucherFolio,
            ExpenseDate = d.ExpenseDate,
            Amount = d.Amount,
            IsDeductible = d.IsDeductible,
            TaxVoucherUuid = d.TaxVoucherUuid,
            SupplierTaxId = d.SupplierTaxId,
            SupplierName = d.SupplierName
        }).ToList(),
        AuthorizationLogs = entity.AuthorizationLogs.Select(a => new PartnerSettlementAuthorizationLogDto
        {
            Id = a.Id,
            SettlementId = a.SettlementId,
            AuthorizedByUserId = a.AuthorizedByUserId,
            AuthorizedByUserName = a.AuthorizedByUserName,
            AuthorizationLevel = a.AuthorizationLevel,
            AuthorizationDateUtc = a.AuthorizationDateUtc,
            Decision = a.Decision,
            Reason = a.Reason,
            AuthorizedAmount = a.AuthorizedAmount,
            PreviousStatus = a.PreviousStatus,
            NewStatus = a.NewStatus
        }).ToList()
    };

    private static CargoLasherReceiptDto MapToLasherDto(CargoLasherReceipt r) => new()
    {
        Id = r.Id,
        ReceiptFolio = r.ReceiptFolio,
        LasherWorkerId = r.LasherWorkerId,
        LasherWorkerName = r.LasherWorkerName,
        LasherWorkerTaxId = r.LasherWorkerTaxId,
        YardLocationId = r.YardLocationId,
        YardLocationName = r.YardLocationName,
        OperationType = r.OperationType,
        ManeuverDate = r.ManeuverDate,
        VehiclePlates = r.VehiclePlates,
        EconomicNumber = r.EconomicNumber,
        WaybillFolio = r.WaybillFolio,
        GrossPayAmount = r.GrossPayAmount,
        TaxWithheld = r.TaxWithheld,
        NetPayAmount = r.NetPayAmount,
        ReceiptGroupId = r.ReceiptGroupId,
        Status = r.Status,
        CompanyId = r.CompanyId
    };

    private static TreasurySettlementBankLayoutDto MapToLayoutDto(TreasurySettlementBankLayout l) => new()
    {
        Id = l.Id,
        LayoutFolio = l.LayoutFolio,
        BankEntity = l.BankEntity,
        SettlementType = l.SettlementType,
        GeneratedDateUtc = l.GeneratedDateUtc,
        TotalBeneficiariesCount = l.TotalBeneficiariesCount,
        TotalDispersedAmount = l.TotalDispersedAmount,
        Currency = l.Currency,
        FileHashMd5 = l.FileHashMd5,
        DownloadToken = l.DownloadToken,
        LayoutStatus = l.LayoutStatus,
        CompanyId = l.CompanyId,
        Items = l.Items.Select(i => new TreasuryBankLayoutBeneficiaryItemDto
        {
            Id = i.Id,
            LayoutId = i.LayoutId,
            BeneficiaryName = i.BeneficiaryName,
            BeneficiaryTaxId = i.BeneficiaryTaxId,
            ClabeAccount = i.ClabeAccount,
            BankCode = i.BankCode,
            DispersedAmount = i.DispersedAmount,
            ConceptReference = i.ConceptReference,
            PaymentFolio = i.PaymentFolio,
            ItemStatus = i.ItemStatus
        }).ToList()
    };
}
