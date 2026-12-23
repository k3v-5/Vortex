using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart5
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "liquidaciones-bonos-prestaciones",
        Title = "Auditoría de Bonos y Rendimiento en Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DriverPayrollSettlementId", "ID Liq", "number", null, true, "center"),
        new BrowserColumnDto("BonusType", "Tipo Bono", "string", null, true, "center"),
        new BrowserColumnDto("BonusDescription", "Descripción", "string", null, true),
        new BrowserColumnDto("TargetMetricValue", "Meta", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("ActualMetricValue", "Real", "number", "{0:N2}", true, "right"),
        new BrowserColumnDto("BonusAmount", "Monto Bono", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ApprovedByUser", "Aprobado Por", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Bono", "text")
        }
        },
        storedProcedure: "stp_LiquidacionesBonos_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "addendas-masivas-monitor",
        Title = "Monitor de Inyección y Transmisión de Addendas Comerciales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FreightInvoiceId", "ID Factura", "number", null, true, "center"),
        new BrowserColumnDto("PurchaseOrderNumber", "Orden de Compra", "string", null, true, "center"),
        new BrowserColumnDto("DeliveryNoteNumber", "Remisión / Entrada", "string", null, true, "center"),
        new BrowserColumnDto("CedisStoreCode", "CEDIS Tienda", "string", null, true, "center"),
        new BrowserColumnDto("GeneratedAtUtc", "Fecha Generación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus Transmisión", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Orden de Compra o Remisión", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Reporte_Carga_Masiva_Addenda_Interfactura_v3"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cruces-peaje-electronico",
        Title = "Monitor de Cruces Electrónicos de Casetas (TAGs IAVE / PASE / TeleVía)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossingFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("TagNumber", "No. TAG", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("CrossingDateTimeUtc", "Fecha / Hora", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("BoothName", "Caseta", "string", null, true, "left"),
        new BrowserColumnDto("BilledAxleClass", "Ejes Cobrados", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedAxleClass", "Ejes Autorizados", "string", null, true, "center"),
        new BrowserColumnDto("ChargedAmount", "Importe Cobrado", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DifferenceAmount", "Diferencia", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
        new BrowserFilterDto("TagNumber", "No. TAG", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CasetasIAVE_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-casetas-facturas",
        Title = "Conciliación de Estados de Cuenta de Concesionarias vs Facturas CFDI SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("StatementFolio", "Folio Remesa", "string", null, true, "center"),
        new BrowserColumnDto("ProviderName", "Concesionaria", "string", null, true, "left"),
        new BrowserColumnDto("InvoiceUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("StatementDateUtc", "Fecha Estado Cuenta", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("TotalNetAmount", "Importe Total", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("CrossingCount", "Cruces Totales", "number", null, true, "center"),
        new BrowserColumnDto("ReconciledCount", "Cruces Conciliados", "number", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("ProviderName", "Concesionaria", "text"),
        new BrowserFilterDto("InvoiceUuid", "UUID SAT", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ConciliarCasetasFactura_Pendientes"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checkpoints-retrasos-sla",
        Title = "Control de Checkpoints, Casetas de Paso y Cumplimiento de SLA",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Tracking", "string", null, true, "center"),
        new BrowserColumnDto("SequenceOrder", "Secuencia", "number", null, true, "center"),
        new BrowserColumnDto("Name", "Checkpoint / Caseta", "string", null, true, "left"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "left"),
        new BrowserColumnDto("PlannedArrivalUtc", "Llegada Planificada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ActualArrivalUtc", "Llegada Real", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("DwellTimeMinutes", "Demora (min)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Notes", "Observaciones", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("checkpointStatus", "Estatus Checkpoint", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_CheckpointsRetrasosSla_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "vales-diesel-monitor",
        Title = "Monitor y Auditoría de Vales Electrónicos de Combustible Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Emisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("TractorPlate", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("RouteName", "Ruta / Tramo", "string", null, true, "left"),
        new BrowserColumnDto("FuelStationName", "Estación de Carga", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedLiters", "Litros Aut. (L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MaxAllowedAmountMxn", "Importe Máx. ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RequiresDualApproval", "Doble Firma", "boolean", null, true, "center"),
        new BrowserColumnDto("DualApprovalGranted", "Aprobado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FuelVouchers_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cargas-diesel-despachos",
        Title = "Bandeja General de Despachos y Cargas de Diésel en Bomba",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispensationTicketFolio", "Folio Ticket", "string", null, true, "center"),
        new BrowserColumnDto("DispensedAtUtc", "Fecha Despacho", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("VoucherFolio", "Folio Vale", "string", null, true, "center"),
        new BrowserColumnDto("DispensedLiters", "Litros Surtidos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PricePerLiter", "Precio/Litro ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Total Carga ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentOdometerKm", "Odómetro Actual", "number", "#,##0", true, "right"),
        new BrowserColumnDto("CalculatedKmPerLiter", "Rendimiento (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("IsInsideAuthorizedGeofence", "Geocerca Válida", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IsReconciledWithVendorInvoice", "Conciliado CXP", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FuelDispensations_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-ecm-ordena",
        Title = "Auditoría Telemática ECM, Rendimiento Km/L y Detección de Ordeña",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Auditoría", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("RouteTargetKmPerLiter", "Meta (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("EcmMeasuredKmPerLiter", "ECM Medido (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("PumpDispensedKmPerLiter", "Bomba (km/L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("VariancePercentage", "Varianza (%)", "number", "#,##0.00%", true, "right"),
        new BrowserColumnDto("FuelTheftSuspectedLiters", "Sospecha Ordeña (L)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("AnomalyDetected", "Anomalía", "boolean", null, true, "center"),
        new BrowserColumnDto("AnomalyClassification", "Clasificación", "string", null, true, "center"),
        new BrowserColumnDto("IsInvestigated", "Investigado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("classification", "Clasificación", "select", DefaultValue: "TODAS")
        }
        },
        storedProcedure: "stp_FuelEcmAnomalies_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "conciliacion-combustible-facturas-cxp",
        Title = "Conciliación de Cargas de Diésel con Facturas de Proveedores (CXP)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DispensationTicketFolio", "Folio Ticket", "string", null, true, "center"),
        new BrowserColumnDto("DispensedAtUtc", "Fecha Carga", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DispensedLiters", "Litros Surtidos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Importe Carga ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReconciledInvoiceFolio", "Factura CFDI", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IsReconciledWithVendorInvoice", "Conciliado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_FuelVendorInvoiceReconciliation_Browse_v1"
        );
    }
}
