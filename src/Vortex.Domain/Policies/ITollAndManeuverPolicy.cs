using System;

namespace Vortex.Domain.Policies
{
        public interface ITollAndManeuverPolicy
    {
        int CompanyId { get; }

                (string Status, decimal VarianceAmount, bool IsOperatorDeduction, string Remarks) EvaluateTollCrossing(
            bool isAuthorizedRoute,
            decimal expectedAmount,
            decimal chargedAmount,
            int expectedAxles,
            int billedAxles);

                (bool IsApproved, string Status, string Notes) EvaluateManeuverAuthorization(
            string maneuverType,
            decimal totalAmount,
            bool hasEvidencePhoto,
            bool isIntermodal);

                (string Status, decimal DifferenceAmount, bool AutoApprove, string Notes) EvaluateTollInvoiceReconciliation(
            decimal expectedTotal,
            decimal invoicedTotal);
    }

        public class DefaultTollAndManeuverPolicy : ITollAndManeuverPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

        public (string Status, decimal VarianceAmount, bool IsOperatorDeduction, string Remarks) EvaluateTollCrossing(
            bool isAuthorizedRoute,
            decimal expectedAmount,
            decimal chargedAmount,
            int expectedAxles,
            int billedAxles)
        {
            var variance = chargedAmount - expectedAmount;

            if (!isAuthorizedRoute)
            {

                if (chargedAmount > 150.0m)
                {
                    return ("CRUCE_NO_AUTORIZADO", variance, true, $"Caseta fuera de ruta asignada (${chargedAmount:F2} MXN). Se aplica deducción preventiva a operador");
                }

                return ("CONCILIADO_CONFORME", variance, false, $"Cruce en caseta auxiliar de contingencia dentro del margen de costo tolerado (${chargedAmount:F2} MXN)");
            }

            if (expectedAxles != billedAxles)
            {
                var percentDiff = expectedAmount > 0 ? (Math.Abs(variance) / expectedAmount) * 100m : 0m;
                if (percentDiff > 5.0m)
                {
                    return ("DISCREPANCIA_EJES", variance, false, $"Discrepancia de clasificación en carril ({billedAxles} ejes cobrados vs {expectedAxles} autorizados). Varianza: ${variance:F2} MXN ({percentDiff:F1}%)");
                }
            }

            return ("CONCILIADO_CONFORME", variance, false, "Cruce verificado conforme a ruta y número de ejes autorizados");
        }

        public (bool IsApproved, string Status, string Notes) EvaluateManeuverAuthorization(
            string maneuverType,
            decimal totalAmount,
            bool hasEvidencePhoto,
            bool isIntermodal)
        {
            if (totalAmount <= 0)
                return (false, "RECHAZADO", "El importe de la maniobra debe ser mayor a cero");

            if (totalAmount <= 3500.0m)
            {
                return (true, "AUTORIZADO", $"Maniobra de tipo {maneuverType} aprobada dentro del umbral estándar ($3,500 MXN)");
            }

            if (!hasEvidencePhoto)
            {
                return (false, "REQUIERE_EVIDENCIA_Y_AUTORIZACION", $"Maniobra por ${totalAmount:F2} MXN excede el umbral estándar y requiere fotografía de talón/sello de maniobristas");
            }

            return (true, "AUTORIZADO_CON_EXCEPCION", $"Maniobra por ${totalAmount:F2} MXN autorizada con evidencia documental");
        }

        public (string Status, decimal DifferenceAmount, bool AutoApprove, string Notes) EvaluateTollInvoiceReconciliation(
            decimal expectedTotal,
            decimal invoicedTotal)
        {
            var diff = Math.Abs(invoicedTotal - expectedTotal);
            if (diff <= 1.00m)
            {
                return ("CONCILIADO_CONFORME", diff, true, $"Conciliación de peaje conforme. Varianza de centavos (${diff:F2} MXN) dentro de tolerancia ($1.00 MXN)");
            }

            return ("DIFERENCIA_EN_ACLARACION", diff, false, $"Diferencia de ${diff:F2} MXN entre cruces telemáticos y factura de proveedor excede tolerancia permitida ($1.00 MXN)");
        }
    }

        public class StrictProfileTollAndManeuverPolicy : ITollAndManeuverPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

        public (string Status, decimal VarianceAmount, bool IsOperatorDeduction, string Remarks) EvaluateTollCrossing(
            bool isAuthorizedRoute,
            decimal expectedAmount,
            decimal chargedAmount,
            int expectedAxles,
            int billedAxles)
        {
            var variance = chargedAmount - expectedAmount;

            if (!isAuthorizedRoute)
            {
                return ("CRUCE_NO_AUTORIZADO", variance, true, $"Alerta Seguridad: Cruce en caseta no autorizada fuera del corredor seguro. Deducción automática 100% a operador (${chargedAmount:F2} MXN)");
            }

            if (expectedAxles != billedAxles)
            {
                return ("DISCREPANCIA_EJES", variance, false, $"Inconsistencia de carril Eficiencia: {billedAxles} ejes registrados vs {expectedAxles} configurados. Apertura automática de aclaración ante concesionaria");
            }

            return ("CONCILIADO_CONFORME", variance, false, "Cruce Seguridad verificado en corredor seguro y ejes certificados");
        }

        public (bool IsApproved, string Status, string Notes) EvaluateManeuverAuthorization(
            string maneuverType,
            decimal totalAmount,
            bool hasEvidencePhoto,
            bool isIntermodal)
        {
            if (totalAmount <= 0)
                return (false, "RECHAZADO", "Importe no válido");

            if (isIntermodal && !hasEvidencePhoto)
            {
                return (false, "RECHAZADO_FALTA_EVIDENCIA_INTERMODAL", "Política Seguridad: Toda maniobra intermodal ferroviaria requiere fotografía del contenedor y sello fiscal de rampa");
            }

            if (totalAmount <= 1500.0m)
            {
                return (true, "AUTORIZADO", $"Maniobra autorizada bajo límite estricto ($1,500 MXN)");
            }

            if (!hasEvidencePhoto)
            {
                return (false, "RECHAZADO_FALTA_EVIDENCIA", $"Maniobra por ${totalAmount:F2} MXN requiere evidencia fotográfica obligatoria");
            }

            return (true, "AUTORIZADO_ESPECIALIZADO", $"Maniobra intermodal/patio autorizada con certificación documental completa");
        }

        public (string Status, decimal DifferenceAmount, bool AutoApprove, string Notes) EvaluateTollInvoiceReconciliation(
            decimal expectedTotal,
            decimal invoicedTotal)
        {
            var diff = Math.Abs(invoicedTotal - expectedTotal);
            if (diff == 0.00m)
            {
                return ("CONCILIADO_CONFORME", 0.0m, true, "Conciliación exacta al centavo ($0.00 MXN) aprobada para pago");
            }

            return ("DIFERENCIA_EN_ACLARACION", diff, false, $"Auditoría OEA / Eficiencia exige cuadre exacto. Varianza de ${diff:F2} MXN enviada a aclaración formal");
        }
    }
}
