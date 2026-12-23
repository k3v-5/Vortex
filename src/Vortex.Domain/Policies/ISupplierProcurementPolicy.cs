namespace Vortex.Domain.Policies;

public interface ISupplierProcurementPolicy
{
        bool ValidateDirectWarehouseReceipt(
        decimal amount,
        string reason,
        out string error);

        bool ValidatePriceListDiscount(
        decimal basePrice,
        decimal discountPercent,
        out decimal netAgreedPrice,
        out string error);

        bool ValidateRequisitionUrgency(
        string priority,
        int? targetUnitId,
        out string error);
}
