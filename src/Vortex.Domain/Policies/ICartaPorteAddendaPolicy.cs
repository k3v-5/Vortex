using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ICartaPorteAddendaPolicy
{
    CartaPorteCfdiType DefaultCfdiType { get; }
    decimal ScaleWeightTolerancePercentage { get; }
    bool RequiresStrictHazMatValidation { get; }
    bool RequiresAutomotiveEdiPreValidation { get; }
    string SatComplementVersion { get; }

        (bool IsValid, string Message) ValidateCargoItem(CartaPorteCargoItem item);

        (bool IsValid, string Message) ValidateCorporateAddenda(CustomerCorporateAddenda addenda, CorporateAddendaLayoutConfig? config);

        decimal CalculateTotalWeight(decimal currentWeightKg, decimal cargoItemWeightKg);
}

public class DefaultCartaPorteAddendaPolicy : ICartaPorteAddendaPolicy
{
    public CartaPorteCfdiType DefaultCfdiType => CartaPorteCfdiType.Ingreso;
    public decimal ScaleWeightTolerancePercentage => 2.5m;
    public bool RequiresStrictHazMatValidation => false;
    public bool RequiresAutomotiveEdiPreValidation => false;
    public string SatComplementVersion => "3.1";

    public (bool IsValid, string Message) ValidateCargoItem(CartaPorteCargoItem item)
    {
        if (item.WeightInKg <= 0)
            return (false, "El peso de la mercancía debe ser mayor a 0 kg.");

        if (string.IsNullOrWhiteSpace(item.SatProductServiceCode))
            return (false, "La clave de producto o servicio SAT (c_ClaveProdServCP) es obligatoria.");

        if (item.IsHazardousMaterial && string.IsNullOrWhiteSpace(item.HazardousMaterialKey))
            return (false, "Para materiales peligrosos se debe indicar la clave oficial NOM-002-SCT / SAT.");

        return (true, "Mercancía validada para Carta Porte estándar.");
    }

    public (bool IsValid, string Message) ValidateCorporateAddenda(CustomerCorporateAddenda addenda, CorporateAddendaLayoutConfig? config)
    {
        if (string.IsNullOrWhiteSpace(addenda.VendorNumber))
            return (false, "El número de proveedor asignado por el cliente es mandatorio en la addenda.");

        if (string.IsNullOrWhiteSpace(addenda.PurchaseOrderNumber))
            return (false, "La orden de compra (P.O.) del cliente es mandatoria.");

        return (true, "Addenda validada para despacho comercial regular.");
    }

    public decimal CalculateTotalWeight(decimal currentWeightKg, decimal cargoItemWeightKg)
    {
        return currentWeightKg + cargoItemWeightKg;
    }
}

public class StrictProfileCartaPorteAddendaPolicy : ICartaPorteAddendaPolicy
{
    public CartaPorteCfdiType DefaultCfdiType => CartaPorteCfdiType.Ingreso;
    public decimal ScaleWeightTolerancePercentage => 1.0m;
    public bool RequiresStrictHazMatValidation => true;
    public bool RequiresAutomotiveEdiPreValidation => true;
    public string SatComplementVersion => "3.1";

    public (bool IsValid, string Message) ValidateCargoItem(CartaPorteCargoItem item)
    {
        if (item.WeightInKg <= 0)
            return (false, "El peso de la mercancía debe ser estrictamente positivo.");

        if (string.IsNullOrWhiteSpace(item.SatProductServiceCode))
            return (false, "Clave SAT mandatoria.");

        if (item.IsHazardousMaterial)
        {
            if (string.IsNullOrWhiteSpace(item.HazardousMaterialKey) || item.HazardousMaterialKey.Length < 4)
                return (false, "Para transporte HazMat Seguridad se exige clave ONU de 4 dígitos válida.");

            if (string.IsNullOrWhiteSpace(item.PackagingTypeKey))
                return (false, "Para materiales peligrosos se exige especificar el tipo de embalaje certificado SCT.");
        }

        return (true, "Mercancía certificada bajo protocolo HazMat & Seguridad.");
    }

    public (bool IsValid, string Message) ValidateCorporateAddenda(CustomerCorporateAddenda addenda, CorporateAddendaLayoutConfig? config)
    {
        if (string.IsNullOrWhiteSpace(addenda.VendorNumber))
            return (false, "Número de proveedor obligatorio.");

        if (string.IsNullOrWhiteSpace(addenda.PurchaseOrderNumber))
            return (false, "Número de P.O. mandatorio para trazabilidad EDI.");

        if (string.IsNullOrWhiteSpace(addenda.DistributionCenterCedis))
            return (false, "Se requiere la clave del CEDIS o planta automotriz de entrega.");

        return (true, "Addenda certificada para intercambio corporativo B2B/EDI.");
    }

    public decimal CalculateTotalWeight(decimal currentWeightKg, decimal cargoItemWeightKg)
    {
        return currentWeightKg + cargoItemWeightKg;
    }
}
