namespace Vortex.Domain.Policies;

public interface ICfdiCartaPortePolicy
{
    int CompanyId { get; }

        string GetDefaultCcpVersion();

        bool RequireStrictInsuranceValidation();

        bool AllowSelfTransportTraslado();

        decimal GetMaxAllowableWeightDeviationPercentage();

        bool RequireHmacTokenForOperations();

        string GenerateCartaPorteHmac(string folio, string satUuid, decimal totalWeightKg, string secretKey);
}
