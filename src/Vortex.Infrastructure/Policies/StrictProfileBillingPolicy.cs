using System.Linq;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileBillingPolicy : IBillingPolicy
{
    public Result ValidateForStamping(Invoice invoice)
    {
        if (invoice.Items.Count == 0)
        {
            return Result.Failure("La factura debe tener al menos una partida registrada para poder ser timbrada.", "ITEMS_REQUIRED");
        }

        if (invoice.Totals == null || invoice.Totals.Total <= 0 && invoice.InvoiceType != "TRASLADO")
        {
            return Result.Failure("El monto total de la factura debe ser mayor a 0 para comprobantes de ingreso.", "TOTAL_ZERO");
        }

        var isFreight = invoice.Items.Any(i => i.ProductServiceCode.StartsWith("7810"));
        if (isFreight)
        {
            if (invoice.CartaPorte == null)
            {
                return Result.Failure(
                    "Política Corporativa (Vortex Logistics): Todo servicio de flete requiere Complemento Carta Porte 3.1 adjunto antes del timbrado SAT.",
                    "CARTA_PORTE_MANDATORY"
                );
            }

            if (string.IsNullOrWhiteSpace(invoice.CartaPorte.VehiclePlate))
            {
                return Result.Failure(
                    "Política Corporativa (Vortex Logistics): La placa del vehículo autotransporte es obligatoria en Carta Porte.",
                    "VEHICLE_PLATE_REQUIRED"
                );
            }

            if (invoice.CartaPorte.WeightInKg <= 0)
            {
                return Result.Failure(
                    "Política Corporativa (Vortex Logistics): El peso bruto de la mercancía en kilogramos debe ser mayor a 0.",
                    "WEIGHT_REQUIRED"
                );
            }

            if (invoice.Totals.RetentionIvaAmount <= 0)
            {
                return Result.Failure(
                    "Política Corporativa (Vortex Logistics): Todo flete comercial debe aplicar retención fiscal de IVA del 4% SAT.",
                    "RETENTION_IVA_REQUIRED"
                );
            }
        }

        return Result.Success();
    }
}
