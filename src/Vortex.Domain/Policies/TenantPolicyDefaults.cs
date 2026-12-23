using System;
using System.Collections.Generic;
using System.Linq;

namespace Vortex.Domain.Policies;

public static class TenantPolicyDefaults
{
    public const int StandardProfileId = 1;
    public const int SpecializedProfileId = 2;

    public static TPolicy? ResolveFromCollection<TPolicy>(
        IEnumerable<TPolicy> policies,
        long companyId,
        Func<TPolicy, long> profileIdSelector,
        bool? isSpecializedRule = null)
        where TPolicy : class
    {
        var targetId = isSpecializedRule == true
            ? SpecializedProfileId
            : StandardProfileId;
        return policies.FirstOrDefault(p => profileIdSelector(p) == targetId)
               ?? policies.FirstOrDefault();
    }
}
