using System;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFreightBillingPolicy : IFreightBillingPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Politica Facturacion E1 - Vortex Transportes (Estandar)";

    private static readonly Regex UuidRegex = new(
        @"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$",
        RegexOptions.Compiled);

    public FreightBillingTaxCalculation CalculateTaxes(decimal subtotal, bool isBorderZone, bool applyRetention)
    {
        decimal vatRate = isBorderZone ? 0.08m : 0.16m;
        decimal vatAmount = Math.Round(subtotal * vatRate, 2, MidpointRounding.AwayFromZero);

        decimal retentionVatRate = applyRetention ? 0.04m : 0.00m;
        decimal retentionVatAmount = Math.Round(subtotal * retentionVatRate, 2, MidpointRounding.AwayFromZero);

        decimal total = Math.Round(subtotal + vatAmount - retentionVatAmount, 2, MidpointRounding.AwayFromZero);

        return new FreightBillingTaxCalculation(
            subtotal,
            vatRate,
            vatAmount,
            retentionVatRate,
            retentionVatAmount,
            total
        );
    }

    public Result<bool> ValidateForStamping(FreightInvoice invoice, CustomerAddendaDefinition? addendaDef)
    {
        if (string.IsNullOrWhiteSpace(invoice.CustomerRfc) || invoice.CustomerRfc.Length < 12)
        {
            return Result<bool>.Failure("El RFC del cliente receptor es inválido.");
        }

        if (string.IsNullOrWhiteSpace(invoice.CustomerZipCode) || invoice.CustomerZipCode.Length != 5)
        {
            return Result<bool>.Failure("El código postal fiscal del receptor es obligatorio y debe tener 5 dígitos.");
        }

        if (invoice.Subtotal <= 0)
        {
            return Result<bool>.Failure("El subtotal del comprobante de flete debe ser mayor a cero.");
        }

        if (invoice.HasAddenda && addendaDef == null)
        {
            return Result<bool>.Failure("La factura marca requerimiento de addenda pero no cuenta con definición activa.");
        }

        return Result<bool>.Success(true);
    }

    public PacRoutingResult DeterminePacRoute(FreightBillingConfiguration config, int failureCount, int lastResponseTimeMs)
    {
        if (config.EnableAutomaticFailover && failureCount >= 3)
        {
            return new PacRoutingResult(
                config.SecondaryPacProvider,
                config.SecondaryPacUrl,
                true,
                $"Failover activado: {failureCount} fallos consecutivos en PAC primario ({config.PrimaryPacProvider})."
            );
        }

        return new PacRoutingResult(
            config.PrimaryPacProvider,
            config.PrimaryPacUrl,
            false,
            $"Enrutamiento nominal a PAC primario ({config.PrimaryPacProvider})."
        );
    }

    public CancellationValidationResult ValidateCancellation(
        FreightInvoice invoice,
        FreightInvoiceCancellationReason reason,
        string? substituteUuid,
        bool hasCounterReceipt,
        bool isTripSettled)
    {
        if (invoice.Status != FreightInvoiceStatus.Stamped)
        {
            return new CancellationValidationResult(
                false,
                $"Solo se pueden cancelar facturas timbradas. Estatus actual: {invoice.Status}",
                false
            );
        }

        if (reason == FreightInvoiceCancellationReason.Motivo01_ErroresConRelacion)
        {
            if (string.IsNullOrWhiteSpace(substituteUuid) || !UuidRegex.IsMatch(substituteUuid.Trim()))
            {
                return new CancellationValidationResult(
                    false,
                    "Para el Motivo 01 del SAT es mandatorio proporcionar un UUID sustituto válido (RFC 4122).",
                    false
                );
            }

            if (string.Equals(substituteUuid.Trim(), invoice.FiscalUuid, StringComparison.OrdinalIgnoreCase))
            {
                return new CancellationValidationResult(
                    false,
                    "El UUID sustituto no puede ser idéntico al UUID de la factura a cancelar.",
                    false
                );
            }
        }

        return new CancellationValidationResult(true, null, false);
    }

    public AddendaGenerationResult GenerateCommercialAddenda(
        CustomerAddendaDefinition def,
        FreightInvoice invoice,
        string purchaseOrder,
        string deliveryNote,
        string? cedisCode)
    {
        try
        {
            string cleanPo = purchaseOrder?.Trim() ?? "S/O";
            string cleanDn = deliveryNote?.Trim() ?? "S/R";
            string cleanCedis = cedisCode?.Trim() ?? def.StoreCedisCode ?? "CEDIS-01";

            string xml = $@"<cfdi:Addenda xmlns:cfdi=""http://www.sat.gob.mx/cfd/4"">
  <requestAddendaCommercial type=""{def.AddendaType}"" version=""1.0"">
    <vendorCode>{def.VendorCode}</vendorCode>
    <purchaseOrder>{cleanPo}</purchaseOrder>
    <deliveryNote>{cleanDn}</deliveryNote>
    <storeCedis>{cleanCedis}</storeCedis>
    <customerGln>{def.CustomerGln ?? "N/A"}</customerGln>
    <totalInvoice>{invoice.TotalAmount:F2}</totalInvoice>
  </requestAddendaCommercial>
</cfdi:Addenda>";

            return new AddendaGenerationResult(true, xml, null);
        }
        catch (Exception ex)
        {
            return new AddendaGenerationResult(false, string.Empty, $"Error al generar Addenda: {ex.Message}");
        }
    }
}
