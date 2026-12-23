using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFreightOrderPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

    bool RequireCustomerPurchaseOrder { get; }
    bool AllowCloningWithoutAgreement { get; }
    bool RequireFullSatCatalogValidation { get; }
    int MaxAdvanceBookingDays { get; }
    decimal DefaultVatPercentage { get; }
    decimal DefaultVatRetentionPercentage { get; }

    bool ValidateFreightOrderForConfirmation(CustomerFreightOrder order, out string errorMessage);
    bool ValidateOrderForCloning(CustomerFreightOrder sourceOrder, out string errorMessage);
    void CalculateTaxes(decimal subtotal, string currency, out decimal vatAmount, out decimal vatRetentionAmount, out decimal totalAmount);
}

public class DefaultFreightOrderPolicy : IFreightOrderPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId; 
    public string PolicyName => "Política Estándar de Órdenes de Pedido y Flete General (E1)";

    public bool RequireCustomerPurchaseOrder => false;
    public bool AllowCloningWithoutAgreement => true;
    public bool RequireFullSatCatalogValidation => false;
    public int MaxAdvanceBookingDays => 30;
    public decimal DefaultVatPercentage => 16.0m;
    public decimal DefaultVatRetentionPercentage => 4.0m;

    public bool ValidateFreightOrderForConfirmation(CustomerFreightOrder order, out string errorMessage)
    {
        if (order.TotalWeightKg <= 0)
        {
            errorMessage = "El peso total de la carga debe ser mayor a 0 kg para confirmar el pedido.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(order.OriginLocationName) || string.IsNullOrWhiteSpace(order.DestinationLocationName))
        {
            errorMessage = "El origen y destino son mandatorios para confirmar la orden de pedido.";
            return false;
        }

        if (order.ScheduledLoadingDateUtc > DateTime.UtcNow.AddDays(MaxAdvanceBookingDays))
        {
            errorMessage = $"La fecha de carga no puede exceder el límite de {MaxAdvanceBookingDays} días de anticipación.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public bool ValidateOrderForCloning(CustomerFreightOrder sourceOrder, out string errorMessage)
    {
        if (sourceOrder.Status == FreightOrderStatus.Cancelado)
        {
            errorMessage = "No se puede clonar un pedido cancelado.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public void CalculateTaxes(decimal subtotal, string currency, out decimal vatAmount, out decimal vatRetentionAmount, out decimal totalAmount)
    {
        vatAmount = Math.Round(subtotal * (DefaultVatPercentage / 100m), 2);
        vatRetentionAmount = Math.Round(subtotal * (DefaultVatRetentionPercentage / 100m), 2);
        totalAmount = Math.Round(subtotal + vatAmount - vatRetentionAmount, 2);
    }
}

public class StrictProfileFreightOrderPolicy : IFreightOrderPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId; 
    public string PolicyName => "Política Especializada de Pedidos Seguridad, HazMat y Contratos Marco (E2)";

    public bool RequireCustomerPurchaseOrder => true;
    public bool AllowCloningWithoutAgreement => false;
    public bool RequireFullSatCatalogValidation => true;
    public int MaxAdvanceBookingDays => 60;
    public decimal DefaultVatPercentage => 16.0m;
    public decimal DefaultVatRetentionPercentage => 4.0m;

    public bool ValidateFreightOrderForConfirmation(CustomerFreightOrder order, out string errorMessage)
    {
        if (RequireCustomerPurchaseOrder && string.IsNullOrWhiteSpace(order.CustomerPurchaseOrder))
        {
            errorMessage = "[Seguridad / E2] La Orden de Compra o referencia formal del cliente es 100% obligatoria antes de confirmar el booking.";
            return false;
        }

        if (order.TotalWeightKg <= 0)
        {
            errorMessage = "El peso total de la carga debe ser mayor a 0 kg.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(order.OriginLocationName) || string.IsNullOrWhiteSpace(order.DestinationLocationName))
        {
            errorMessage = "El origen y destino son mandatorios para confirmar el pedido.";
            return false;
        }

        if (order.CargoType == FreightCargoType.PeligrosaHazMat)
        {

            bool hasHazmatProduct = false;
            foreach (var p in order.Products)
            {
                if (p.IsHazardousMaterial && !string.IsNullOrWhiteSpace(p.HazMatCode))
                {
                    hasHazmatProduct = true;
                    break;
                }
            }

            if (!hasHazmatProduct && order.Products.Count > 0)
            {
                errorMessage = "[Seguridad HazMat] Para carga peligrosa, se debe registrar el código UN de material peligroso en el desglose de productos.";
                return false;
            }
        }

        errorMessage = string.Empty;
        return true;
    }

    public bool ValidateOrderForCloning(CustomerFreightOrder sourceOrder, out string errorMessage)
    {
        if (sourceOrder.Status == FreightOrderStatus.Cancelado)
        {
            errorMessage = "No se puede clonar un pedido cancelado.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(sourceOrder.CommercialAgreementCode))
        {
            errorMessage = "[E2] Solo se permite clonar pedidos amparados bajo un Convenio Comercial o Contrato Marco vigente.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    public void CalculateTaxes(decimal subtotal, string currency, out decimal vatAmount, out decimal vatRetentionAmount, out decimal totalAmount)
    {
        vatAmount = Math.Round(subtotal * (DefaultVatPercentage / 100m), 2);
        vatRetentionAmount = Math.Round(subtotal * (DefaultVatRetentionPercentage / 100m), 2);
        totalAmount = Math.Round(subtotal + vatAmount - vatRetentionAmount, 2);
    }
}
