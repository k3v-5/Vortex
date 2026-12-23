using System;

namespace Vortex.Domain.Policies
{
        public interface IFuelManagementPolicy
    {
        int CompanyId { get; }

                (string Status, string Reason, decimal DiscrepancyPercent) EvaluateRefillDiscrepancy(decimal invoicedLiters, decimal physicalLiters);

                (bool IsBlocked, string AlertDescription) EvaluateWaterContamination(decimal waterHeightMm);

                (string EfficiencyStatus, string Notes) EvaluateFuelEfficiency(decimal efficiencyKmpl, decimal expectedKmpl, decimal odometerDiscrepancyKm);

                (string Status, string Notes) EvaluateRouteVoucherConfirmation(decimal authorizedLiters, decimal confirmedLiters, decimal authorizedAmount, decimal confirmedAmount);

                (string ReconciliationStatus, string Notes) EvaluateInvoiceReconciliation(decimal invoicedAmount, decimal voucherAmount);
    }

        public class DefaultFuelManagementPolicy : IFuelManagementPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

        public (string Status, string Reason, decimal DiscrepancyPercent) EvaluateRefillDiscrepancy(decimal invoicedLiters, decimal physicalLiters)
        {
            if (invoicedLiters <= 0)
                return ("RECHAZADO", "Volumen facturado no puede ser menor o igual a cero", 0.0m);

            var diffLiters = physicalLiters - invoicedLiters;
            var percent = (diffLiters / invoicedLiters) * 100m;

            if (Math.Abs(percent) <= 0.5m)
            {
                return ("CONFIRMADO_INVENTARIO", $"Discrepancia de {percent:F2}% dentro de la tolerancia de merma permitida (±0.5%)", percent);
            }

            if (percent < -0.5m)
            {
                return ("OBSERVADO_FALTANTE", $"Faltante físico de {Math.Abs(diffLiters):F2} L ({percent:F2}%) supera el 0.5% tolerado. Requiere nota de crédito al proveedor", percent);
            }

            return ("CONFIRMADO_INVENTARIO", $"Excedente físico recibido de {diffLiters:F2} L (+{percent:F2}%) ingresado a inventario", percent);
        }

        public (bool IsBlocked, string AlertDescription) EvaluateWaterContamination(decimal waterHeightMm)
        {
            if (waterHeightMm >= 25.0m)
            {
                return (true, $"Nivel crítico de agua en fondo ({waterHeightMm:F1} mm >= 25.0 mm). Tanque bloqueado preventivamente para evitar daños mecánicos");
            }

            if (waterHeightMm >= 15.0m)
            {
                return (false, $"Alerta preventiva de condensación ({waterHeightMm:F1} mm). Programar purga de tanque en las próximas 48 horas");
            }

            return (false, "Nivel de agua en fondo conforme a especificación");
        }

        public (string EfficiencyStatus, string Notes) EvaluateFuelEfficiency(decimal efficiencyKmpl, decimal expectedKmpl, decimal odometerDiscrepancyKm)
        {
            if (odometerDiscrepancyKm > 100.0m)
            {
                return ("BAJO_RENDIMIENTO_ALERTA", $"Discrepancia severa entre odómetro de cabina y telemetría ECM ({odometerDiscrepancyKm:F1} km > 100 km). Sospecha de manipulación");
            }

            if (efficiencyKmpl < 2.20m)
            {
                return ("BAJO_RENDIMIENTO_ALERTA", $"Rendimiento de {efficiencyKmpl:F2} km/l es inferior al mínimo tolerado de 2.20 km/l (esperado: {expectedKmpl:F2} km/l)");
            }

            if (efficiencyKmpl > 3.80m)
            {
                return ("ALTO_RENDIMIENTO_ANOMALO", $"Rendimiento de {efficiencyKmpl:F2} km/l es anómalamente alto. Verificar si no se cargó tanque completo");
            }

            return ("NORMAL", $"Rendimiento de {efficiencyKmpl:F2} km/l dentro de parámetros operacionales normales");
        }

        public (string Status, string Notes) EvaluateRouteVoucherConfirmation(decimal authorizedLiters, decimal confirmedLiters, decimal authorizedAmount, decimal confirmedAmount)
        {
            if (authorizedLiters <= 0)
                return ("CANCELADO", "Litros autorizados deben ser mayores a cero");

            var percentDiff = ((confirmedLiters - authorizedLiters) / authorizedLiters) * 100m;

            if (Math.Abs(percentDiff) <= 3.0m)
            {
                return ("DESPACHADO_CONFIRMADO", $"Carga confirmada dentro de la tolerancia de ±3.0% ({percentDiff:F2}%)");
            }

            if (percentDiff > 3.0m)
            {
                return ("DESPACHADO_CONFIRMADO", $"Carga excedió el volumen autorizado por {percentDiff:F2}%. Diferencia sujeta a revisión administrativa");
            }

            return ("DESPACHADO_CONFIRMADO", $"Carga confirmada con volumen menor al autorizado ({percentDiff:F2}%)");
        }

        public (string ReconciliationStatus, string Notes) EvaluateInvoiceReconciliation(decimal invoicedAmount, decimal voucherAmount)
        {
            var diff = Math.Abs(voucherAmount - invoicedAmount);
            if (diff <= 0.50m)
            {
                return ("CONCILIADO_EXACTO", $"Conciliación conforme. Varianza de ${diff:F2} MXN dentro de tolerancia ($0.50 MXN)");
            }

            return ("EN_DISPUTA_PROVEEDOR", $"Diferencia de ${diff:F2} MXN entre vales y factura excede el margen permitido ($0.50 MXN)");
        }
    }

        public class StrictProfileFuelManagementPolicy : IFuelManagementPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

        public (string Status, string Reason, decimal DiscrepancyPercent) EvaluateRefillDiscrepancy(decimal invoicedLiters, decimal physicalLiters)
        {
            if (invoicedLiters <= 0)
                return ("RECHAZADO", "Volumen facturado no válido", 0.0m);

            var diffLiters = physicalLiters - invoicedLiters;
            var percent = (diffLiters / invoicedLiters) * 100m;

            if (Math.Abs(percent) <= 0.15m)
            {
                return ("CONFIRMADO_INVENTARIO", $"Recepción aprobada bajo estándar Seguridad. Discrepancia {percent:F2}% dentro de tolerancia estricta (±0.15%)", percent);
            }

            if (percent < -0.15m)
            {
                return ("OBSERVADO_FALTANTE", $"Faltante físico crítico de {Math.Abs(diffLiters):F2} L ({percent:F2}%). Bloqueo de pago de factura y deducción obligatoria inmediata", percent);
            }

            return ("CONFIRMADO_INVENTARIO", $"Excedente físico de {diffLiters:F2} L (+{percent:F2}%) registrado bajo bitácora de calibración", percent);
        }

        public (bool IsBlocked, string AlertDescription) EvaluateWaterContamination(decimal waterHeightMm)
        {

            if (waterHeightMm >= 3.0m)
            {
                return (true, $"Nivel inadmisible de agua en fondo ({waterHeightMm:F1} mm >= 3.0 mm). Bloqueo INMEDIATO del tanque para salvaguardar sistemas de inyección Euro VI Eficiencia");
            }

            if (waterHeightMm > 1.0m)
            {
                return (false, $"Advertencia de condensación ({waterHeightMm:F1} mm). Drenaje mandatorio antes del próximo ciclo de despacho");
            }

            return (false, "Tanque 100% libre de agua y sedimentos");
        }

        public (string EfficiencyStatus, string Notes) EvaluateFuelEfficiency(decimal efficiencyKmpl, decimal expectedKmpl, decimal odometerDiscrepancyKm)
        {
            if (odometerDiscrepancyKm > 25.0m)
            {
                return ("BAJO_RENDIMIENTO_ALERTA", $"Discrepancia telemática inaceptable entre odómetro y ECM ({odometerDiscrepancyKm:F1} km > 25 km). Posible evasión de combustible o alteración de sensor");
            }

            if (efficiencyKmpl < 2.60m)
            {
                return ("BAJO_RENDIMIENTO_ALERTA", $"Rendimiento de {efficiencyKmpl:F2} km/l incumple el estándar Eficiencia/EPA (mínimo exigido: 2.60 km/l)");
            }

            if (efficiencyKmpl > 3.60m)
            {
                return ("ALTO_RENDIMIENTO_ANOMALO", $"Rendimiento de {efficiencyKmpl:F2} km/l sobrepasa el límite físico esperado. Requiere auditoría de tanque");
            }

            return ("NORMAL", $"Rendimiento de {efficiencyKmpl:F2} km/l certificado conforme a metas Eficiencia");
        }

        public (string Status, string Notes) EvaluateRouteVoucherConfirmation(decimal authorizedLiters, decimal confirmedLiters, decimal authorizedAmount, decimal confirmedAmount)
        {
            if (confirmedLiters > authorizedLiters)
            {
                var extra = confirmedLiters - authorizedLiters;
                return ("DESPACHADO_CONFIRMADO", $"Alerta: Despacho excedió los litros autorizados en {extra:F2} L. Descuento automático a cuenta de operador por política Seguridad");
            }

            return ("DESPACHADO_CONFIRMADO", "Despacho en ruta certificado dentro del cupo autorizado");
        }

        public (string ReconciliationStatus, string Notes) EvaluateInvoiceReconciliation(decimal invoicedAmount, decimal voucherAmount)
        {
            var diff = Math.Abs(voucherAmount - invoicedAmount);
            if (diff == 0.0m)
            {
                return ("CONCILIADO_EXACTO", "Conciliación exacta al centavo ($0.00 MXN de diferencia)");
            }

            return ("EN_DISPUTA_PROVEEDOR", $"Diferencia de ${diff:F2} MXN no admitida bajo política de Cero Tolerancia ($0.00 MXN)");
        }
    }
}
