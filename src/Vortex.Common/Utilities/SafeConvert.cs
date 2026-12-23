using System.Globalization;
using Vortex.Common.Results;

namespace Vortex.Common.Utilities;

public static class SafeConvert
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly CultureInfo MexicanCulture = CultureInfo.GetCultureInfo("es-MX");

    #region Integer Conversions

    public static bool TryInt32(object? value, out int result)
    {
        result = 0;
        if (value is null or DBNull) return false;

        if (value is int i)
        {
            result = i;
            return true;
        }

        if (value is long l && l is >= int.MinValue and <= int.MaxValue)
        {
            result = (int)l;
            return true;
        }

        if (value is short s)
        {
            result = s;
            return true;
        }

        if (value is byte b)
        {
            result = b;
            return true;
        }

        if (value is decimal dec && dec >= int.MinValue && dec <= int.MaxValue)
        {
            result = (int)dec;
            return true;
        }

        var str = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(str)) return false;

        return int.TryParse(str, NumberStyles.Integer, Invariant, out result) ||
               int.TryParse(str, NumberStyles.Integer, MexicanCulture, out result);
    }

    public static int ToInt32OrDefault(object? value, int defaultValue = 0)
    {
        return TryInt32(value, out var result) ? result : defaultValue;
    }

    public static Result<int> ToInt32(object? value, string fieldName = "Valor")
    {
        if (TryInt32(value, out var result))
            return Result<int>.Success(result);

        return Result<int>.Failure($"El campo '{fieldName}' no contiene un entero válido: '{value}'");
    }

    #endregion

    #region Long Conversions

    public static bool TryInt64(object? value, out long result)
    {
        result = 0;
        if (value is null or DBNull) return false;

        if (value is long l) { result = l; return true; }
        if (value is int i) { result = i; return true; }

        var str = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(str)) return false;

        return long.TryParse(str, NumberStyles.Integer, Invariant, out result) ||
               long.TryParse(str, NumberStyles.Integer, MexicanCulture, out result);
    }

    public static long ToInt64OrDefault(object? value, long defaultValue = 0)
    {
        return TryInt64(value, out var result) ? result : defaultValue;
    }

    #endregion

    #region Decimal Conversions (Critical for Invoicing / CFDI / Financial Operations)

    public static bool TryDecimal(object? value, out decimal result)
    {
        result = 0m;
        if (value is null or DBNull) return false;

        if (value is decimal d) { result = d; return true; }
        if (value is int i) { result = i; return true; }
        if (value is long l) { result = l; return true; }
        if (value is double dbl && !double.IsNaN(dbl) && !double.IsInfinity(dbl))
        {
            if (dbl > (double)decimal.MinValue && dbl < (double)decimal.MaxValue) { result = (decimal)dbl; return true; }
            return false;
        }

        var str = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(str)) return false;

        str = str.Replace("$", string.Empty).Replace(" ", string.Empty);

        return decimal.TryParse(str, NumberStyles.Number, Invariant, out result) ||
               decimal.TryParse(str, NumberStyles.Number, MexicanCulture, out result);
    }

    public static decimal ToDecimalOrDefault(object? value, decimal defaultValue = 0m)
    {
        return TryDecimal(value, out var result) ? result : defaultValue;
    }

    public static Result<decimal> ToDecimal(object? value, string fieldName = "Importe")
    {
        if (TryDecimal(value, out var result))
            return Result<decimal>.Success(result);

        return Result<decimal>.Failure($"El campo '{fieldName}' no contiene un número decimal válido: '{value}'");
    }

    #endregion

    #region Boolean Conversions

    public static bool TryBool(object? value, out bool result)
    {
        result = false;
        if (value is null or DBNull) return false;

        if (value is bool b) { result = b; return true; }
        if (value is int i) { result = i != 0; return true; }
        if (value is short s) { result = s != 0; return true; }
        if (value is byte by) { result = by != 0; return true; }

        var str = value.ToString()?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(str)) return false;

        if (str is "1" or "true" or "verdadero" or "si" or "s" or "yes" or "t")
        {
            result = true;
            return true;
        }

        if (str is "0" or "false" or "falso" or "no" or "n" or "f")
        {
            result = false;
            return true;
        }

        return false;
    }

    public static bool ToBoolOrDefault(object? value, bool defaultValue = false)
    {
        return TryBool(value, out var result) ? result : defaultValue;
    }

    #endregion

    #region DateTime Conversions

    public static bool TryDateTime(object? value, out DateTime result)
    {
        result = default;
        if (value is null or DBNull) return false;

        if (value is DateTime dt) { result = dt; return true; }
        if (value is DateTimeOffset dto) { result = dto.DateTime; return true; }

        var str = value.ToString()?.Trim();
        if (string.IsNullOrWhiteSpace(str)) return false;

        string[] commonMexicanFormats =
        [
            "yyyy-MM-dd",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.fffZ",
            "dd/MM/yyyy",
            "dd/MM/yyyy HH:mm:ss",
            "dd-MM-yyyy",
            "dd-MM-yyyy HH:mm:ss"
        ];

        return DateTime.TryParseExact(str, commonMexicanFormats, MexicanCulture, DateTimeStyles.None, out result) ||
               DateTime.TryParseExact(str, commonMexicanFormats, Invariant, DateTimeStyles.None, out result) ||
               DateTime.TryParse(str, MexicanCulture, DateTimeStyles.None, out result) ||
               DateTime.TryParse(str, Invariant, DateTimeStyles.None, out result);
    }

    public static DateTime? ToDateTimeOrNull(object? value)
    {
        return TryDateTime(value, out var result) ? result : null;
    }

    public static DateTime ToDateTimeOrDefault(object? value, DateTime defaultValue)
    {
        return TryDateTime(value, out var result) ? result : defaultValue;
    }

    #endregion

    #region String Conversions

    public static string ToStringOrEmpty(object? value)
    {
        if (value is null or DBNull) return string.Empty;
        return value.ToString()?.Trim() ?? string.Empty;
    }

    public static string? ToStringOrNull(object? value)
    {
        if (value is null or DBNull) return null;
        var str = value.ToString()?.Trim();
        return string.IsNullOrEmpty(str) ? null : str;
    }

    #endregion
}
