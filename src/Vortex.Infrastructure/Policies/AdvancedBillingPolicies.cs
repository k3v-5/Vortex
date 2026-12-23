using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultAdvancedBillingPolicy : IAdvancedBillingPolicy
{
    public (bool IsValid, string Reason) ValidateTaxRetention(string taxRegime, decimal subtotal, decimal retentionIva, decimal retentionIsr)
    {
        if (subtotal <= 0) return (true, "Subtotal cero.");

        var expectedVatRet = Math.Round(subtotal * 0.04m, 2);
        if (Math.Abs(retentionIva - expectedVatRet) > 0.05m)
        {
            return (false, $"Discrepancia en retención de IVA: calculado ${retentionIva:N2} vs esperado 4% (${expectedVatRet:N2}).");
        }

        return (true, "Retenciones fiscales conformes.");
    }

    public (bool IsValid, string Reason) ValidateCancellationMotive(string motiveCode, string? replacementUuid)
    {
        if (motiveCode == "01")
        {
            if (string.IsNullOrWhiteSpace(replacementUuid) || replacementUuid.Trim().Length < 36)
            {
                return (false, "El motivo de cancelación 01 (Comprobante emitido con errores con relación) requiere un UUID fiscal de sustitución válido.");
            }
        }
        return (true, "Motivo de cancelación validado conforme al anexo 20 SAT.");
    }

    public (bool IsValid, string Reason) ValidateCreditDaysExceeded(int creditDays, decimal pendingBalance)
    {
        if (pendingBalance > 0 && creditDays > 45)
        {
            return (false, $"El cliente excede el plazo máximo de crédito ({creditDays} días > 45 días permitidos).");
        }
        return (true, "Crédito en días operativos dentro del rango estándar.");
    }

    public (bool IsValid, string Reason) ValidateBatchInvoicingThreshold(int ordersCount, decimal totalAmount)
    {
        if (ordersCount > 50)
        {
            return (false, $"No se permite consolidar más de 50 pedidos en una sola factura (solicitados: {ordersCount}).");
        }
        return (true, "Lote de facturación en umbral permitido.");
    }
}

public class StrictProfileAdvancedBillingPolicy : IAdvancedBillingPolicy
{
    public (bool IsValid, string Reason) ValidateTaxRetention(string taxRegime, decimal subtotal, decimal retentionIva, decimal retentionIsr)
    {
        if (subtotal <= 0) return (true, "Subtotal cero.");

        var expectedVatRet = Math.Round(subtotal * 0.04m, 2);
        if (Math.Abs(retentionIva - expectedVatRet) > 0.01m)
        {
            return (false, $"Seguridad / Nivel Operativo: La retención de IVA debe coincidir al centavo (${retentionIva:N2} != ${expectedVatRet:N2}).");
        }

        if ((taxRegime ?? string.Empty).ToUpperInvariant().Contains("RESICO") || (taxRegime ?? string.Empty).Contains("626"))
        {
            var expectedIsrRet = Math.Round(subtotal * 0.0125m, 2);
            if (Math.Abs(retentionIsr - expectedIsrRet) > 0.01m)
            {
                return (false, $"RESICO Estricto: Se requiere retención del 1.25% de ISR (${expectedIsrRet:N2}), pero se recibió ${retentionIsr:N2}.");
            }
        }

        return (true, "Retenciones fiscales Seguridad verificadas.");
    }

    public (bool IsValid, string Reason) ValidateCancellationMotive(string motiveCode, string? replacementUuid)
    {
        if (motiveCode == "01")
        {
            if (string.IsNullOrWhiteSpace(replacementUuid) || replacementUuid.Trim().Length != 36)
            {
                return (false, "Auditoría Estricta: Se requiere UUID sustituto de 36 caracteres exactos para cancelación 01.");
            }
        }
        if (motiveCode == "02" || motiveCode == "03")
        {
            return (true, "Cancelación directa autorizada.");
        }
        return (true, "Motivo validado.");
    }

    public (bool IsValid, string Reason) ValidateCreditDaysExceeded(int creditDays, decimal pendingBalance)
    {
        if (pendingBalance > 0 && creditDays > 15)
        {
            return (false, $"Seguridad Bloqueo de Facturación: El cliente presenta saldo insoluto (${pendingBalance:N2}) con más de 15 días de vencimiento ({creditDays} días).");
        }
        return (true, "Crédito verificado con tolerancia estricta.");
    }

    public (bool IsValid, string Reason) ValidateBatchInvoicingThreshold(int ordersCount, decimal totalAmount)
    {
        if (ordersCount > 25)
        {
            return (false, $"Tope Seguridad: Límite de 25 cartas porte por CFDI consolidado para trazabilidad aduanera (recibidos: {ordersCount}).");
        }
        return (true, "Lote consolidado dentro del estándar de auditoría.");
    }
}
