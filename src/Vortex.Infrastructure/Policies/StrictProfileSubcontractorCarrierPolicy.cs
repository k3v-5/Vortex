using System;
using System.Linq;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileSubcontractorCarrierPolicy : ISubcontractorCarrierPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName { get; set; } = "Política Corporativa Seguridad & OEA de Permisionarios";
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatRetentionRate { get; set; } = 0.04m;
    public decimal MaxAdvancePercentage { get; set; } = 0.50m;

    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-V1-9][A-Z1-9][0-9A]$", RegexOptions.Compiled);
    private static readonly Regex PostalCodeRegex = new(@"^\d{5}$", RegexOptions.Compiled);

    public Result<bool> ValidateCarrierForAssignment(SubcontractorCarrier carrier)
    {
        if (carrier == null)
            return Result<bool>.Failure("El permisionario no puede ser nulo.");

        if (carrier.Status != SubcontractorCarrierStatus.Active)
            return Result<bool>.Failure($"Regla Inviolable Seguridad: El transportista permisionario {carrier.Code} no se encuentra Activo y verificado (Estado actual: {carrier.Status}).");

        if (string.IsNullOrWhiteSpace(carrier.Rfc) || !RfcRegex.IsMatch(carrier.Rfc.Trim().ToUpperInvariant()))
            return Result<bool>.Failure($"Regla Inviolable Seguridad: El RFC '{carrier.Rfc}' del permisionario no cumple con el formato fiscal oficial del SAT.");

        if (string.IsNullOrWhiteSpace(carrier.SctPermitType) || string.IsNullOrWhiteSpace(carrier.SctPermitNumber))
            return Result<bool>.Failure("Regla Inviolable Seguridad: Es mandatorio registrar el tipo y número de permiso federal emitido por la SICT.");

        if (string.IsNullOrWhiteSpace(carrier.PostalCode) || !PostalCodeRegex.IsMatch(carrier.PostalCode.Trim()))
            return Result<bool>.Failure($"Regla Inviolable Seguridad: El código postal fiscal '{carrier.PostalCode}' debe ser un valor de 5 dígitos numéricos.");

        if (string.IsNullOrWhiteSpace(carrier.Street) || string.IsNullOrWhiteSpace(carrier.Municipality) || string.IsNullOrWhiteSpace(carrier.State))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El domicilio fiscal del permisionario (calle, municipio y estado) debe estar completamente acreditado.");

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateVehicleAssignment(SubcontractorVehicleAssignment assignment)
    {
        if (assignment == null)
            return Result<bool>.Failure("La asignación vehicular del permisionario no puede ser nula.");

        if (string.IsNullOrWhiteSpace(assignment.UnitEconomicNumber))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El número económico de la unidad permisionaria es mandatorio.");

        if (string.IsNullOrWhiteSpace(assignment.UnitPlate) || assignment.UnitPlate.Trim().Length < 5)
            return Result<bool>.Failure("Regla Inviolable Seguridad: La placa vehicular federal es obligatoria.");

        if (string.IsNullOrWhiteSpace(assignment.OperatorFullName))
            return Result<bool>.Failure("Regla Inviolable Seguridad: El operador debe estar plenamente identificado.");

        if (string.IsNullOrWhiteSpace(assignment.OperatorLicenseNumber))
            return Result<bool>.Failure("Regla Inviolable Seguridad: La licencia federal de conducir del operador permisionario es obligatoria.");

        if (string.IsNullOrWhiteSpace(assignment.InsuranceCompany) || string.IsNullOrWhiteSpace(assignment.InsurancePolicyNumber))
            return Result<bool>.Failure("Regla Inviolable PERMISIONARIO_POLIZA_SEGURO_VIGENTE_OBLIGATORIA: La unidad debe contar con aseguradora y póliza de responsabilidad civil registradas.");

        if (assignment.InsuranceExpirationUtc <= DateTime.UtcNow)
        {
            return Result<bool>.Failure($"Regla Inviolable PERMISIONARIO_POLIZA_SEGURO_VIGENTE_OBLIGATORIA: La póliza de seguro de la unidad permisionaria expiró el {assignment.InsuranceExpirationUtc:yyyy-MM-dd HH:mm} UTC y no puede circular.");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateTripAgreement(SubcontractorTripAgreement agreement)
    {
        if (agreement == null)
            return Result<bool>.Failure("El convenio de viaje no puede ser nulo.");

        if (agreement.FreightSubtotal <= 0)
            return Result<bool>.Failure("El subtotal pactado del flete debe ser mayor a cero.");

        if (agreement.VatRetentionRate != VatRetentionRate)
            return Result<bool>.Failure($"Regla Inviolable PERMISIONARIO_RETENCION_4PCT_ESTRICTA: La tasa de retención de IVA debe ser exactamente del {VatRetentionRate * 100:0.##}% ({VatRetentionRate:0.##}).");

        decimal expectedVat = Math.Round(agreement.FreightSubtotal * VatRate, 2);
        decimal expectedRetention = Math.Round(agreement.FreightSubtotal * VatRetentionRate, 2);
        decimal expectedTotal = agreement.FreightSubtotal + expectedVat - expectedRetention;

        if (agreement.VatRetentionAmount != expectedRetention)
        {
            return Result<bool>.Failure($"Regla Inviolable PERMISIONARIO_RETENCION_4PCT_ESTRICTA: El importe de retención de IVA (${agreement.VatRetentionAmount:N2}) debe ser exactamente el {VatRetentionRate * 100:0.##}% del flete (${expectedRetention:N2}).");
        }

        if (agreement.TotalAgreedAmount != expectedTotal)
        {
            return Result<bool>.Failure($"Regla Inviolable PERMISIONARIO_RETENCION_4PCT_ESTRICTA: El importe total pactado (${agreement.TotalAgreedAmount:N2}) debe coincidir exactamente con ${expectedTotal:N2}.");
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
        decimal maxAdvanceAllowed = Math.Round(agreement.FreightSubtotal * MaxAdvancePercentage, 2);

        if (totalAdvances > maxAdvanceAllowed)
        {
            return Result<bool>.Failure($"Regla Inviolable PERMISIONARIO_ANTICIPO_MAXIMO_50PCT: Los anticipos acumulados (${totalAdvances:N2}) exceden el tope estricto del {MaxAdvancePercentage * 100:0.##}% del subtotal del flete (${maxAdvanceAllowed:N2}).");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateInvoiceReconciliation(SubcontractorTripAgreement agreement, decimal providerInvoiceAmount)
    {
        if (agreement == null)
            return Result<bool>.Failure("El convenio de viaje no puede ser nulo.");

        if (agreement.TotalAgreedAmount != providerInvoiceAmount)
        {
            return Result<bool>.Failure($"Regla Inviolable Seguridad: El importe de la factura del permisionario (${providerInvoiceAmount:N2}) debe coincidir exactamente con el total convenido (${agreement.TotalAgreedAmount:N2}).");
        }

        return Result<bool>.Success(true);
    }
}
