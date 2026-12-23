using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripValidationPolicy
{
    Result ValidateTripDispatch(AssignmentOrder order);
}
