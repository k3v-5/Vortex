using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IBillingPolicy
{
    Result ValidateForStamping(Invoice invoice);
}
