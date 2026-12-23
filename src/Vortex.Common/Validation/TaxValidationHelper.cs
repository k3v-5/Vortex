using System.Text.RegularExpressions;
using Vortex.Common.Results;

namespace Vortex.Common.Validation;

public static partial class TaxValidationHelper
{

    [GeneratedRegex(@"^[A-ZÑ&]{4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled)]
    private static partial Regex RfcFisicaRegex();

    [GeneratedRegex(@"^[A-ZÑ&]{3}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled)]
    private static partial Regex RfcMoralRegex();

    public const string RfcGenericoNacional = "XAXX010101000";
    public const string RfcGenericoExtranjero = "XEXX010101000";

    [GeneratedRegex(@"^[A-Z][AEIOUX][A-Z]{2}\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[HM](AS|BC|BS|CC|CL|CM|CS|CH|DF|DG|GT|GR|HG|JC|MC|MN|MS|NT|NL|OC|PL|QT|QR|SP|SL|SR|TC|TS|TL|VZ|YN|ZS|NE)[B-DF-HJ-NP-TV-Z]{3}[A-Z0-9]\d$", RegexOptions.Compiled)]
    private static partial Regex CurpRegex();

    [GeneratedRegex(@"^\d{5}$", RegexOptions.Compiled)]
    private static partial Regex CodigoPostalRegex();

        public static string NormalizeRfc(string? rfc)
    {
        if (string.IsNullOrWhiteSpace(rfc)) return string.Empty;
        return rfc.Trim()
                  .Replace("-", string.Empty)
                  .Replace(" ", string.Empty)
                  .ToUpperInvariant();
    }

        public static Result<string> ValidateRfc(string? rfc)
    {
        var normalized = NormalizeRfc(rfc);
        if (string.IsNullOrEmpty(normalized))
            return Result<string>.Failure("El RFC no puede estar vacío.", "RFC_EMPTY");

        if (normalized is RfcGenericoNacional or RfcGenericoExtranjero)
            return Result<string>.Success(normalized);

        if (normalized.Length == 12 && RfcMoralRegex().IsMatch(normalized))
            return Result<string>.Success(normalized);

        if (normalized.Length == 13 && RfcFisicaRegex().IsMatch(normalized))
            return Result<string>.Success(normalized);

        return Result<string>.Failure($"El RFC '{rfc}' no cumple con el formato oficial del SAT (12 o 13 caracteres alfanuméricos válidos).", "RFC_INVALID_FORMAT");
    }

        public static bool IsValidRfc(string? rfc) => ValidateRfc(rfc).IsSuccess;

        public static Result<string> ValidateCurp(string? curp)
    {
        if (string.IsNullOrWhiteSpace(curp))
            return Result<string>.Failure("La CURP no puede estar vacía.", "CURP_EMPTY");

        var normalized = curp.Trim().ToUpperInvariant();
        if (CurpRegex().IsMatch(normalized))
            return Result<string>.Success(normalized);

        return Result<string>.Failure($"La CURP '{curp}' no tiene una estructura válida según RENAPO.", "CURP_INVALID_FORMAT");
    }

        public static bool IsValidPostalCode(string? cp)
    {
        if (string.IsNullOrWhiteSpace(cp)) return false;
        return CodigoPostalRegex().IsMatch(cp.Trim());
    }
}
