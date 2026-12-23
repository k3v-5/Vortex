using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Logistics;

public static class LogisticsBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "auditoria-cartas-porte-proveedores",
        Title = "Validación de Cartas Porte Proveedores / Permisionarios CxP",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ProviderBusinessName", "Transportista Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("ProviderRfc", "RFC Emisor", "string", null, true, "center"),
        new BrowserColumnDto("SatUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("IdCCP", "IdCCP", "string", null, true, "center"),
        new BrowserColumnDto("SubtotalFreight", "Subtotal Flete", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatTransferred16", "IVA (16%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("VatRetained4", "Retención IVA (4%)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("IsRetention4PercentCompliant", "Cumple LIVA 4%", "boolean", null, true, "center"),
        new BrowserColumnDto("IsApprovedForPayment", "Aprobado CxP", "boolean", null, true, "center"),
        new BrowserColumnDto("SatStatus", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Proveedor, RFC o UUID", "text"),
        new BrowserFilterDto("approved", "Aprobado Pago", "boolean")
        }
        },
        storedProcedure: "stp_CartaPorteProveedores_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cartas-porte-traslado-canceladas",
        Title = "Reporte de Cartas Porte Canceladas y Sin Timbrar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Series", "Serie", "string", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerBusinessName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CancellationReasonCode", "Motivo Cancelación", "string", null, true, "center"),
        new BrowserColumnDto("ReplacementUuid", "UUID Sustituto", "string", null, true, "center"),
        new BrowserColumnDto("CancelledAtUtc", "Fecha Cancelación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("CancellationUser", "Cancelado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("reasonCode", "Motivo SAT", "text")
        }
        },
        storedProcedure: "stp_CartaPorteTrasladoCancelada_Grid_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-fatiga-nom087",
        Title = "Filtro Médico y Monitoreo de Fatiga Pre-Despacho Horas de Servicio-SCT-2",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AssessmentFolio", "Folio Filtro", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("VehicleEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("AssessmentDateUtc", "Fecha / Hora", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ConsecutiveRestHours", "Horas Descanso Previo", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("AccumulatedDrivingHoursLast24", "Horas Conducción 24h", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("BreathAlcoholReading", "Alcoholimetría", "number", "#,##0.0000", true, "right"),
        new BrowserColumnDto("FatigueScore", "Escala Fatiga", "number", null, true, "center"),
        new BrowserColumnDto("Nom087ComplianceStatus", "Cumplimiento Horas de Servicio", "string", null, true, "center"),
        new BrowserColumnDto("DispatchGateCleared", "Pase Despacho", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Operador o Unidad", "text"),
        new BrowserFilterDto("status", "Cumplimiento", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MonitoreoFatigaNOM087_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "calculo-huella-carbono-viajes",
        Title = "Cálculo de Huella de Carbono GEI e Intensidad CO2e por Viaje",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OriginLocation", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocation", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("CargoWeightTons", "Carga (Ton)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("DieselConsumedLiters", "Diésel (L)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalCo2eEmissionsKg", "Emisiones CO2e (kg)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("CarbonIntensityGramsCo2ePerTonKm", "Intensidad (g/t-km)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("EmissionsSavedKg", "Ahorro CO2e (kg)", "number", "#,##0.0", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio Viaje, Unidad u Origen/Destino", "text")
        }
        },
        storedProcedure: "stp_CalculoHuellaCarbonoViajes_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-incidencias-operativas",
        Title = "Auditoría y Reporte Histórico de Incidencias Operativas en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Incidencia", "string", null, true, "center"),
        new BrowserColumnDto("TripFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("IncidentTypeName", "Tipo de Incidencia", "string", null, true, "left"),
        new BrowserColumnDto("SeverityLevel", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("HighwayLocationOrReference", "Ubicación / Tramo Carretero", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedDelayMinutes", "Retraso (min)", "number", null, true, "center"),
        new BrowserColumnDto("EstimatedCost", "Costo Proyectado ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CustomerNotified", "Cliente Notificado", "boolean", null, true, "center"),
        new BrowserColumnDto("OccurredAtUtc", "Fecha Incidencia", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Viaje o Tipo", "text"),
        new BrowserFilterDto("SeverityLevel", "Severidad", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_IncidenciasOperaciones_Browser_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historial-movimientos-patio",
        Title = "Historial y Auditoría de Movimientos en Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MovementFolio", "Folio Maniobra", "string", null, true, "center"),
        new BrowserColumnDto("UnitOrTrailerIdentifier", "Recurso / Caja", "string", null, true, "left"),
        new BrowserColumnDto("OriginSlotCode", "Bahía Origen", "string", null, true, "center"),
        new BrowserColumnDto("DestinationSlotCode", "Bahía Destino", "string", null, true, "center"),
        new BrowserColumnDto("MovementReason", "Motivo", "string", null, true, "left"),
        new BrowserColumnDto("YardMuleEconomicNumber", "Mula / Tractor", "string", null, true, "center"),
        new BrowserColumnDto("YardOperatorFullName", "Maniobrista", "string", null, true, "left"),
        new BrowserColumnDto("CycleDurationMinutes", "Duración (min)", "number", null, true, "right"),
        new BrowserColumnDto("CostAmount", "Costo Maniobra", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda por Folio o Recurso", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("MovementReason", "Motivo", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_HistorialMovimientosPatio_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-patios-terminales",
        Title = "Catálogo Maestro de Patios Logísticos y Terminales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("YardCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("YardName", "Nombre de Patio", "string", null, true, "left"),
        new BrowserColumnDto("City", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("State", "Estado", "string", null, true, "center"),
        new BrowserColumnDto("TotalSlotsCapacity", "Capacidad Total", "number", null, true, "right"),
        new BrowserColumnDto("TotalRampBaysCapacity", "Rampas Andén", "number", null, true, "right"),
        new BrowserColumnDto("YardType", "Tipo de Patio", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_Patios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-tarifario-maniobras",
        Title = "Tarifario Maestro de Maniobras Internas de Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RateCode", "Código Tarifa", "string", null, true, "center"),
        new BrowserColumnDto("ServiceDescription", "Descripción del Servicio", "string", null, true, "left"),
        new BrowserColumnDto("BaseAmount", "Importe Base", "number", null, true, "right"),
        new BrowserColumnDto("TaxVatAmount", "IVA", "number", null, true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "number", null, true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("IsCustomerBillable", "Facturable a Cliente", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TarifarioManiobras_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inventario-uniformes-patio",
        Title = "Control de Stock y Niveles de Reorden de Uniformes en Patios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Prenda / EPP", "string", null, true, "left"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("StandardNorm", "Norma Técnica", "string", null, true, "center"),
        new BrowserColumnDto("YardLocation", "Patio / Almacén", "string", null, true, "left"),
        new BrowserColumnDto("StockQuantity", "Existencia", "number", "#,##0", true, "right"),
        new BrowserColumnDto("ReorderPoint", "Punto Reorden", "number", "#,##0", true, "right"),
        new BrowserColumnDto("NeedsReorder", "Alerta Stock", "boolean", null, true, "center"),
        new BrowserColumnDto("UnitCost", "Costo Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalValuation", "Valuación Total", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("Category", "Categoría Prenda", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("OnlyLowStock", "Solo Alertas de Reorden", "boolean", DefaultValue: "false")
        }
        },
        storedProcedure: "stp_InventarioUniformesPatio_SelectBrowser_v1"
        );
    }
}
