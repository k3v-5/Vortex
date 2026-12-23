using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselAuditService
{
    private static FuelVoucherSummaryDto MapVoucherToDto(FuelVoucher v) =>
        new(
            Id: v.Id,
            CompanyId: v.CompanyId,
            VoucherFolio: v.VoucherFolio,
            UnitTractorId: v.UnitTractorId,
            TractorEconomicNumber: v.TractorEconomicNumber,
            TractorPlate: v.TractorPlate,
            DriverEmployeeId: v.DriverEmployeeId,
            DriverFullName: v.DriverFullName,
            DriverLicenseNumber: v.DriverLicenseNumber,
            AssignmentOrderId: v.AssignmentOrderId,
            AssignmentOrderFolio: v.AssignmentOrderFolio,
            RouteName: v.RouteName,
            FuelStationId: v.FuelStationId,
            FuelStationName: v.FuelStationName,
            StationType: v.StationType,
            FuelType: v.FuelType,
            AuthorizedLiters: v.AuthorizedLiters,
            MaxAllowedAmountMxn: v.MaxAllowedAmountMxn,
            EstimatedPricePerLiter: v.EstimatedPricePerLiter,
            PreviousOdometerKm: v.PreviousOdometerKm,
            EstimatedTargetOdometerKm: v.EstimatedTargetOdometerKm,
            ExpectedKmPerLiter: v.ExpectedKmPerLiter,
            Status: v.Status,
            RequiresDualApproval: v.RequiresDualApproval,
            DualApprovalGranted: v.DualApprovalGranted,
            AuthorizedByUsername: v.AuthorizedByUsername,
            AuthorizedAtUtc: v.AuthorizedAtUtc,
            QrCodeVerificationPayload: v.QrCodeVerificationPayload,
            ExpiryDateUtc: v.ExpiryDateUtc,
            CreatedAtUtc: v.CreatedAtUtc,
            HasDispensation: v.Dispensation != null
        );

    private static FuelDispensationSummaryDto MapDispensationToDto(FuelDispensation d, string voucherFolio) =>
        new(
            Id: d.Id,
            CompanyId: d.CompanyId,
            FuelVoucherId: d.FuelVoucherId,
            VoucherFolio: voucherFolio,
            DispensationTicketFolio: d.DispensationTicketFolio,
            DispensedLiters: d.DispensedLiters,
            PricePerLiter: d.PricePerLiter,
            TotalAmountMxn: d.TotalAmountMxn,
            DispensedAtUtc: d.DispensedAtUtc,
            PumpDispenserNumber: d.PumpDispenserNumber,
            CurrentOdometerKm: d.CurrentOdometerKm,
            OdometerDistanceTraveledKm: d.OdometerDistanceTraveledKm,
            CalculatedKmPerLiter: d.CalculatedKmPerLiter,
            DispensationLatitude: d.DispensationLatitude,
            DispensationLongitude: d.DispensationLongitude,
            IsInsideAuthorizedGeofence: d.IsInsideAuthorizedGeofence,
            OdometerPhotoUrl: d.OdometerPhotoUrl,
            PumpTicketPhotoUrl: d.PumpTicketPhotoUrl,
            DigitalSealSha256: d.DigitalSealSha256,
            Status: d.Status,
            IsReconciledWithVendorInvoice: d.IsReconciledWithVendorInvoice,
            ReconciledInvoiceFolio: d.ReconciledInvoiceFolio
        );

    private static FuelEcmPerformanceAuditDto MapEcmAuditToDto(FuelEcmPerformanceAudit a) =>
        new(
            Id: a.Id,
            CompanyId: a.CompanyId,
            UnitTractorId: a.UnitTractorId,
            TractorEconomicNumber: a.TractorEconomicNumber,
            DriverEmployeeId: a.DriverEmployeeId,
            DriverFullName: a.DriverFullName,
            AssignmentOrderId: a.AssignmentOrderId,
            AssignmentOrderFolio: a.AssignmentOrderFolio,
            RouteTargetKmPerLiter: a.RouteTargetKmPerLiter,
            EcmMeasuredKmPerLiter: a.EcmMeasuredKmPerLiter,
            PumpDispensedKmPerLiter: a.PumpDispensedKmPerLiter,
            VariancePercentage: a.VariancePercentage,
            FuelTheftSuspectedLiters: a.FuelTheftSuspectedLiters,
            AnomalyDetected: a.AnomalyDetected,
            AnomalyClassification: a.AnomalyClassification,
            InvestigationNotes: a.InvestigationNotes,
            IsInvestigated: a.IsInvestigated,
            InvestigatedByUsername: a.InvestigatedByUsername,
            InvestigatedAtUtc: a.InvestigatedAtUtc,
            CreatedAtUtc: a.CreatedAtUtc
        );

    private static ExternalFuelCardTransactionDto MapExternalCardToDto(ExternalFuelCardTransaction t) =>
        new(
            Id: t.Id,
            CompanyId: t.CompanyId,
            ProviderCardType: t.ProviderCardType,
            CardNumberMasked: t.CardNumberMasked,
            AuthorizationNumber: t.AuthorizationNumber,
            TransactionExternalId: t.TransactionExternalId,
            TransactionDateUtc: t.TransactionDateUtc,
            MerchantEstablishmentName: t.MerchantEstablishmentName,
            MerchantRfc: t.MerchantRfc,
            MerchantLocationCity: t.MerchantLocationCity,
            LitersPurchased: t.LitersPurchased,
            UnitPrice: t.UnitPrice,
            TotalAmountChargedMxn: t.TotalAmountChargedMxn,
            Currency: t.Currency,
            AssociatedUnitTractorId: t.AssociatedUnitTractorId,
            TractorEconomicNumber: t.TractorEconomicNumber,
            IsMatchedWithLocalVoucher: t.IsMatchedWithLocalVoucher
        );

    private static FuelTerminalPricingDto MapPricingToDto(FuelTerminalPricing p) =>
        new(
            Id: p.Id,
            CompanyId: p.CompanyId,
            TerminalZoneCode: p.TerminalZoneCode,
            TerminalZoneName: p.TerminalZoneName,
            FuelBrand: p.FuelBrand,
            BasePricePerLiterExTax: p.BasePricePerLiterExTax,
            IepsFiscalRate: p.IepsFiscalRate,
            IvaTaxRate: p.IvaTaxRate,
            FinalPumpPriceWithTax: p.FinalPumpPriceWithTax,
            EffectiveDateUtc: p.EffectiveDateUtc,
            IsCurrentActivePrice: p.IsCurrentActivePrice
        );
}
