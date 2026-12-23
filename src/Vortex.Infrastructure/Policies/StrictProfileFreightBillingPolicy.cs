using System;
using System.Text.RegularExpressions;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileFreightBillingPolicy : IFreightBillingPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Politica Facturacion E2 - Logistica Especializada (Estricta Seguridad / Failover PAC / No Cancelar Contrarecibo)";
    public bool RequiresAddendaStrictValidation => true;
    public bool EnforceNoCancelWithReceiptRule => true;
    public double DefaultAveragePacResponseMs => 820.0;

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
            return Result<bool>.Failure("El RFC del receptor es mandatorio y debe cumplir con la longitud fiscal SAT.");
        }

        if (string.IsNullOrWhiteSpace(invoice.CustomerZipCode) || invoice.CustomerZipCode.Length != 5)
        {
            return Result<bool>.Failure("El código postal fiscal del receptor es estrictamente mandatorio bajo CFDI 4.0 (5 dígitos).");
        }

        if (invoice.Subtotal <= 0)
        {
            return Result<bool>.Failure("El importe subtotal del comprobante debe ser estrictamente positivo.");
        }

        if (invoice.Items == null || invoice.Items.Count == 0)
        {
            return Result<bool>.Failure("La factura de fletes debe incluir al menos una partida de servicio de transporte con clave SAT 78101802.");
        }

        if (invoice.HasAddenda)
        {
            if (addendaDef == null || !addendaDef.IsActive)
            {
                return Result<bool>.Failure("Cliente catalogado con Addenda Comercial obligatoria; no cuenta con configuración activa.");
            }

            if (string.IsNullOrWhiteSpace(addendaDef.VendorCode))
            {
                return Result<bool>.Failure("El número de proveedor (VendorCode) asignado por el cliente es obligatorio en la Addenda.");
            }
        }

        return Result<bool>.Success(true);
    }

    public PacRoutingResult DeterminePacRoute(FreightBillingConfiguration config, int failureCount, int lastResponseTimeMs)
    {

        if (config.EnableAutomaticFailover && (failureCount >= 1 || lastResponseTimeMs > 3500))
        {
            return new PacRoutingResult(
                config.SecondaryPacProvider,
                config.SecondaryPacUrl,
                true,
                $"Failover estricto activado: fallos={failureCount}, latencia={lastResponseTimeMs}ms > 3500ms. Enrutado a PAC de contingencia ({config.SecondaryPacProvider})."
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
                true
            );
        }

        if (hasCounterReceipt)
        {
            return new CancellationValidationResult(
                false,
                "Regla 'NO_PERMITE_CANCELAR_CON_CONTRARECIBO' activa: La factura tiene contrarecibo emitido o pago aplicado. Debe desvincularse primero el contrarecibo.",
                true
            );
        }

        if (isTripSettled)
        {
            return new CancellationValidationResult(
                false,
                "No se puede cancelar la factura: El viaje de flete asociado ya fue liquidado formalmente en nómina de chofer.",
                true
            );
        }

        if (reason == FreightInvoiceCancellationReason.Motivo01_ErroresConRelacion)
        {
            if (string.IsNullOrWhiteSpace(substituteUuid) || !UuidRegex.IsMatch(substituteUuid.Trim()))
            {
                return new CancellationValidationResult(
                    false,
                    "Para Motivo 01 del SAT es mandatorio proporcionar un UUID sustituto válido (RFC 4122).",
                    true
                );
            }

            if (string.Equals(substituteUuid.Trim(), invoice.FiscalUuid, StringComparison.OrdinalIgnoreCase))
            {
                return new CancellationValidationResult(
                    false,
                    "El UUID sustituto no puede ser idéntico al comprobante original que se solicita cancelar.",
                    true
                );
            }
        }

        return new CancellationValidationResult(true, null, true);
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
            if (def.RequiresPurchaseOrder && string.IsNullOrWhiteSpace(purchaseOrder))
            {
                return new AddendaGenerationResult(false, string.Empty, "La Orden de Compra (PurchaseOrder) es mandatoria para este cliente.");
            }

            if (def.RequiresDeliveryNote && string.IsNullOrWhiteSpace(deliveryNote))
            {
                return new AddendaGenerationResult(false, string.Empty, "El folio de remisión/entrega es mandatorio para la Addenda comercial.");
            }

            string cleanPo = purchaseOrder?.Trim() ?? string.Empty;
            string cleanDn = deliveryNote?.Trim() ?? string.Empty;
            string cleanCedis = cedisCode?.Trim() ?? def.StoreCedisCode ?? "CEDIS-NISSAN-01";

            string xml = $@"<cfdi:Addenda xmlns:cfdi=""http://www.sat.gob.mx/cfd/4"">
  <requestAddendaSpecialized customer=""{def.CustomerName}"" type=""{def.AddendaType}"" version=""3.1"">
    <vendorId>{def.VendorCode}</vendorId>
    <purchaseOrderNumber>{cleanPo}</purchaseOrderNumber>
    <deliveryNoteFolio>{cleanDn}</deliveryNoteFolio>
    <distributionCenterId>{cleanCedis}</distributionCenterId>
    <glnNumber>{def.CustomerGln ?? "0000000000000"}</glnNumber>
    <invoiceAmount>{invoice.TotalAmount:F2}</invoiceAmount>
    <auditSecurityHash>{invoice.SecurityHashSha256}</auditSecurityHash>
  </requestAddendaSpecialized>
</cfdi:Addenda>";

            return new AddendaGenerationResult(true, xml, null);
        }
        catch (Exception ex)
        {
            return new AddendaGenerationResult(false, string.Empty, $"Error al generar Addenda estricta: {ex.Message}");
        }
    }
}
