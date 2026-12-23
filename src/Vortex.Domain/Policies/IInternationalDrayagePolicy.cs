using System;

namespace Vortex.Domain.Policies;

public interface IInternationalDrayagePolicy
{
    int CompanyId { get; }
    string CompanyName { get; }
    decimal StandardBridgeCrossingRateUsd { get; }
    decimal StandardEmptyTrailerDiscountPercent { get; }
    int DefaultInterchangeFreeDaysAllowed { get; }
    decimal DefaultDailyDemurrageChargeUsd { get; }
    bool EnforcesCbpAceManifestValidation { get; }
    bool EnforcesDodaPitaQrVerification { get; }

    (decimal SubtotalUsd, decimal VatRate, decimal VatAmount, decimal VatRetentionRate, decimal VatRetentionAmount, decimal TotalUsd) CalculateCrossBorderFreightInvoice(
        decimal baseRateUsd,
        bool isInternationalExportShuttle,
        decimal applicableVatRate);

    decimal CalculateDemurragePenalty(int totalDaysHeld, int freeDays, decimal dailyRateUsd);
}

public class DefaultInternationalDrayagePolicy : IInternationalDrayagePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes";
    public decimal StandardBridgeCrossingRateUsd => 220.00m;
    public decimal StandardEmptyTrailerDiscountPercent => 20.00m;
    public int DefaultInterchangeFreeDaysAllowed => 3;
    public decimal DefaultDailyDemurrageChargeUsd => 35.00m;
    public bool EnforcesCbpAceManifestValidation => false;
    public bool EnforcesDodaPitaQrVerification => true;

    public (decimal SubtotalUsd, decimal VatRate, decimal VatAmount, decimal VatRetentionRate, decimal VatRetentionAmount, decimal TotalUsd) CalculateCrossBorderFreightInvoice(
        decimal baseRateUsd,
        bool isInternationalExportShuttle,
        decimal applicableVatRate)
    {
        if (baseRateUsd <= 0)
            return (0m, 0m, 0m, 0m, 0m, 0m);

        var subtotal = baseRateUsd;

        if (isInternationalExportShuttle)
        {

            return (subtotal, 0.00m, 0.00m, 0.00m, 0.00m, subtotal);
        }

        var vatRate = applicableVatRate > 0 ? applicableVatRate : 16.00m;
        var vatAmount = Math.Round(subtotal * (vatRate / 100m), 2);
        var retentionRate = 4.00m;
        var retentionAmount = Math.Round(subtotal * (retentionRate / 100m), 2);
        var total = Math.Round(subtotal + vatAmount - retentionAmount, 2);

        return (subtotal, vatRate, vatAmount, retentionRate, retentionAmount, total);
    }

    public decimal CalculateDemurragePenalty(int totalDaysHeld, int freeDays, decimal dailyRateUsd)
    {
        var daysAllowed = freeDays > 0 ? freeDays : DefaultInterchangeFreeDaysAllowed;
        var rate = dailyRateUsd > 0 ? dailyRateUsd : DefaultDailyDemurrageChargeUsd;

        var chargeableDays = totalDaysHeld - daysAllowed;
        if (chargeableDays <= 0)
            return 0m;

        return Math.Round(chargeableDays * rate, 2);
    }
}

public class StrictProfileInternationalDrayagePolicy : IInternationalDrayagePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logistics (Seguridad / FAST Lane)";
    public decimal StandardBridgeCrossingRateUsd => 280.00m;
    public decimal StandardEmptyTrailerDiscountPercent => 15.00m;
    public int DefaultInterchangeFreeDaysAllowed => 2;
    public decimal DefaultDailyDemurrageChargeUsd => 50.00m;
    public bool EnforcesCbpAceManifestValidation => true;
    public bool EnforcesDodaPitaQrVerification => true;

    public (decimal SubtotalUsd, decimal VatRate, decimal VatAmount, decimal VatRetentionRate, decimal VatRetentionAmount, decimal TotalUsd) CalculateCrossBorderFreightInvoice(
        decimal baseRateUsd,
        bool isInternationalExportShuttle,
        decimal applicableVatRate)
    {
        if (baseRateUsd <= 0)
            return (0m, 0m, 0m, 0m, 0m, 0m);

        var subtotal = baseRateUsd;

        if (isInternationalExportShuttle)
        {
            return (subtotal, 0.00m, 0.00m, 0.00m, 0.00m, subtotal);
        }

        var vatRate = 8.00m;
        var vatAmount = Math.Round(subtotal * (vatRate / 100m), 2);
        var retentionRate = 4.00m;
        var retentionAmount = Math.Round(subtotal * (retentionRate / 100m), 2);
        var total = Math.Round(subtotal + vatAmount - retentionAmount, 2);

        return (subtotal, vatRate, vatAmount, retentionRate, retentionAmount, total);
    }

    public decimal CalculateDemurragePenalty(int totalDaysHeld, int freeDays, decimal dailyRateUsd)
    {
        var daysAllowed = freeDays > 0 ? freeDays : DefaultInterchangeFreeDaysAllowed;
        var rate = dailyRateUsd > 0 ? dailyRateUsd : DefaultDailyDemurrageChargeUsd;

        var chargeableDays = totalDaysHeld - daysAllowed;
        if (chargeableDays <= 0)
            return 0m;

        return Math.Round(chargeableDays * rate, 2);
    }
}
