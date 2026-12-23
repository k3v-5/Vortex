using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IYardYmsPolicy
{
    int CompanyId { get; }
    int StandardFreeStayHours { get; }
    decimal HourlyDemurrageStayRate { get; }
    bool RequiresCipat17Points { get; }
    decimal MaxAllowedVarianceForManeuverReconciliation { get; }
    bool RequiresHmacDigitalSignature { get; }

    decimal CalculateStayCost(DateTime entryUtc, DateTime? exitUtc, int freeHours, decimal hourlyRate);
    bool ValidateManeuverVoucherReconciliation(decimal voucherAmount, decimal invoiceAmount, decimal variance, out string validationError);
    bool CanAuthorizeVehicleExit(YardVehicleStayRecord stay, out string validationError);
}
