using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ICollectionsAndAgingPolicy
{
    int StandardCreditDays { get; }
    int MaxOverdueToleranceDays { get; }
    decimal MinimumComplianceForecastThreshold { get; }

    AgingBucketRange DetermineBucket(DateTime dueDateUtc, DateTime asOfDateUtc, out int overdueDays);

    (bool IsBlocked, string Reason) EvaluateCustomerCreditStanding(
        decimal totalOutstandingBalance,
        decimal overdueBalance,
        int maxOverdueDays,
        decimal creditLimit);

    (bool IsValid, List<string> ValidationErrors) ValidateRetailAddenda(RetailInvoiceAddenda addenda);

    string GenerateForecastClosingDigitalSeal(
        string forecastFolio,
        DateTime cutoffDateUtc,
        decimal totalProjectedAmount,
        decimal totalCollectedAmount,
        decimal complianceRatePercentage,
        string closedByUsername,
        int companyId);
}

public class DefaultCollectionsAndAgingPolicy : ICollectionsAndAgingPolicy
{
    public int StandardCreditDays => 30;
    public int MaxOverdueToleranceDays => 30; 
    public decimal MinimumComplianceForecastThreshold => 70.0m;

    public AgingBucketRange DetermineBucket(DateTime dueDateUtc, DateTime asOfDateUtc, out int overdueDays)
    {
        var diff = (asOfDateUtc.Date - dueDateUtc.Date).Days;
        overdueDays = Math.Max(0, diff);

        if (diff <= -16) return AgingBucketRange.Corriente0a15;
        if (diff <= 0) return AgingBucketRange.Corriente16a30;
        if (diff <= 30) return AgingBucketRange.Vencido1a30;
        if (diff <= 60) return AgingBucketRange.Vencido31a60;
        if (diff <= 90) return AgingBucketRange.Vencido61a90;
        return AgingBucketRange.VencidoMasDe90;
    }

    public (bool IsBlocked, string Reason) EvaluateCustomerCreditStanding(
        decimal totalOutstandingBalance,
        decimal overdueBalance,
        int maxOverdueDays,
        decimal creditLimit)
    {
        if (creditLimit > 0 && totalOutstandingBalance > creditLimit)
        {
            return (true, $"Límite de crédito comercial excedido: Saldo ${totalOutstandingBalance:N2} > Límite ${creditLimit:N2}");
        }

        if (maxOverdueDays > MaxOverdueToleranceDays && overdueBalance > 5000.0m)
        {
            return (true, $"Cartera vencida crítica: Facturas con {maxOverdueDays} días de vencimiento (Saldo vencido: ${overdueBalance:N2})");
        }

        return (false, string.Empty);
    }

    public (bool IsValid, List<string> ValidationErrors) ValidateRetailAddenda(RetailInvoiceAddenda addenda)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(addenda.PurchaseOrderNumber))
        {
            errors.Add("El número de orden de compra (Purchase Order) es mandatorio para addendas comerciales.");
        }

        if (string.IsNullOrWhiteSpace(addenda.VendorGlnNumber) && string.IsNullOrWhiteSpace(addenda.CustomerCode))
        {
            errors.Add("Se requiere al menos el código de cliente o número GLN del emisor.");
        }

        return (errors.Count == 0, errors);
    }

    public string GenerateForecastClosingDigitalSeal(
        string forecastFolio,
        DateTime cutoffDateUtc,
        decimal totalProjectedAmount,
        decimal totalCollectedAmount,
        decimal complianceRatePercentage,
        string closedByUsername,
        int companyId)
    {
        var rawData = $"{forecastFolio}|{cutoffDateUtc:yyyyMMddHHmmss}|{totalProjectedAmount:F2}|{totalCollectedAmount:F2}|{complianceRatePercentage:F2}|{closedByUsername}|{companyId}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileCollectionsAndAgingPolicy : ICollectionsAndAgingPolicy
{
    public int StandardCreditDays => 15;
    public int MaxOverdueToleranceDays => 5; 
    public decimal MinimumComplianceForecastThreshold => 85.0m;

    public AgingBucketRange DetermineBucket(DateTime dueDateUtc, DateTime asOfDateUtc, out int overdueDays)
    {
        var diff = (asOfDateUtc.Date - dueDateUtc.Date).Days;
        overdueDays = Math.Max(0, diff);

        if (diff <= -8) return AgingBucketRange.Corriente0a15;
        if (diff <= 0) return AgingBucketRange.Corriente16a30;
        if (diff <= 15) return AgingBucketRange.Vencido1a30;
        if (diff <= 30) return AgingBucketRange.Vencido31a60;
        if (diff <= 60) return AgingBucketRange.Vencido61a90;
        return AgingBucketRange.VencidoMasDe90;
    }

    public (bool IsBlocked, string Reason) EvaluateCustomerCreditStanding(
        decimal totalOutstandingBalance,
        decimal overdueBalance,
        int maxOverdueDays,
        decimal creditLimit)
    {
        if (creditLimit > 0 && totalOutstandingBalance > creditLimit)
        {
            return (true, $"Límite Seguridad estricto excedido: Saldo ${totalOutstandingBalance:N2} > Límite ${creditLimit:N2}");
        }

        if (maxOverdueDays > MaxOverdueToleranceDays && overdueBalance > 0m)
        {
            return (true, $"Bloqueo estricto Seguridad por mora: Facturas vencidas por {maxOverdueDays} días (Tolerancia máxima: {MaxOverdueToleranceDays} días)");
        }

        return (false, string.Empty);
    }

    public (bool IsValid, List<string> ValidationErrors) ValidateRetailAddenda(RetailInvoiceAddenda addenda)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(addenda.PurchaseOrderNumber))
            errors.Add("Addenda Retail Seguridad exige número oficial de orden de compra.");

        if (string.IsNullOrWhiteSpace(addenda.VendorGlnNumber))
            errors.Add("Addenda Retail Seguridad exige código global de locación (GLN) del proveedor.");

        if (string.IsNullOrWhiteSpace(addenda.DeliveryStoreOrCedisCode))
            errors.Add("Addenda Retail Seguridad exige código de tienda de entrega o Cedis.");

        if (string.IsNullOrWhiteSpace(addenda.DockAppointmentNumber))
            errors.Add("Addenda Retail Seguridad exige folio de cita de descarga en rampa (Dock Appointment).");

        return (errors.Count == 0, errors);
    }

    public string GenerateForecastClosingDigitalSeal(
        string forecastFolio,
        DateTime cutoffDateUtc,
        decimal totalProjectedAmount,
        decimal totalCollectedAmount,
        decimal complianceRatePercentage,
        string closedByUsername,
        int companyId)
    {
        var rawData = $"SPECIALIZED-VTXSEC-AR|{forecastFolio}|{cutoffDateUtc:yyyyMMddHHmmss}|{totalProjectedAmount:F2}|{totalCollectedAmount:F2}|{complianceRatePercentage:F2}|{closedByUsername}|{companyId}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
