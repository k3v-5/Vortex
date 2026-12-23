using System;
using System.Collections.Generic;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService
{
    private static string InferDomainFromKey(string screenKey)
    {
        if (string.IsNullOrWhiteSpace(screenKey)) return "Master";
        var dot = screenKey.IndexOf('.');
        if (dot > 0) return screenKey[..dot];

        var lower = screenKey.ToLowerInvariant();
        if (lower.Contains("assignment") || lower.Contains("unit") || lower.Contains("fleet") || lower.Contains("trip") || lower.Contains("yard")) return "Fleet";
        if (lower.Contains("work") || lower.Contains("tire") || lower.Contains("maint") || lower.Contains("purchase")) return "Workshop";
        if (lower.Contains("invoic") || lower.Contains("cfdi") || lower.Contains("bill") || lower.Contains("credit") || lower.Contains("sat")) return "Billing";
        if (lower.Contains("fuel") || lower.Contains("diesel") || lower.Contains("tank")) return "Fuel";
        if (lower.Contains("pay") || lower.Contains("employ") || lower.Contains("settle") || lower.Contains("loan")) return "Payroll";
        if (lower.Contains("bank") || lower.Contains("treasur") || lower.Contains("petty") || lower.Contains("reconcil")) return "Treasury";
        if (lower.Contains("custom") || lower.Contains("agree") || lower.Contains("tariff") || lower.Contains("crm")) return "Commercial";
        if (lower.Contains("exec") || lower.Contains("dashboard") || lower.Contains("bi")) return "Executive";
        return "Master";
    }

    private static bool IsTechnicalScreenTitle(string? title, string screenKey)
    {
        if (string.IsNullOrWhiteSpace(title)) return true;
        return string.Equals(title, screenKey, StringComparison.OrdinalIgnoreCase)
            || title.StartsWith("SCR_", StringComparison.OrdinalIgnoreCase)
            || (title.Contains('.') && !title.Contains(' '));
    }

    private static string ResolveFriendlyTitleEs(string screenKey, string domain)
    {
        var lower = screenKey.ToLowerInvariant();
        if (lower.Contains("assignmentorder")) return "Órdenes de Asignación y Despacho";
        if (lower.Contains("unit")) return "Catálogo Maestro de Unidades";
        if (lower.Contains("workorder")) return "Órdenes de Trabajo de Taller";
        if (lower.Contains("invoice") || lower.Contains("cfdi")) return "Facturación CFDI 4.0 y Carta Porte";
        if (lower.Contains("tripsettlement")) return "Liquidaciones de Viaje y Choferes";
        if (lower.Contains("bankaccount") || lower.Contains("treasury")) return "Tesorería y Cuentas Bancarias";
        if (lower.Contains("fuel") || lower.Contains("tank")) return "Combustible y Tanques de Patio";
        if (lower.Contains("employee")) return "Directorio de Empleados y Operadores";
        if (lower.Contains("customer")) return "Cartera de Clientes y Crédito";
        if (lower.Contains("dashboard")) return "Tablero Ejecutivo Integral";

        return $"Módulo Operativo ({TranslateDomainEs(domain)})";
    }

    private static string TranslateDomainEs(string domain) => domain.ToUpperInvariant() switch
    {
        "FLEET" => "Flota y Despacho",
        "WORKSHOP" => "Taller y Mantenimiento",
        "BILLING" => "Facturación y Cumplimiento SAT",
        "FUEL" => "Combustible y Patios",
        "PAYROLL" => "Nómina y Capital Humano",
        "TREASURY" => "Tesorería y Bancos",
        "COMMERCIAL" => "Comercial y Convenios",
        "EXECUTIVE" => "Dirección y Analítica",
        _ => "Administración y Seguridad"
    };

    private static (string PurposeEs, string PurposeEn, IReadOnlyList<string> StepsEs, IReadOnlyList<string> StepsEn) BuildDomainWorkflowGuide(
        string screenKey,
        string displayEs,
        string displayEn,
        string domain)
    {
        var lower = screenKey.ToLowerInvariant();

        if (lower.Contains("assignmentorder"))
        {
            return (
                "En **Órdenes de Asignación** planificas, programas y despachas cada viaje de carga asignando tractocamión, operador, remolques, ruta origen-destino y fechas compromiso.",
                "In **Assignment Orders**, you plan, schedule, and dispatch freight trips by assigning tractor unit, driver, trailers, origin/destination route, and target timestamps.",
                new[]
                {
                    "1. Filtra por folio, estatus (`PROGRAMADO`, `EN_RUTA`, `CERRADO`), fecha o empresa activa desde la barra superior.",
                    "2. Crea o selecciona una orden de asignación indicando **Serie/Folio**, **Tipo de Viaje** (`SENCILLO` o `FULL`), **Origen** y **Destino**.",
                    "3. Asigna **Unidad (tractocamión)**, **Operador titular** y, si aplica, **Remolque 1 / Remolque 2** verificando vigencia física y documental.",
                    "4. Registra salida / seguimiento en ruta; al concluir el viaje, la orden queda disponible para **Liquidación de Chofer** y **Facturación CFDI / Carta Porte**."
                },
                new[]
                {
                    "1. Filter by folio, status, date, or active company from the top bar.",
                    "2. Create or select an assignment order specifying **Series/Folio**, **Trip Type**, **Origin**, and **Destination**.",
                    "3. Assign **Unit**, **Primary Driver**, and optional **Trailers**.",
                    "4. Track departure/transit; upon completion it feeds **Trip Settlements** and **CFDI / Carta Porte**."
                }
            );
        }

        if (lower.Contains("tripsettlement") || domain.Equals("Payroll", StringComparison.OrdinalIgnoreCase))
        {
            return (
                $"En **{displayEs}** administras el expediente del personal, cálculo de percepciones/deducciones y liquidaciones de viaje con sus anticipos, vales de combustible y comprobaciones.",
                $"In **{displayEn}**, you manage workforce records, payroll deductions/earnings, and driver trip settlements with fuel vouchers and expenses.",
                new[]
                {
                    "1. Selecciona la empresa activa y busca por trabajador, operador o periodo/folio.",
                    "2. Valida que los viajes incluidos estén cerrados y revisa gastos comprobables, anticipos y consumos de diésel.",
                    "3. Calcula el neto a pagar o autoriza movimientos únicamente con usuario autorizado vigente.",
                    "4. Emite el recibo correspondiente o exporta el resumen operativo a Excel."
                },
                new[]
                {
                    "1. Select the active company and filter by employee, driver, or settlement folio.",
                    "2. Verify completed trips, fuel vouchers, expenses, and advances.",
                    "3. Calculate net payout and authorize with valid permissions.",
                    "4. Export or issue the official receipt."
                }
            );
        }

        return domain.ToUpperInvariant() switch
        {
            "FLEET" => (
                $"En **{displayEs}** controlas la operación y disponibilidad de tu flota (unidades, remolques, despachos, inspecciones físico-mecánicas o telemetría GPS).",
                $"In **{displayEn}**, you manage fleet availability, units, trailers, dispatch orders, inspections, and GPS telemetry.",
                new[]
                {
                    "1. Usa los filtros superiores o pestañas para localizar unidades, remolques o folios de operación.",
                    "2. Haz clic en **Nuevo / Registrar** para capturar un alta, o selecciona una fila para ver detalle, editar estatus o registrar eventos.",
                    "3. Revisa alertas documentales (seguros, permisos SCT, inspecciones) antes de asignar equipo a un viaje."
                },
                new[]
                {
                    "1. Use top filters or tabs to locate units, trailers, or operation folios.",
                    "2. Click New or select a row to edit status, inspect logs, or capture events.",
                    "3. Check insurance and regulatory permit alerts before dispatch."
                }
            ),
            "WORKSHOP" => (
                $"En **{displayEs}** gestionas el mantenimiento preventivo/correctivo de la flota, órdenes de trabajo, órdenes de compra de refacciones y ciclo de vida de llantas.",
                $"In **{displayEn}**, you control preventive/corrective work orders, spare parts procurement, and tire asset lifecycle.",
                new[]
                {
                    "1. Filtra órdenes abiertas o en proceso por unidad económica, taller o tipo de mantenimiento.",
                    "2. Registra tareas mecánicas, refacciones consumidas y mano de obra para actualizar costos reales de la unidad.",
                    "3. Cierra la orden al completar pruebas para liberar el tractocamión o remolque a Operaciones."
                },
                new[]
                {
                    "1. Filter open or active orders by unit, workshop, or maintenance type.",
                    "2. Record tasks, spare parts, and labor costs.",
                    "3. Close completed work orders to release the unit back to Fleet."
                }
            ),
            "BILLING" => (
                $"En **{displayEs}** controlas la emisión fiscal CFDI 4.0, Complemento Carta Porte 3.1, Complementos de Pago REP 2.0, Notas de Crédito y descargas masivas ante el SAT.",
                $"In **{displayEn}**, you handle CFDI 4.0 invoicing, Carta Porte 3.1, REP 2.0 payment complements, credit notes, and SAT downloads.",
                new[]
                {
                    "1. Verifica que emisor y cliente tengan RFC, Régimen Fiscal, Código Postal y Uso CFDI válidos (sin espacios).",
                    "2. Revisa borradores, partidas/conceptos y retenciones (IVA / ISR) o nodos Carta Porte si es factura de flete.",
                    "3. Ejecuta el timbrado mediante el proveedor PAC configurado y descarga XML/PDF o acuses."
                },
                new[]
                {
                    "1. Ensure issuer and customer RFC, tax regime, postal code, and CFDI use are valid.",
                    "2. Review draft line items, taxes, and Carta Porte nodes.",
                    "3. Stamp via configured PAC provider and download XML/PDF."
                }
            ),
            "FUEL" => (
                $"En **{displayEs}** auditas niveles de tanques en patio, despachos de diésel por unidad/operador, rendimientos km/l y conciliación contra facturas de combustible.",
                $"In **{displayEn}**, you audit yard tank levels, diesel dispatches per unit/driver, km/L efficiency, and fuel invoice reconciliation.",
                new[]
                {
                    "1. Selecciona el tanque, estación o rango de fechas en la barra de filtros.",
                    "2. Registra cargas verificando odómetro, litros despachados y rendimiento esperado.",
                    "3. Concilia tickets y vales de ruta contra facturas del proveedor."
                },
                new[]
                {
                    "1. Select tank, station, or date range.",
                    "2. Log fuel dispatches checking odometer, liters, and fuel efficiency.",
                    "3. Reconcile route vouchers against supplier invoices."
                }
            ),
            "TREASURY" => (
                $"En **{displayEs}** administras cuentas bancarias, movimientos de ingresos/egresos, caja chica, conciliaciones bancarias y programación de pagos.",
                $"In **{displayEn}**, you manage bank accounts, inflows/outflows, petty cash, bank reconciliation, and payment schedules.",
                new[]
                {
                    "1. Elige la cuenta bancaria o fondo fijo desde el selector superior.",
                    "2. Captura o importa movimientos bancarios y concílialos contra facturas CxC / CxP o liquidaciones.",
                    "3. Verifica saldos disponibles antes de autorizar dispersiones o transferencias."
                },
                new[]
                {
                    "1. Choose the bank account or petty cash fund from the selector.",
                    "2. Capture or match bank movements against AR/AP invoices and settlements.",
                    "3. Confirm available balances before authorizing transfers."
                }
            ),
            "COMMERCIAL" => (
                $"En **{displayEs}** gestionas el catálogo de clientes, límites de crédito, convenios tarifarios por ruta/km y cargos accesorios.",
                $"In **{displayEn}**, you manage customers, credit limits, route tariff agreements, and accessorial charges.",
                new[]
                {
                    "1. Busca el cliente o convenio vigente por razón social, código o ruta.",
                    "2. Configura tarifas autorizadas, días de crédito y cargos adicionales (estadías, maniobras, pistas).",
                    "3. Las tarifas activas alimentan automáticamente cotizaciones, órdenes y facturación."
                },
                new[]
                {
                    "1. Search customer or pricing agreement by name, code, or lane.",
                    "2. Configure rates, credit terms, and accessorials.",
                    "3. Active tariffs feed quoting, assignment orders, and billing."
                }
            ),
            _ => (
                $"En **{displayEs}** consultas información operativa de la empresa activa, aplicas filtros dinámicos, ejecutas altas/cambios según tu rol y exportas reportes.",
                $"In **{displayEn}**, you consult company records, apply filters, run role-authorized actions, and export operational reports.",
                new[]
                {
                    "1. Utiliza los filtros de búsqueda superiores para acotar por fecha, texto o estatus.",
                    "2. Crea o selecciona un registro en la tabla para editar detalles o ejecutar autorizaciones.",
                    "3. Si un campo marca error, revisa el mensaje en rojo o pregúntame directamente por ese campo."
                },
                new[]
                {
                    "1. Use top search filters by date, text, or status.",
                    "2. Create or select a row to inspect or authorize.",
                    "3. Ask me about any specific field validation error."
                }
            )
        };
    }
}
