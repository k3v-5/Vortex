using System;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultBeneficiaryMasterPolicy : IBeneficiaryMasterPolicy
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{6}[A-Z0-9]{3}$", RegexOptions.Compiled);

    public Result<bool> ValidateBeneficiaryTaxData(BeneficiaryMaster beneficiary, BeneficiaryTaxAndFiscalProfile profile)
    {
        if (beneficiary == null)
            return Result<bool>.Failure("El beneficiario especificado es nulo.");

        if (string.IsNullOrWhiteSpace(beneficiary.TaxId))
            return Result<bool>.Failure("El RFC o Tax ID del beneficiario es obligatorio.");

        if (beneficiary.Nationality == "MEXICANA" && !RfcRegex.IsMatch(beneficiary.TaxId.Trim().ToUpperInvariant()))
            return Result<bool>.Failure($"El RFC '{beneficiary.TaxId}' no cumple con el formato oficial del SAT (12 o 13 caracteres alfanuméricos).");

        if (string.IsNullOrWhiteSpace(profile.PostalCode) || profile.PostalCode.Length != 5)
            return Result<bool>.Failure("El código postal fiscal ante el SAT debe contener exactamente 5 dígitos.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBankAccountClabe(string clabe, string bankCodeSat)
    {
        if (string.IsNullOrWhiteSpace(clabe))
            return Result<bool>.Failure("La cuenta CLABE no puede estar vacía.");

        var cleanClabe = clabe.Trim();
        if (cleanClabe.Length != 18 || !long.TryParse(cleanClabe, out _))
            return Result<bool>.Failure("La cuenta CLABE interbancaria debe componerse de exactamente 18 dígitos numéricos.");

        return Result<bool>.Success(true);
    }

    public bool RequiresDualApprovalForBankChange() => false;

    public bool RequiresSatOpinion32DVerification() => false;

    public int GetDefaultCreditDays() => 30;

    public decimal GetDefaultCreditLimit() => 100000.00m;
}

public class StrictProfileBeneficiaryMasterPolicy : IBeneficiaryMasterPolicy
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{6}[A-Z0-9]{3}$", RegexOptions.Compiled);

    public Result<bool> ValidateBeneficiaryTaxData(BeneficiaryMaster beneficiary, BeneficiaryTaxAndFiscalProfile profile)
    {
        if (beneficiary == null)
            return Result<bool>.Failure("El beneficiario especificado es nulo.");

        if (string.IsNullOrWhiteSpace(beneficiary.TaxId))
            return Result<bool>.Failure("[Política Especializada] El RFC es de carácter obligatorio para todo contratista o proveedor.");

        var rfc = beneficiary.TaxId.Trim().ToUpperInvariant();
        if (beneficiary.Nationality == "MEXICANA" && !RfcRegex.IsMatch(rfc))
            return Result<bool>.Failure($"[Política Especializada] El RFC '{rfc}' no cumple con la estructura fiscal exigida por el SAT.");

        if (string.IsNullOrWhiteSpace(profile.FiscalRegimeSat))
            return Result<bool>.Failure("[Política Especializada] Debe especificarse la clave del Régimen Fiscal SAT del beneficiario (CFDI 4.0).");

        if (string.IsNullOrWhiteSpace(profile.PostalCode) || profile.PostalCode.Length != 5)
            return Result<bool>.Failure("[Política Especializada] El código postal fiscal debe constar de 5 dígitos validados con el catálogo sepomex.");

        if (RequiresSatOpinion32DVerification())
        {
            if (!profile.HasPositiveOpinion32D)
                return Result<bool>.Failure("[Política Especializada Compliance] El beneficiario requiere Opinión de Cumplimiento de Obligaciones Fiscales (Art. 32-D CFF) en sentido POSITIVO.");

            if (profile.Opinion32DExpirationUtc.HasValue && profile.Opinion32DExpirationUtc.Value < DateTime.UtcNow)
                return Result<bool>.Failure("[Política Especializada Compliance] La Opinión del 32-D CFF ha expirado (antigüedad máxima permitida: 30 días naturales).");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateBankAccountClabe(string clabe, string bankCodeSat)
    {
        if (string.IsNullOrWhiteSpace(clabe))
            return Result<bool>.Failure("[Política Especializada] La clave interbancaria CLABE es obligatoria.");

        var clean = clabe.Trim();
        if (clean.Length != 18 || !long.TryParse(clean, out _))
            return Result<bool>.Failure("[Política Especializada] La CLABE bancaria debe tener estrictamente 18 dígitos numéricos.");

        if (!string.IsNullOrWhiteSpace(bankCodeSat) && !clean.StartsWith(bankCodeSat))
            return Result<bool>.Failure($"[Política Especializada] Los primeros 3 dígitos de la CLABE ({clean[..3]}) no coinciden con la clave SAT de la institución ({bankCodeSat}).");

        int[] weights = { 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7 };
        int sum = 0;
        for (int i = 0; i < 17; i++)
        {
            int digit = clean[i] - '0';
            sum += (digit * weights[i]) % 10;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        int expectedCheckDigit = clean[17] - '0';

        if (checkDigit != expectedCheckDigit)
            return Result<bool>.Failure($"[Política Especializada] El dígito verificador de la CLABE es inválido (esperado: {checkDigit}, recibido: {expectedCheckDigit}).");

        return Result<bool>.Success(true);
    }

    public bool RequiresDualApprovalForBankChange() => true;

    public bool RequiresSatOpinion32DVerification() => true;

    public int GetDefaultCreditDays() => 45;

    public decimal GetDefaultCreditLimit() => 250000.00m;
}
