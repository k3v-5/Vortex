using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultAccountsPayablePolicy : IAccountsPayableAndVendorPolicy
{
    private readonly IServiceProvider? _serviceProvider;

    public DefaultAccountsPayablePolicy(IServiceProvider? serviceProvider = null)
    {
        _serviceProvider = serviceProvider;
    }

    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "DefaultAccountsPayablePolicy (SICT / Estándar Comercial)";

    public TaxWithholdingCalculationResult CalculateTaxWithholdings(
        decimal subtotal,
        bool isFreightService,
        bool isResicoVendor)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var vatRate = TenantPolicyConfigReader.GetRate(map, 0.16m, "AP.VatRate", "Tax.VatRate", "Fiscal.VatRate");
        var freightRetRate = TenantPolicyConfigReader.GetRate(map, 0.04m, "AP.FreightVatRetentionRate", "Tax.FreightVatRetentionRate");
        var resicoRetRate = TenantPolicyConfigReader.GetRate(map, 0.0125m, "AP.ResicoIsrRetentionRate", "Tax.ResicoIsrRetentionRate");

        var vatAmount = Math.Round(subtotal * vatRate, 2);
        var vatRetentionRate = isFreightService ? freightRetRate : 0.0m;
        var vatRetentionAmount = Math.Round(subtotal * vatRetentionRate, 2);

        var incomeTaxRetentionRate = isResicoVendor ? resicoRetRate : 0.0m;
        var incomeTaxRetentionAmount = Math.Round(subtotal * incomeTaxRetentionRate, 2);

        var totalAmount = subtotal + vatAmount - vatRetentionAmount - incomeTaxRetentionAmount;

        var legalBasis = isFreightService
            ? $"Art. 1-A Fracc. II Inciso c LIVA (Retención {vatRetentionRate * 100m:0.##}% Flete Terrestre Federal)"
            : isResicoVendor
                ? $"Art. 113-J LISR (Retención {incomeTaxRetentionRate * 100m:0.##}% ISR Personas Físicas RESICO)"
                : "Régimen Fiscal Estándar CFDI 4.0";

        return new TaxWithholdingCalculationResult(
            Subtotal: subtotal,
            VatAmount: vatAmount,
            VatRetentionRate: vatRetentionRate,
            VatRetentionAmount: vatRetentionAmount,
            IncomeTaxRetentionRate: incomeTaxRetentionRate,
            IncomeTaxRetentionAmount: incomeTaxRetentionAmount,
            TotalAmount: totalAmount,
            LegalBasis: legalBasis
        );
    }

    public ThreeWayMatchEvaluationResult ValidateThreeWayMatching(
        decimal invoiceTotal,
        decimal purchaseOrderTotal,
        decimal receivedQuantity,
        decimal billedQuantity)
    {
        if (billedQuantity > receivedQuantity)
        {
            return new ThreeWayMatchEvaluationResult(
                IsMatched: false,
                VarianceAmount: 0,
                VariancePercent: 0,
                Status: "RECHAZADO_CANTIDAD_EXCEDIDA",
                Message: $"La cantidad facturada ({billedQuantity}) supera la cantidad recibida en almacén/servicio ({receivedQuantity})."
            );
        }

        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var tolerancePercent = TenantPolicyConfigReader.GetDecimal(map, 3.0m, "AP.ThreeWayMatchTolerancePercent", "Procurement.ThreeWayMatchTolerancePercent");

        var variance = invoiceTotal - purchaseOrderTotal;
        var variancePercent = purchaseOrderTotal > 0
            ? Math.Round((variance / purchaseOrderTotal) * 100m, 2)
            : 0m;

        if (Math.Abs(variancePercent) <= tolerancePercent)
        {
            var status = Math.Abs(variance) == 0 ? "CONFORME" : "VARIACION_ACEPTABLE";
            return new ThreeWayMatchEvaluationResult(
                IsMatched: true,
                VarianceAmount: variance,
                VariancePercent: variancePercent,
                Status: status,
                Message: $"Emparejamiento 3-way match conforme dentro del rango de tolerancia comercial (±{tolerancePercent:0.0}%). Varianza: {variancePercent}%."
            );
        }

        return new ThreeWayMatchEvaluationResult(
            IsMatched: false,
            VarianceAmount: variance,
            VariancePercent: variancePercent,
            Status: "RECHAZADO_SOBREPRECIO",
            Message: $"Varianza de precio ({variancePercent}%) excede la tolerancia del {tolerancePercent:0.0}% frente a la Orden de Compra autorizada."
        );
    }

    public DateTime CalculateVendorPaymentDueDate(DateTime issueDate, int creditDays)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var defaultCreditDays = TenantPolicyConfigReader.GetInt(map, 30, "AP.DefaultCreditDays", "Vendor.DefaultCreditDays");
        var due = issueDate.AddDays(creditDays > 0 ? creditDays : defaultCreditDays);

        while (due.DayOfWeek != DayOfWeek.Friday)
        {
            due = due.AddDays(1);
        }

        return due;
    }

    public VendorComplianceEvaluationResult ValidateVendorComplianceStatus(
        string vendorRfc,
        bool hasPositiveSatOpinion32D,
        int pendingComplementsCount)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var maxPendingComplements = TenantPolicyConfigReader.GetInt(map, 3, "AP.MaxPendingRepComplements", "Vendor.MaxPendingRepComplements");
        var require32D = TenantPolicyConfigReader.GetBool(map, false, "AP.RequirePositiveSat32D", "Vendor.RequirePositiveSat32D");

        if (require32D && !hasPositiveSatOpinion32D)
        {
            return new VendorComplianceEvaluationResult(
                IsApprovedForPayment: false,
                HasSatBlacklistWarning: false,
                Has32DExpirada: true,
                HasPendingComplements: pendingComplementsCount > 0,
                Status: "BLOQUEO_OPINION_SAT_32D",
                Message: "Pago bloqueado: Proveedor no cuenta con Opinión de Cumplimiento 32-D positiva vigente ante el SAT."
            );
        }

        if (pendingComplementsCount > maxPendingComplements)
        {
            return new VendorComplianceEvaluationResult(
                IsApprovedForPayment: false,
                HasSatBlacklistWarning: false,
                Has32DExpirada: !hasPositiveSatOpinion32D,
                HasPendingComplements: true,
                Status: "BLOQUEO_COMPLEMENTOS_PENDIENTES",
                Message: $"Proveedor acumula {pendingComplementsCount} Complementos de Pago SAT REP pendientes. Límite tolerado: {maxPendingComplements}."
            );
        }

        var warning = !hasPositiveSatOpinion32D
            ? "Advertencia: Opinión de cumplimiento 32-D no actualizada; se permite pago bajo condición de entrega próxima."
            : "Proveedor conforme y autorizado para programación de pago.";

        return new VendorComplianceEvaluationResult(
            IsApprovedForPayment: true,
            HasSatBlacklistWarning: false,
            Has32DExpirada: !hasPositiveSatOpinion32D,
            HasPendingComplements: false,
            Status: "APROBADO_PAGO",
            Message: warning
        );
    }
}
