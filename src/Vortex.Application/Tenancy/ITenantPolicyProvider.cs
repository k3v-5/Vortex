namespace Vortex.Application.Tenancy;

public interface ITenantPolicyProvider
{
    TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class;

    Task<string?> GetRuleValueAsync(int companyId, string ruleKey, CancellationToken cancellationToken = default)
        => Task.FromResult<string?>(null);

    Task<T?> GetRuleValueAsync<T>(int companyId, string ruleKey, T? defaultValue = default, CancellationToken cancellationToken = default)
        => Task.FromResult(defaultValue);

    Task<bool> IsRuleActiveAsync(int companyId, string ruleKey, CancellationToken cancellationToken = default)
        => Task.FromResult(false);

    Task<IReadOnlyDictionary<string, string>> GetRulesForCompanyAsync(int companyId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>());
}
