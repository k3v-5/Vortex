namespace Vortex.Domain.Policies;

public interface ICrossBorderAndForeignTradePolicy
{
        int GetCustomsDeclarationValidationDays(int companyId);

        decimal GetMaxExchangeRateDeviationPercent(int companyId);

        bool RequireCommercialInvoiceCertificateOfOrigin(int companyId);

        bool RequireStrictIncotermValidation(int companyId);

        int GetMaxInterchangeInspectionToleranceHours(int companyId);

        (bool IsValid, string Reason) ValidateCustomsDeclarationNumber(string declarationNumber, string customsCode, string patent, int companyId);

        (bool IsValid, string Reason) ValidateTariffFraction(string fractionCode, int companyId);

        (bool IsValid, string Reason) ValidateExchangeRate(decimal exchangeRate, string currency, int companyId);

        (bool IsValid, string Reason) ValidateCarrierInterchange(string equipmentNumber, string equipmentType, string carrierCode, int companyId);
}
