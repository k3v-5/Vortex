using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultSupplierProcurementPolicy : ISupplierProcurementPolicy
{
    public bool ValidateDirectWarehouseReceipt(decimal amount, string reason, out string error)
    {
        error = string.Empty;
        if (amount <= 0)
        {
            error = "El monto de la entrada directa debe ser mayor a cero.";
            return false;
        }

        if (amount > 15000m)
        {
            error = "La entrada directa sin orden de compra excede el límite permitido de $15,000 MXN para operaciones estándar. Requiere orden de compra formal.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            error = "Debe indicarse el motivo o reporte de auxilio vial para autorizar la entrada directa.";
            return false;
        }

        return true;
    }

    public bool ValidatePriceListDiscount(decimal basePrice, decimal discountPercent, out decimal netAgreedPrice, out string error)
    {
        error = string.Empty;
        netAgreedPrice = 0;

        if (basePrice <= 0)
        {
            error = "El precio de lista base debe ser superior a cero.";
            return false;
        }

        if (discountPercent < 0 || discountPercent > 50)
        {
            error = "El porcentaje de descuento comercial debe ubicarse entre 0% y 50%.";
            return false;
        }

        netAgreedPrice = Math.Round(basePrice * (1m - (discountPercent / 100m)), 2);
        return true;
    }

    public bool ValidateRequisitionUrgency(string priority, int? targetUnitId, out string error)
    {
        error = string.Empty;
        var p = priority.ToUpperInvariant();

        if (p == "EMERGENCIA_EN_RUTA" && (!targetUnitId.HasValue || targetUnitId.Value <= 0))
        {
            error = "Una requisición catalogada como EMERGENCIA_EN_RUTA debe especificar obligatoriamente la unidad de tracto o remolque afectada.";
            return false;
        }

        return true;
    }
}

public class StrictProfileSupplierProcurementPolicy : ISupplierProcurementPolicy
{
    public bool ValidateDirectWarehouseReceipt(decimal amount, string reason, out string error)
    {
        error = string.Empty;
        if (amount <= 0)
        {
            error = "El importe de la recepción directa debe ser mayor a cero.";
            return false;
        }

        if (amount > 5000m)
        {
            error = "Bajo política Seguridad / FAST, compras directas sin orden de compra previa tienen un tope máximo de $5,000 MXN. Requiere alta de PO con validación de proveedor certificado.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(reason) || reason.Length < 10)
        {
            error = "Debe proporcionar una justificación técnica detallada (mínimo 10 caracteres) para compras de contingencia.";
            return false;
        }

        return true;
    }

    public bool ValidatePriceListDiscount(decimal basePrice, decimal discountPercent, out decimal netAgreedPrice, out string error)
    {
        error = string.Empty;
        netAgreedPrice = 0;

        if (basePrice <= 0)
        {
            error = "El precio base debe ser estrictamente positivo.";
            return false;
        }

        if (discountPercent < 0 || discountPercent > 40)
        {
            error = "Bajo norma corporativa especializada, el descuento no puede exceder el 40%.";
            return false;
        }

        netAgreedPrice = Math.Round(basePrice * (1m - (discountPercent / 100m)), 2);
        return true;
    }

    public bool ValidateRequisitionUrgency(string priority, int? targetUnitId, out string error)
    {
        error = string.Empty;
        var p = priority.ToUpperInvariant();

        if ((p == "URGENTE" || p == "EMERGENCIA_EN_RUTA") && (!targetUnitId.HasValue || targetUnitId.Value <= 0))
        {
            error = "En operaciones especializadas transfronterizas, cualquier requisición con prioridad URGENTE o EMERGENCIA_EN_RUTA exige vincular la unidad motriz o remolque.";
            return false;
        }

        return true;
    }
}
