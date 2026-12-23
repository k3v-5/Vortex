using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultBillingPolicy : IBillingPolicy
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

        if (string.IsNullOrWhiteSpace(invoice.ClientRfc))
        {
            return Result.Failure("El RFC del cliente receptor es obligatorio.", "CLIENT_RFC_REQUIRED");
        }

        return Result.Success();
    }
}
