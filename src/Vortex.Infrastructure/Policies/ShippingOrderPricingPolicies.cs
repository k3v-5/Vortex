using System;
using System.Text.RegularExpressions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultShippingOrderPricingPolicy : IShippingOrderPricingPolicy
{
    public decimal MaximumAllowedPriceVariancePercentage => 5.0m;

    public bool RequiresDualApprovalForPriceReduction(decimal previousTotal, decimal newTotal)
    {
        var reduction = previousTotal - newTotal;
        return reduction > 20000.0m;
    }

    public (bool IsValid, string Reason) ValidateCofeprisCargo(CofeprisSanitarySectorDetail cofeprisDetail)
    {
        if (cofeprisDetail == null)
            return (false, "El detalle sanitario COFEPRIS es obligatorio para productos regulados.");

        if (string.IsNullOrWhiteSpace(cofeprisDetail.SanitaryRegistrationNumber))
            return (false, "El número de registro sanitario o aviso de funcionamiento COFEPRIS es requerido.");

        if (cofeprisDetail.ExpirationDate <= DateTime.UtcNow)
            return (false, "El lote del producto COFEPRIS se encuentra caducado.");

        return (true, "Validación COFEPRIS estándar aprobada.");
    }

    public (bool IsValid, string Reason) ValidateInternationalBondedCargo(InternationalBondedCargoDetail customsDetail)
    {
        if (customsDetail == null)
            return (false, "El detalle aduanal de comercio exterior es requerido.");

        if (string.IsNullOrWhiteSpace(customsDetail.CustomsDeclarationNumber) || customsDetail.CustomsDeclarationNumber.Length < 7)
            return (false, "El número de pedimento aduanal debe contener al menos 7 caracteres.");

        return (true, "Validación de pedimento internacional aprobada.");
    }

    public int MaximumTankerWashCertificateValidityHours => 72;

    public bool IsTankerWashCertificateValid(DateTime washDateUtc, DateTime shipmentDateUtc)
    {
        var elapsed = shipmentDateUtc - washDateUtc;
        return elapsed.TotalHours >= 0 && elapsed.TotalHours <= MaximumTankerWashCertificateValidityHours;
    }
}

public class StrictProfileShippingOrderPricingPolicy : IShippingOrderPricingPolicy
{

    public decimal MaximumAllowedPriceVariancePercentage => 0.0m;

    public bool RequiresDualApprovalForPriceReduction(decimal previousTotal, decimal newTotal)
    {
        var reduction = previousTotal - newTotal;
        return reduction > 5000.0m; 
    }

    public (bool IsValid, string Reason) ValidateCofeprisCargo(CofeprisSanitarySectorDetail cofeprisDetail)
    {
        if (cofeprisDetail == null)
            return (false, "La auditoría sanitaria COFEPRIS Nivel 1 es obligatoria para este tenant.");

        if (string.IsNullOrWhiteSpace(cofeprisDetail.SanitaryRegistrationNumber) || cofeprisDetail.SanitaryRegistrationNumber.Trim().Length < 5)
            return (false, "Registro sanitario COFEPRIS inválido o incompleto.");

        if (string.IsNullOrWhiteSpace(cofeprisDetail.BatchNumber))
            return (false, "El número de lote del fabricante es mandatorio para trazabilidad farmacéutica.");

        if (cofeprisDetail.ExpirationDate <= DateTime.UtcNow.AddDays(30))
            return (false, "El producto COFEPRIS tiene una vigencia menor a 30 días, requiere aprobación de calidad.");

        if (cofeprisDetail.RequiredTemperatureMinC > cofeprisDetail.RequiredTemperatureMaxC)
            return (false, "El rango de temperatura de cadena de frío es incoherente.");

        return (true, "Certificación sanitaria COFEPRIS Nivel 1 aprobada con cadena de frío validada.");
    }

    public (bool IsValid, string Reason) ValidateInternationalBondedCargo(InternationalBondedCargoDetail customsDetail)
    {
        if (customsDetail == null)
            return (false, "El detalle aduanal Seguridad / FAST es obligatorio.");

        var pedimento = customsDetail.CustomsDeclarationNumber?.Replace(" ", "").Replace("-", "") ?? string.Empty;

        if (pedimento.Length != 15 || !Regex.IsMatch(pedimento, @"^\d{15}$"))
            return (false, "El pedimento aduanal debe contener exactamente 15 dígitos numéricos conforme al Anexo 22 del SAT.");

        if (string.IsNullOrWhiteSpace(customsDetail.CustomsOfficeCode) || customsDetail.CustomsOfficeCode.Length != 3)
            return (false, "La clave de aduana debe ser de 3 dígitos (ej. 240 Nuevo Laredo).");

        return (true, "Pedimento aduanal SAT / Seguridad validado exitosamente.");
    }

    public int MaximumTankerWashCertificateValidityHours => 24;

    public bool IsTankerWashCertificateValid(DateTime washDateUtc, DateTime shipmentDateUtc)
    {
        var elapsed = shipmentDateUtc - washDateUtc;
        return elapsed.TotalHours >= 0 && elapsed.TotalHours <= MaximumTankerWashCertificateValidityHours;
    }
}
