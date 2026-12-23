using System.Text.RegularExpressions;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCrossBorderAndForeignTradePolicy : ICrossBorderAndForeignTradePolicy
{
    private static readonly HashSet<string> AllowedIncoterms = new(StringComparer.OrdinalIgnoreCase)
    {
        "CIF", "FOB", "DDP", "DAP", "FCA", "CPT", "CIP", "EXW"
    };

    public virtual int GetCustomsDeclarationValidationDays(int companyId) => 30;

    public virtual decimal GetMaxExchangeRateDeviationPercent(int companyId) => 5.0m; 

    public virtual bool RequireCommercialInvoiceCertificateOfOrigin(int companyId) => false;

    public virtual bool RequireStrictIncotermValidation(int companyId) => true;

    public virtual int GetMaxInterchangeInspectionToleranceHours(int companyId) => 48;

    public virtual (bool IsValid, string Reason) ValidateCustomsDeclarationNumber(string declarationNumber, string customsCode, string patent, int companyId)
    {
        if (string.IsNullOrWhiteSpace(declarationNumber))
        {
            return (false, "El número de pedimento no puede estar vacío.");
        }

        string cleanNumber = Regex.Replace(declarationNumber, @"[^\d]", "");
        if (cleanNumber.Length != 15)
        {
            return (false, $"El pedimento aduanal debe contener exactamente 15 dígitos numéricos (actual: {cleanNumber.Length}). Formato: AA SS PPPP D XXXXXX.");
        }

        if (!string.IsNullOrWhiteSpace(customsCode))
        {
            string customsPrefix = cleanNumber.Substring(2, 2);
            string cleanCustoms = Regex.Replace(customsCode, @"[^\d]", "");
            string expectedCustoms = cleanCustoms.Length >= 2 ? cleanCustoms.Substring(0, 2) : cleanCustoms.PadLeft(2, '0');

            if (customsPrefix != expectedCustoms)
            {
                return (false, $"El código de aduana en el pedimento ({customsPrefix}) no coincide con la aduana registrada ({expectedCustoms}).");
            }
        }

        if (!string.IsNullOrWhiteSpace(patent))
        {
            string patentPart = cleanNumber.Substring(4, 4);
            string cleanPatent = Regex.Replace(patent, @"[^\d]", "");
            string expectedPatent = cleanPatent.PadLeft(4, '0');
            if (expectedPatent.Length > 4)
            {
                expectedPatent = expectedPatent.Substring(expectedPatent.Length - 4);
            }

            if (patentPart != expectedPatent)
            {
                return (false, $"La patente aduanal en el pedimento ({patentPart}) no coincide con la patente del agente ({expectedPatent}).");
            }
        }

        return (true, "Pedimento aduanal validado conforme a la norma oficial SAT.");
    }

    public virtual (bool IsValid, string Reason) ValidateTariffFraction(string fractionCode, int companyId)
    {
        if (string.IsNullOrWhiteSpace(fractionCode))
        {
            return (false, "La fracción arancelaria no puede ser nula o vacía.");
        }

        string cleanFraction = Regex.Replace(fractionCode, @"[^\d]", "");
        if (cleanFraction.Length != 8 && cleanFraction.Length != 10)
        {
            return (false, $"La fracción arancelaria debe contener 8 dígitos (TIGIE tradicional) o 10 dígitos (TIGIE + NICO). Longitud actual: {cleanFraction.Length}.");
        }

        return (true, "Fracción arancelaria TIGIE/SAT válida.");
    }

    public virtual (bool IsValid, string Reason) ValidateExchangeRate(decimal exchangeRate, string currency, int companyId)
    {
        if (exchangeRate <= 0)
        {
            return (false, "El tipo de cambio debe ser estrictamente mayor a 0.");
        }

        if (string.Equals(currency, "USD", StringComparison.OrdinalIgnoreCase))
        {
            if (exchangeRate < 10.0m || exchangeRate > 40.0m)
            {
                return (false, $"El tipo de cambio en USD ({exchangeRate:F4}) se encuentra fuera del rango macroeconómico razonable [10.00 - 40.00].");
            }
        }

        return (true, "Tipo de cambio validado correctamente.");
    }

    public virtual (bool IsValid, string Reason) ValidateCarrierInterchange(string equipmentNumber, string equipmentType, string carrierCode, int companyId)
    {
        if (string.IsNullOrWhiteSpace(equipmentNumber))
        {
            return (false, "El número de remolque/chasis de intercambio no puede estar vacío.");
        }

        if (string.IsNullOrWhiteSpace(equipmentType))
        {
            return (false, "Debe especificarse el tipo de equipo transfronterizo (caja seca, termo, chasis, plataforma).");
        }

        if (string.IsNullOrWhiteSpace(carrierCode))
        {
            return (false, "Debe registrarse el código SCAC o transportista americano responsable del intercambio.");
        }

        return (true, "Boleta de intercambio de equipo validada correctamente.");
    }
}

public class StrictProfileCrossBorderAndForeignTradePolicy : DefaultCrossBorderAndForeignTradePolicy
{
    public override int GetCustomsDeclarationValidationDays(int companyId) => 15;

    public override decimal GetMaxExchangeRateDeviationPercent(int companyId) => 2.0m; 

    public override bool RequireCommercialInvoiceCertificateOfOrigin(int companyId) => true;

    public override int GetMaxInterchangeInspectionToleranceHours(int companyId) => 24;

    public override (bool IsValid, string Reason) ValidateCarrierInterchange(string equipmentNumber, string equipmentType, string carrierCode, int companyId)
    {
        var baseResult = base.ValidateCarrierInterchange(equipmentNumber, equipmentType, carrierCode, companyId);
        if (!baseResult.IsValid)
        {
            return baseResult;
        }

        if (carrierCode.Trim().Length < 4)
        {
            return (false, "En operaciones transfronterizas especializadas, el código de transportista debe ser un SCAC de 4 caracteres válido ante CBP/DOT.");
        }

        return (true, "Boleta de intercambio de equipo transfronterizo certificada bajo lineamientos Seguridad.");
    }
}
