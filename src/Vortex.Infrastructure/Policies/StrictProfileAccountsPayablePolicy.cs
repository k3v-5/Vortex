using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileAccountsPayablePolicy : IAccountsPayableAndVendorPolicy
{
    private readonly IServiceProvider? _serviceProvider;

    public StrictProfileAccountsPayablePolicy(IServiceProvider? serviceProvider = null)
    {
        _serviceProvider = serviceProvider;
    }

    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "StrictProfileAccountsPayablePolicy (Seguridad / Nivel Operativo Estricto)";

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
            ? $"Seguridad Compliance: Art. 1-A Fracc. II Inciso c LIVA (Retención {vatRetentionRate * 100m:0.##}% Flete Binacional/Nacional)"
            : isResicoVendor
                ? $"Seguridad Compliance: Art. 113-J LISR (Retención {incomeTaxRetentionRate * 100m:0.##}% ISR RESICO Auditada)"
                : "Régimen Fiscal Estricto Auditado CFDI 4.0";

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
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var tolerancePercent = TenantPolicyConfigReader.GetDecimal(map, 0.0m, "AP.ThreeWayMatchTolerancePercent", "Procurement.ThreeWayMatchTolerancePercent");

        if (billedQuantity != receivedQuantity)
        {
            return new ThreeWayMatchEvaluationResult(
                IsMatched: false,
                VarianceAmount: 0,
                VariancePercent: 0,
                Status: "RECHAZADO_CANTIDAD_EXCEDIDA",
                Message: $"Seguridad Nivel 4: Discrepancia en cantidad facturada ({billedQuantity}) vs recibida e inspeccionada en patio ({receivedQuantity}). Tolerancia {tolerancePercent:0.##}%."
            );
        }

        var variance = invoiceTotal - purchaseOrderTotal;
        var variancePercent = purchaseOrderTotal > 0
            ? Math.Round((variance / purchaseOrderTotal) * 100m, 2)
            : 0m;

        if (Math.Abs(variancePercent) <= tolerancePercent)
        {
            return new ThreeWayMatchEvaluationResult(
                IsMatched: true,
                VarianceAmount: variance,
                VariancePercent: variancePercent,
                Status: "CONFORME",
                Message: "Three-way match auditado conforme con la Orden de Compra autorizada."
            );
        }

        return new ThreeWayMatchEvaluationResult(
            IsMatched: false,
            VarianceAmount: variance,
            VariancePercent: variancePercent,
            Status: "RECHAZADO_SOBREPRECIO",
            Message: $"Seguridad Nivel 4: Se prohíbe cualquier sobreprecio no acordado en la OC autorizada. Varianza de ${variance:N2} MXN ({variancePercent}%)."
        );
    }

    public DateTime CalculateVendorPaymentDueDate(DateTime issueDate, int creditDays)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var defaultCreditDays = TenantPolicyConfigReader.GetInt(map, 45, "AP.DefaultCreditDays", "Vendor.DefaultCreditDays");
        var term = creditDays > 0 ? creditDays : defaultCreditDays;
        var targetDate = issueDate.AddDays(term);

        int year = targetDate.Year;
        int month = targetDate.Month;
        int lastDayOfMonth = DateTime.DaysInMonth(year, month);

        DateTime scheduledDate = targetDate.Day <= 15
            ? new DateTime(year, month, 15)
            : new DateTime(year, month, lastDayOfMonth);

        if (scheduledDate.DayOfWeek == DayOfWeek.Saturday)
            scheduledDate = scheduledDate.AddDays(-1);
        else if (scheduledDate.DayOfWeek == DayOfWeek.Sunday)
            scheduledDate = scheduledDate.AddDays(-2);

        return scheduledDate;
    }

    public VendorComplianceEvaluationResult ValidateVendorComplianceStatus(
        string vendorRfc,
        bool hasPositiveSatOpinion32D,
        int pendingComplementsCount)
    {
        var map = TenantPolicyConfigReader.LoadConfigMap(_serviceProvider, CompanyId);
        var maxPendingComplements = TenantPolicyConfigReader.GetInt(map, 0, "AP.MaxPendingRepComplements", "Vendor.MaxPendingRepComplements");
        var require32D = TenantPolicyConfigReader.GetBool(map, true, "AP.RequirePositiveSat32D", "Vendor.RequirePositiveSat32D");

        if (require32D && !hasPositiveSatOpinion32D)
        {
            return new VendorComplianceEvaluationResult(
                IsApprovedForPayment: false,
                HasSatBlacklistWarning: false,
                Has32DExpirada: true,
                HasPendingComplements: pendingComplementsCount > 0,
                Status: "BLOQUEO_OPINION_SAT_32D",
                Message: "Seguridad / Nivel Operativo: Pago bloqueado. Proveedor no cuenta con Opinión de Cumplimiento 32-D positiva vigente ante el SAT."
            );
        }

        if (pendingComplementsCount > maxPendingComplements)
        {
            return new VendorComplianceEvaluationResult(
                IsApprovedForPayment: false,
                HasSatBlacklistWarning: false,
                Has32DExpirada: false,
                HasPendingComplements: true,
                Status: "BLOQUEO_COMPLEMENTOS_PENDIENTES",
                Message: $"Seguridad / Nivel Operativo: Pago suspendido. Proveedor adeuda {pendingComplementsCount} Complementos de Pago SAT REP de facturas anteriores."
            );
        }

        return new VendorComplianceEvaluationResult(
            IsApprovedForPayment: true,
            HasSatBlacklistWarning: false,
            Has32DExpirada: false,
            HasPendingComplements: false,
            Status: "APROBADO_PAGO",
            Message: "Proveedor auditado y homologado con éxito conforme a certificación Seguridad / Nivel Operativo."
        );
    }
}
