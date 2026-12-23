using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public class StrictProfileFiscalAuditPolicy : IFiscalAuditPolicy
{
    public decimal MaxCentTolerance => 0.00m;
    public bool BlockPresumedEfos => true;
    public bool RequireLegalClearanceForBlacklist => true;
    public decimal HighValueThresholdForRealtimeSatCheck => 20000m;

    public (string DiscrepancyType, string RiskLevel, string Recommendation) EvaluateDiscrepancy(
        decimal satAmount,
        decimal erpAmount,
        string satStatus,
        string erpStatus,
        SatBlacklistRecord? blacklistMatch)
    {

        if (blacklistMatch != null)
        {
            if (blacklistMatch.TaxpayerSituation == "DEFINITIVO")
            {
                return (
                    "EMISOR_LISTA_NEGRA_69B",
                    "CRITICO",
                    $"BLOQUEO EFOS: Contribuyente DEFINITIVO publicado en DOF ({blacklistMatch.DofPublicationDateUtc:yyyy-MM-dd}). Desactivar proveedor de inmediato, revocar accesos al portal y preparar auto-corrección fiscal."
                );
            }
            if (blacklistMatch.TaxpayerSituation == "PRESUNTO")
            {
                return (
                    "EMISOR_LISTA_NEGRA_69B",
                    "CRITICO",
                    $"BLOQUEO PREVENTIVO: Contribuyente en estatus PRESUNTO Art. 69-B. Prohibida toda dispersión o pago. Exigir pruebas de materialidad en menos de 5 días hábiles."
                );
            }
            if (blacklistMatch.TaxpayerSituation == "DESVIRTUADO" && RequireLegalClearanceForBlacklist && string.IsNullOrWhiteSpace(blacklistMatch.LegalClearanceFileNumber))
            {
                return (
                    "EMISOR_LISTA_NEGRA_69B",
                    "ALTO",
                    "Contribuyente desvirtuado pero sin folio de dictamen legal interno validado. Operación en retención preventiva."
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
                "CRÍTICO: Factura cancelada en el SAT pero vigente en ERP. Riesgo de tipificación fiscal indebida. Bloquear pago bancario inmediatamente y notificar a Dirección Fiscal."
            );
        }

        if (!satIsCancel && erpIsCancel)
        {
            return (
                "CANCELADO_ERP_ACTIVO_SAT",
                "ALTO",
                "Riesgo de discrepancia fiscal: ERP canceló la operación pero SAT la mantiene vigente. Obligatorio obtener acuse de aceptación de cancelación del receptor."
            );
        }

        if (erpIsMissing)
        {
            return (
                "FALTANTE_EN_ERP",
                "ALTO",
                "CFDI existente en el SAT sin orden de compra ni provisión en el ERP. Investigar posible gasto no autorizado o fraude interno."
            );
        }

        var diff = Math.Abs(satAmount - erpAmount);
        if (diff > MaxCentTolerance)
        {
            return (
                "DIFERENCIA_IMPORTE",
                "ALTO",
                $"Discrepancia estricta de ${diff:N2} MXN detectada. Tolerancia cero requerida. Conciliación exacta al centavo. Revisar partida por partida."
            );
        }

        return ("CONCILIADO_OK", "BAJO", "Conciliación certificada al centavo. Sin diferencias detectadas.");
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
                return (true, "CRITICO", $"BLOQUEO ABSOLUTO: Proveedor catalogado como EFOS DEFINITIVO en DOF. Procedimiento de terminación de contrato mercantil.");
            }
            if (blacklistMatch.TaxpayerSituation == "PRESUNTO")
            {
                return (true, "CRITICO", $"BLOQUEO PREVENTIVO INMEDIATO: Proveedor en presunción de operaciones simuladas (Art. 69-B). Suspensión cautelar de pagos.");
            }
            if (blacklistMatch.ListType == "ART_69_NO_LOCALIZADOS")
            {
                return (true, "ALTO", $"BLOQUEO POR DOMICILIO: Proveedor clasificado como NO LOCALIZADO por el SAT (Art. 69).");
            }
            if (blacklistMatch.TaxpayerSituation == "DESVIRTUADO" && string.IsNullOrWhiteSpace(blacklistMatch.LegalClearanceFileNumber))
            {
                return (true, "MEDIO", "Proveedor desvirtuado pendiente de registro de folio de dictamen legal favorable.");
            }
        }

        if (activeCancelledSatInvoicesCount > 0)
        {
            return (true, "CRITICO", $"BLOQUEO OPERATIVO: Proveedor presenta {activeCancelledSatInvoicesCount} factura(s) cancelada(s) ante el SAT (${exposureAmount:N2} MXN en riesgo de deducción). Pagos congelados.");
        }

        return (false, "BAJO", "Proveedor certificado con estatus de cumplimiento fiscal limpio.");
    }
}
