using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private async Task<CommercialAgreementB1Profile?> LoadB1ProfileWithChildrenAsync(
        int companyId,
        int agreementId,
        bool trackChanges,
        CancellationToken ct)
    {
        IQueryable<CommercialAgreementB1Profile> q = _dbContext.CommercialAgreementB1Profiles;
        if (!trackChanges) q = q.AsNoTracking();

        return await q
            .Include(p => p.SaleCharges.Where(c => !c.IsDeleted))
            .Include(p => p.CategoryPays.Where(c => !c.IsDeleted))
            .Include(p => p.CategoryExtraPays.Where(c => !c.IsDeleted))
            .Include(p => p.Stretches.Where(s => !s.IsDeleted))
            .Include(p => p.Pickups.Where(pk => !pk.IsDeleted))
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.CommercialFreightAgreementId == agreementId && !p.IsDeleted, ct);
    }

    private static (decimal Pct, bool Warning) ComputeKmVariance(decimal billedKm, decimal operatingKm)
    {
        if (billedKm <= 0) return (0m, false);
        var diff = Math.Abs(operatingKm - billedKm);
        var pct = Math.Round(diff / billedKm * 100m, 2);
        return (pct, diff > billedKm * 0.1m);
    }

    private static void ApplyB1ProfileFields(
        CommercialAgreementB1Profile profile,
        SaveCommercialAgreementB1LegacyRequest req,
        string actor)
    {
        profile.BusinessUnitCode = req.BusinessUnitCode.Trim();
        profile.OriginLocationId = req.OriginLocationId;
        profile.OriginLocationName = req.OriginLocationName?.Trim() ?? string.Empty;
        profile.DestinationLocationId = req.DestinationLocationId;
        profile.DestinationLocationName = req.DestinationLocationName?.Trim() ?? string.Empty;
        profile.PositioningLocationId = req.PositioningLocationId;
        profile.PositioningLocationName = req.PositioningLocationName?.Trim();
        profile.RouteDistanceKm = req.RouteDistanceKm;
        profile.BilledKm = req.BilledKm;
        profile.OperatingKm = req.OperatingKm;
        profile.IsFullDouble = req.IsFullDouble;
        profile.IsDedicated = req.IsDedicated;
        profile.IsReturnTrip = req.IsReturnTrip;
        profile.TripType = req.TripType?.Trim() ?? string.Empty;
        profile.CargoType = req.CargoType.Trim();
        profile.TrailerType = req.TrailerType?.Trim() ?? string.Empty;
        profile.StampCartaPorteIngreso = req.StampCartaPorteIngreso;
        profile.StampCartaPorteTraslado = req.StampCartaPorteTraslado;
        profile.NoStampEmptyDispatch = req.NoStampEmptyDispatch;
        profile.ThirdPartyDepositCurrency = req.ThirdPartyDepositCurrency?.Trim();
        profile.MexicoCarrierCompanyId = req.MexicoCarrierCompanyId;
        profile.B1BeneficiaryId = req.B1BeneficiaryId;
        profile.TotalQuotedTollsMxn = req.TotalQuotedTollsMxn;
        profile.EstimatedTripHours = req.EstimatedTripHours;
        profile.HasUnbilledPendingOrders = req.HasUnbilledPendingOrders;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void ReplaceB1Children(
        CommercialAgreementB1Profile profile,
        int companyId,
        SaveCommercialAgreementB1LegacyRequest req,
        string actor)
    {
        if (req.SaleCharges != null)
        {
            foreach (var c in profile.SaleCharges.Where(x => !x.IsDeleted)) { c.IsDeleted = true; c.DeletedBy = actor; c.DeletedAtUtc = DateTime.UtcNow; }
            foreach (var input in req.SaleCharges)
            {
                var vat = Math.Round(input.Subtotal * (input.VatPercent / 100m), 2);
                var ret = Math.Round(input.Subtotal * (input.RetentionVatPercent / 100m), 2);
                profile.SaleCharges.Add(new CommercialAgreementSaleChargeB1
                {
                    CompanyId = companyId,
                    Side = string.IsNullOrWhiteSpace(input.Side) ? "MEX_CLIENT_INVOICE" : input.Side.Trim(),
                    ConceptId = input.ConceptId,
                    ConceptName = input.ConceptName.Trim(),
                    GroupedConceptId = input.GroupedConceptId,
                    UnitCategory = input.UnitCategory?.Trim(),
                    Subtotal = input.Subtotal,
                    VatPercent = input.VatPercent,
                    VatAmount = vat,
                    RetentionVatPercent = input.RetentionVatPercent,
                    RetentionAmount = ret,
                    TotalAmount = Math.Round(input.Subtotal + vat - ret, 2),
                    Currency = string.IsNullOrWhiteSpace(input.Currency) ? "MXN" : input.Currency.Trim().ToUpperInvariant(),
                    ExchangeRate = input.ExchangeRate > 0 ? input.ExchangeRate : 1m,
                    SortOrder = input.SortOrder,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        ReplaceB1OperationalChildren(profile, companyId, req, actor);
    }

    private static void ReplaceB1OperationalChildren(
        CommercialAgreementB1Profile profile,
        int companyId,
        SaveCommercialAgreementB1LegacyRequest req,
        string actor)
    {
        if (req.CategoryPays != null)
        {
            foreach (var p in profile.CategoryPays.Where(x => !x.IsDeleted)) { p.IsDeleted = true; p.DeletedBy = actor; p.DeletedAtUtc = DateTime.UtcNow; }
            foreach (var input in req.CategoryPays)
            {
                profile.CategoryPays.Add(new CommercialAgreementVehicleCategoryPay
                {
                    CompanyId = companyId,
                    VehicleCategoryId = input.VehicleCategoryId,
                    CategoryName = input.CategoryName.Trim(),
                    OperatorPayAmount = input.OperatorPayAmount,
                    Currency = string.IsNullOrWhiteSpace(input.Currency) ? "MXN" : input.Currency.Trim().ToUpperInvariant(),
                    ExchangeRate = input.ExchangeRate > 0 ? input.ExchangeRate : 1m,
                    Reembark1Pay = input.Reembark1Pay,
                    Reembark2Pay = input.Reembark2Pay,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        if (req.CategoryExtraPays != null)
        {
            foreach (var p in profile.CategoryExtraPays.Where(x => !x.IsDeleted)) { p.IsDeleted = true; p.DeletedBy = actor; p.DeletedAtUtc = DateTime.UtcNow; }
            foreach (var input in req.CategoryExtraPays)
            {
                profile.CategoryExtraPays.Add(new CommercialAgreementCategoryExtraPay
                {
                    CompanyId = companyId,
                    ExpenseConceptId = input.ExpenseConceptId,
                    VehicleCategoryId = input.VehicleCategoryId,
                    CategoryName = input.CategoryName.Trim(),
                    AdditionalPayAmount = input.AdditionalPayAmount,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        if (req.Stretches != null)
        {
            foreach (var s in profile.Stretches.Where(x => !x.IsDeleted)) { s.IsDeleted = true; s.DeletedBy = actor; s.DeletedAtUtc = DateTime.UtcNow; }
            foreach (var input in req.Stretches)
            {
                profile.Stretches.Add(new CommercialAgreementStretch
                {
                    CompanyId = companyId,
                    StretchId = input.StretchId,
                    StretchName = input.StretchName.Trim(),
                    SortOrder = input.SortOrder,
                    IsTariff2 = input.IsTariff2,
                    IsUnbilledKm = input.IsUnbilledKm,
                    IsConfirmed = input.IsConfirmed,
                    IsReturn = input.IsReturn,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        if (req.Pickups != null)
        {
            foreach (var pk in profile.Pickups.Where(x => !x.IsDeleted)) { pk.IsDeleted = true; pk.DeletedBy = actor; pk.DeletedAtUtc = DateTime.UtcNow; }
            foreach (var input in req.Pickups)
            {
                profile.Pickups.Add(new CommercialAgreementPickup
                {
                    CompanyId = companyId,
                    PickupClientId = input.PickupClientId,
                    PickupClientName = input.PickupClientName.Trim(),
                    DistributorId = input.DistributorId,
                    Amount = input.Amount,
                    SortOrder = input.SortOrder,
                    CreatedBy = actor,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }
    }

    private static CommercialAgreementB1Profile CloneProfileAndChildren(
        CommercialAgreementB1Profile src,
        int targetCompanyId,
        int targetAgreementId,
        string actor)
    {
        var copy = new CommercialAgreementB1Profile
        {
            CompanyId = targetCompanyId,
            CommercialFreightAgreementId = targetAgreementId,
            BusinessUnitCode = src.BusinessUnitCode,
            OriginLocationId = src.OriginLocationId,
            OriginLocationName = src.OriginLocationName,
            DestinationLocationId = src.DestinationLocationId,
            DestinationLocationName = src.DestinationLocationName,
            PositioningLocationId = src.PositioningLocationId,
            PositioningLocationName = src.PositioningLocationName,
            RouteDistanceKm = src.RouteDistanceKm,
            BilledKm = src.BilledKm,
            OperatingKm = src.OperatingKm,
            IsFullDouble = src.IsFullDouble,
            IsDedicated = src.IsDedicated,
            IsReturnTrip = src.IsReturnTrip,
            TripType = src.TripType,
            CargoType = src.CargoType,
            TrailerType = src.TrailerType,
            StampCartaPorteIngreso = src.StampCartaPorteIngreso,
            StampCartaPorteTraslado = src.StampCartaPorteTraslado,
            NoStampEmptyDispatch = src.NoStampEmptyDispatch,
            ThirdPartyDepositCurrency = src.ThirdPartyDepositCurrency,
            MexicoCarrierCompanyId = src.MexicoCarrierCompanyId,
            B1BeneficiaryId = src.B1BeneficiaryId,
            TotalQuotedTollsMxn = src.TotalQuotedTollsMxn,
            EstimatedTripHours = src.EstimatedTripHours,
            DieselCostMxn = src.DieselCostMxn,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        foreach (var c in src.SaleCharges.Where(x => !x.IsDeleted))
            copy.SaleCharges.Add(new CommercialAgreementSaleChargeB1 { CompanyId = targetCompanyId, Side = c.Side, ConceptId = c.ConceptId, ConceptName = c.ConceptName, GroupedConceptId = c.GroupedConceptId, UnitCategory = c.UnitCategory, Subtotal = c.Subtotal, VatPercent = c.VatPercent, VatAmount = c.VatAmount, RetentionVatPercent = c.RetentionVatPercent, RetentionAmount = c.RetentionAmount, TotalAmount = c.TotalAmount, Currency = c.Currency, ExchangeRate = c.ExchangeRate, SortOrder = c.SortOrder, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow });
        foreach (var p in src.CategoryPays.Where(x => !x.IsDeleted))
            copy.CategoryPays.Add(new CommercialAgreementVehicleCategoryPay { CompanyId = targetCompanyId, VehicleCategoryId = p.VehicleCategoryId, CategoryName = p.CategoryName, OperatorPayAmount = p.OperatorPayAmount, Currency = p.Currency, ExchangeRate = p.ExchangeRate, Reembark1Pay = p.Reembark1Pay, Reembark2Pay = p.Reembark2Pay, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow });
        foreach (var ep in src.CategoryExtraPays.Where(x => !x.IsDeleted))
            copy.CategoryExtraPays.Add(new CommercialAgreementCategoryExtraPay { CompanyId = targetCompanyId, ExpenseConceptId = ep.ExpenseConceptId, VehicleCategoryId = ep.VehicleCategoryId, CategoryName = ep.CategoryName, AdditionalPayAmount = ep.AdditionalPayAmount, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow });
        foreach (var s in src.Stretches.Where(x => !x.IsDeleted))
            copy.Stretches.Add(new CommercialAgreementStretch { CompanyId = targetCompanyId, StretchId = s.StretchId, StretchName = s.StretchName, SortOrder = s.SortOrder, IsTariff2 = s.IsTariff2, IsUnbilledKm = s.IsUnbilledKm, IsConfirmed = s.IsConfirmed, IsReturn = s.IsReturn, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow });
        foreach (var pk in src.Pickups.Where(x => !x.IsDeleted))
            copy.Pickups.Add(new CommercialAgreementPickup { CompanyId = targetCompanyId, PickupClientId = pk.PickupClientId, PickupClientName = pk.PickupClientName, DistributorId = pk.DistributorId, Amount = pk.Amount, SortOrder = pk.SortOrder, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow });
        return copy;
    }

    private static CommercialAgreementB1LegacyDto MapAgreementB1ToDto(
        CommercialFreightAgreement agreement,
        CommercialAgreementB1Profile? p,
        string message)
    {
        var billed = p?.BilledKm ?? 0m;
        var operating = p?.OperatingKm ?? 0m;
        var (pct, warning) = ComputeKmVariance(billed, operating);

        return new CommercialAgreementB1LegacyDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementFolio,
            agreement.AgreementName,
            agreement.CustomerId,
            agreement.StartDateUtc,
            agreement.EndDateUtc,
            agreement.Status,
            p?.BusinessUnitCode ?? string.Empty,
            p?.OriginLocationId ?? 0,
            p?.OriginLocationName ?? string.Empty,
            p?.DestinationLocationId ?? 0,
            p?.DestinationLocationName ?? string.Empty,
            p?.PositioningLocationId,
            p?.PositioningLocationName,
            p?.RouteDistanceKm ?? 0m,
            billed,
            operating,
            pct,
            warning,
            p?.IsFullDouble ?? false,
            p?.IsDedicated ?? false,
            p?.IsReturnTrip ?? false,
            p?.TripType ?? string.Empty,
            p?.CargoType ?? string.Empty,
            p?.TrailerType ?? string.Empty,
            p?.StampCartaPorteIngreso ?? false,
            p?.StampCartaPorteTraslado ?? false,
            p?.NoStampEmptyDispatch ?? false,
            p?.ThirdPartyDepositCurrency,
            p?.MexicoCarrierCompanyId,
            p?.B1BeneficiaryId,
            p?.TotalQuotedTollsMxn ?? 0m,
            p?.EstimatedTripHours ?? 0m,
            p?.DieselCostMxn ?? 0m,
            p?.HasUnbilledPendingOrders ?? false,
            p?.SaleCharges.Where(x => !x.IsDeleted).OrderBy(x => x.SortOrder).Select(c => new CommercialAgreementSaleChargeB1Dto(c.Id, c.Side, c.ConceptId, c.ConceptName, c.GroupedConceptId, c.UnitCategory, c.Subtotal, c.VatPercent, c.VatAmount, c.RetentionVatPercent, c.RetentionAmount, c.TotalAmount, c.Currency, c.ExchangeRate, c.SortOrder)).ToList() ?? [],
            p?.CategoryPays.Where(x => !x.IsDeleted).Select(x => new CommercialAgreementVehicleCategoryPayDto(x.Id, x.VehicleCategoryId, x.CategoryName, x.OperatorPayAmount, x.Currency, x.ExchangeRate, x.Reembark1Pay, x.Reembark2Pay)).ToList() ?? [],
            p?.CategoryExtraPays.Where(x => !x.IsDeleted).Select(x => new CommercialAgreementCategoryExtraPayDto(x.Id, x.ExpenseConceptId, x.VehicleCategoryId, x.CategoryName, x.AdditionalPayAmount)).ToList() ?? [],
            p?.Stretches.Where(x => !x.IsDeleted).OrderBy(x => x.SortOrder).Select(x => new CommercialAgreementStretchDto(x.Id, x.StretchId, x.StretchName, x.SortOrder, x.IsTariff2, x.IsUnbilledKm, x.IsConfirmed, x.IsReturn)).ToList() ?? [],
            p?.Pickups.Where(x => !x.IsDeleted).OrderBy(x => x.SortOrder).Select(x => new CommercialAgreementPickupDto(x.Id, x.PickupClientId, x.PickupClientName, x.DistributorId, x.Amount, x.SortOrder)).ToList() ?? [],
            message);
    }
}
