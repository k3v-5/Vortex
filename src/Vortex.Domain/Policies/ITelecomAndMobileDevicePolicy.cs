using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITelecomAndMobileDevicePolicy
{
    string PolicyName { get; }
    decimal MaximumAllowedMonthlyGigabytes { get; }
    bool RequiresStrictImeiLockForAppLogin { get; }
    bool RequiresSignedResponsiveAgreementBeforeHandover { get; }
    int GraceDaysForDeviceReturnOnTermination { get; }
    bool ValidateAssignment(TelecomAssignment assignment, out string validationError);
    bool ValidateAppAccess(TelecomMobileAppAccess access, string incomingImei, out string validationError);
}
