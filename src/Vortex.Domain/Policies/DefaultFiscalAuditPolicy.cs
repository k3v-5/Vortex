using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class DefaultFiscalAuditPolicy : IFiscalAuditPolicy
{
    public decimal MaxCentTolerance => 0.10m;
    public bool BlockPresumedEfos => false;
    public bool RequireLegalClearanceForBlacklist => false;
    public decimal HighValueThresholdForRealtimeSatCheck => 100000m;

    public (string DiscrepancyType, string RiskLevel, string Recommendation) EvaluateDiscrepancy(
        decimal satAmount,
        decimal erpAmount,
        string satStatus,
        string erpStatus,
        SatBlacklistRecord? blacklistMatch)
    {

        if (blacklistMatch != null && blacklistMatch.IsActiveRisk)
        {
            if (blacklistMatch.TaxpayerSituation == "DEFINITIVO")
            {
                return (
                    "EMISOR_LISTA_NEGRA_69B",
                    "CRITICO",
                    $"PROVEEDOR EFOS DEFINITIVO publicado en DOF ({blacklistMatch.DofPublicationDateUtc:yyyy-MM-dd}). Revertir deducibilidad de inmediato y dar vista a Contraloría."
                );
            }
            if (blacklistMatch.TaxpayerSituation == "PRESUNTO")
            {
                return (
                    "EMISOR_LISTA_NEGRA_69B",
                    "ALTO",
                    $"Proveedor en estatus PRESUNTO Art. 69-B. Se permite deducción provisional; solicitar materialidad y seguimiento de plazo de 15 días SAT."
                );
            }
        }

        var satIsCancel = satStatus.Equals("CANCELADO", StringComparison.OrdinalIgnoreCase);
        var erpIsCancel = erpStatus.Equals("CANCELADO", StringComparison.OrdinalIgnoreCase);
        var erpIsMissing = erpStatus.Equals("NO_REGISTRADO", StringComparison.OrdinalIgnoreCase);

        if (satIsCancel && !erpIsCancel && !erpIsMissing)
        {
            return (
                "CANCELADO_SAT_ACTIVO_ERP",
                "CRITICO",
                "CFDI CANCELADO EN EL SAT pero activo en el ERP. Riesgo de comprobante no deducible o no acreditable. Solicitar refacturación inmediata o cancelar en ERP."
            );
        }

        if (!satIsCancel && erpIsCancel)
        {
            return (
                "CANCELADO_ERP_ACTIVO_SAT",
                "MEDIO",
                "Cancelado en ERP pero aún vigente en el SAT. Reenviar solicitud de cancelación con motivo al webservice SAT."
            );
        }

        if (erpIsMissing)
        {
            return (
                "FALTANTE_EN_ERP",
                "MEDIO",
                "Comprobante timbrado en el SAT no localizado en el ERP. Descargar XML y registrar póliza contable / CxP correspondiente."
            );
        }

        var diff = Math.Abs(satAmount - erpAmount);
        if (diff > MaxCentTolerance)
        {
            return (
                "DIFERENCIA_IMPORTE",
                diff > 1000m ? "ALTO" : "MEDIO",
                $"Diferencia de importe detectada (${diff:N2} MXN). Verificar desglose de retenciones o redondeo de moneda."
            );
        }

        return ("CONCILIADO_OK", "BAJO", "Comprobante plenamente conciliado y respaldado fiscalmente.");
    }

    public (bool IsBlocked, string RiskLevel, string BlockingReason) EvaluateVendorRisk(
        string rfc,
        SatBlacklistRecord? blacklistMatch,
        int activeCancelledSatInvoicesCount,
        decimal exposureAmount)
    {
        if (blacklistMatch != null)
        {
            if (blacklistMatch.TaxpayerSituation == "DEFINITIVO")
            {
                return (true, "CRITICO", $"Proveedor bloqueado por publicación definitiva en Art. 69-B DOF ({blacklistMatch.DofPublicationDateUtc:yyyy-MM-dd}). Operaciones prohibidas.");
            }
            if (blacklistMatch.TaxpayerSituation == "PRESUNTO")
            {
                return (false, "ALTO", $"Alerta: Proveedor en estatus Presunto Art. 69-B. Se autorizan compras menores con acuse de materialidad.");
            }
        }

        if (activeCancelledSatInvoicesCount > 0)
        {
            return (false, "ALTO", $"Alerta: El proveedor tiene {activeCancelledSatInvoicesCount} factura(s) cancelada(s) en SAT vigentes en ERP (${exposureAmount:N2} MXN en riesgo).");
        }

        return (false, "BAJO", "Estatus fiscal regular sin observaciones.");
    }
}
