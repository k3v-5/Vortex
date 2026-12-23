using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSubcontractorCarrierPolicy : ISubcontractorCarrierPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Transportes - Política Estándar de Permisionarios y Terceros";

    public Result<bool> ValidateCarrierForAssignment(SubcontractorCarrier carrier)
    {
        if (carrier == null)
            return Result<bool>.Failure("El permisionario no puede ser nulo.");

        if (carrier.Status != SubcontractorCarrierStatus.Active)
            return Result<bool>.Failure($"El transportista permisionario {carrier.Code} no se encuentra en estado Activo (Estado actual: {carrier.Status}).");

        if (string.IsNullOrWhiteSpace(carrier.Rfc) || carrier.Rfc.Trim().Length < 12)
            return Result<bool>.Failure($"El permisionario {carrier.Code} debe contar con un RFC fiscal válido ante el SAT.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateVehicleAssignment(SubcontractorVehicleAssignment assignment)
    {
        if (assignment == null)
            return Result<bool>.Failure("La asignación vehicular del permisionario no puede ser nula.");

        if (string.IsNullOrWhiteSpace(assignment.UnitEconomicNumber))
            return Result<bool>.Failure("Debe especificarse el número económico de la unidad permisionaria.");

        if (string.IsNullOrWhiteSpace(assignment.UnitPlate))
            return Result<bool>.Failure("La placa de la unidad permisionaria es obligatoria.");

        if (string.IsNullOrWhiteSpace(assignment.OperatorFullName))
            return Result<bool>.Failure("El nombre del operador permisionario es obligatorio.");

        if (assignment.InsuranceExpirationUtc != default && assignment.InsuranceExpirationUtc < DateTime.UtcNow)
        {
            return Result<bool>.Failure($"La póliza de seguro de la unidad permisionaria se encuentra vencida desde {assignment.InsuranceExpirationUtc:yyyy-MM-dd}.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateTripAgreement(SubcontractorTripAgreement agreement)
    {
        if (agreement == null)
            return Result<bool>.Failure("El convenio de viaje no puede ser nulo.");

        if (agreement.FreightSubtotal <= 0)
            return Result<bool>.Failure("El subtotal pactado del flete debe ser mayor a cero.");

        if (agreement.VatRetentionRate != 0.04m)
            return Result<bool>.Failure("La tasa de retención de IVA para fletes terrestres subcontratados debe ser del 4% (0.04).");

        decimal expectedVat = Math.Round(agreement.FreightSubtotal * agreement.VatRate, 2);
        decimal expectedRetention = Math.Round(agreement.FreightSubtotal * agreement.VatRetentionRate, 2);
        decimal expectedTotal = agreement.FreightSubtotal + expectedVat - expectedRetention;

        if (Math.Abs(agreement.TotalAgreedAmount - expectedTotal) > 0.05m)
        {
            return Result<bool>.Failure($"El importe total pactado (${agreement.TotalAgreedAmount:N2}) no coincide con el cálculo fiscal Subtotal (${agreement.FreightSubtotal:N2}) + IVA (${expectedVat:N2}) - Retención 4% (${expectedRetention:N2}) = ${expectedTotal:N2}.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateAdvancePayment(SubcontractorTripAgreement agreement, decimal advanceAmount)
    {
        if (agreement == null)
            return Result<bool>.Failure("El convenio de viaje no puede ser nulo.");

        if (advanceAmount <= 0)
            return Result<bool>.Failure("El importe del anticipo debe ser mayor a cero.");

        decimal totalAdvances = agreement.AdvancesPaidAmount + advanceAmount;

        decimal maxAdvanceAllowed = agreement.FreightSubtotal * 0.70m;

        if (totalAdvances > maxAdvanceAllowed)
        {
            return Result<bool>.Failure($"El anticipo solicitado (${advanceAmount:N2}) excede el tope máximo del 70% del flete (${maxAdvanceAllowed:N2}). Anticipos acumulados: ${totalAdvances:N2}.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateInvoiceReconciliation(SubcontractorTripAgreement agreement, decimal providerInvoiceAmount)
    {
        if (agreement == null)
            return Result<bool>.Failure("El convenio de viaje no puede ser nulo.");

        return Result<bool>.Success(true);
    }
}
