using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IIntermodalAndCrossBorderPolicy
{
        (bool IsAllowed, string? Reason) ValidateForeignBoxInterchange(ForeignUnitInterchange unit);

        (bool IsAllowed, string? Reason) ValidateTeamCrew(TeamDriverCrew crew, bool isHazmatRequired, bool isCrossBorder);

        (bool IsAllowed, string? Reason) ValidateDollyCombination(DollyTrailerLink link);

        decimal GetTeamTripBonusRate(bool isCrossBorder);

        int GetMaxForeignBoxDwellDays();
}
