using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ISubcontractorCarrierPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

        Result<bool> ValidateCarrierForAssignment(SubcontractorCarrier carrier);

        Result<bool> ValidateVehicleAssignment(SubcontractorVehicleAssignment assignment);

        Result<bool> ValidateTripAgreement(SubcontractorTripAgreement agreement);

        Result<bool> ValidateAdvancePayment(SubcontractorTripAgreement agreement, decimal advanceAmount);

    Result<bool> ValidateInvoiceReconciliation(SubcontractorTripAgreement agreement, decimal providerInvoiceAmount);
}
