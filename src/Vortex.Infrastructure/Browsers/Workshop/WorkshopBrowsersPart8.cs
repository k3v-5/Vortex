using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Workshop;

public static class WorkshopBrowsersPart8
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-monitoreo-servicios-patio",
        Title = "Monitoreo Operativo en Tiempo Real de Servicios de Patio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ServiceCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("ServiceName", "Servicio Operativo", "string", null, true),
        new BrowserColumnDto("TargetVehicleEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitPrice", "Tarifa Base", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalCost", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PerformedByOperatorName", "Ejecutado Por", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("Notes", "Notas", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Servicio", "text"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_MonitoreoServicioPatios_R20260817"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-pronostico-preventivo-calendario",
        Title = "Pronóstico y Calendario de Mantenimiento Preventivo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VehicleId", "ID Unidad", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("PlanTitle", "Rutina Asignada", "string", null, true),
        new BrowserColumnDto("NextServiceTargetDateUtc", "Fecha Meta", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RemainingDays", "Días Restantes", "number", "#,##0", true, "right"),
        new BrowserColumnDto("RemainingKilometers", "Km Restantes", "number", "#,##0", true, "right"),
        new BrowserColumnDto("AlertStatus", "Semáforo", "badge", null, true, "center"),
        new BrowserColumnDto("IsServiceScheduled", "Cita Agendada", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Plan", "text"),
        new BrowserFilterDto("AlertStatus", "Semáforo", "select")
        }
        },
        storedProcedure: "stp_PronosticoMonitoreoPreventivo_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-configuracion-plantilla-orden-mtto",
        Title = "Configuración de Plantillas PDF y Formatos de Orden de Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TemplateCode", "Código Plantilla", "string", null, true, "center"),
        new BrowserColumnDto("TemplateTitle", "Título Formato", "string", null, true),
        new BrowserColumnDto("TargetFacility", "Taller / Base", "string", null, true),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Título", "text")
        }
        },
        storedProcedure: "stp_e_ShowPlantillaEmpresa_relOrigen_Select_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ordenes-mtto-pendiente-facturar",
        Title = "Bandeja de Órdenes de Mantenimiento Pendientes de Facturar",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("WorkOrderFolio", "Folio OT", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente / Tercero", "string", null, true),
        new BrowserColumnDto("QuotedLaborHours", "Horas Mano Obra", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LaborSubtotal", "Subtotal Mano Obra", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PartsSubtotal", "Subtotal Refacciones", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total Facturable", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BillingStatus", "Estatus Facturación", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Unidad o Cliente", "text"),
        new BrowserFilterDto("BillingStatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_OrdenesMttoPendienteFacturar_Listar"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-ordenes-mtto-pendiente-facturar-v2",
        Title = "Consola de Facturación de Servicios de Taller a Terceros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("WorkOrderFolio", "Folio OT", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("ClientTaxId", "RFC Cliente", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Razón Social", "string", null, true),
        new BrowserColumnDto("SubtotalAmount", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TaxIvaAmount", "IVA 16%", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TotalAmount", "Total", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SatFiscalUuid", "UUID SAT", "string", null, true, "center"),
        new BrowserColumnDto("BillingStatus", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, RFC o Cliente", "text"),
        new BrowserFilterDto("BillingStatus", "Estatus", "select")
        }
        },
        storedProcedure: "Stp_Get_OrdenesMttoPendienteFacturarList"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-mtto-detallado",
        Title = "Reporte Detallado de Órdenes de Mantenimiento y Mano de Obra",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("WorkOrderFolio", "Folio OT", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Económico", "string", null, true, "center"),
        new BrowserColumnDto("WorkshopFacilityName", "Taller", "string", null, true),
        new BrowserColumnDto("AssignedLeadMechanic", "Mecánico Líder", "string", null, true),
        new BrowserColumnDto("ScheduledStartUtc", "Inicio", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ScheduledEndUtc", "Fin", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("AppointmentStatus", "Estatus", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Económico", "text"),
        new BrowserFilterDto("AppointmentStatus", "Estatus", "select")
        }
        },
        storedProcedure: "mtto_Orden"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-mtto-por-dia",
        Title = "Reporte Diario de Ingresos y Servicios en Taller",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Date", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("WorkshopFacilityName", "Taller", "string", null, true),
        new BrowserColumnDto("VehiclesEnteredCount", "Unidades Ingresadas", "number", "#,##0", true, "right"),
        new BrowserColumnDto("ServicesCompletedCount", "Servicios Terminados", "number", "#,##0", true, "right"),
        new BrowserColumnDto("TotalLaborHours", "Horas Mano Obra", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalPartsCost", "Costo Refacciones", "currency", "$#,##0.00", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Taller", "text")
        }
        },
        storedProcedure: "Mtto_Pordia"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-detalle-refacciones-asociadas",
        Title = "Catálogo y Consumo de Refacciones Asociadas a Órdenes de Servicio",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("PartNumber", "No. Parte", "string", null, true, "center"),
        new BrowserColumnDto("PartDescription", "Descripción Refacción", "string", null, true),
        new BrowserColumnDto("Brand", "Marca OEM", "string", null, true),
        new BrowserColumnDto("Quantity", "Cantidad", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("UnitCost", "Costo Unitario", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("UnitPriceCharged", "Precio Cobrado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("LineSubtotal", "Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("WarehouseLocationCode", "Ubicación Almacén", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Parte, Descripción o Marca", "text")
        }
        },
        storedProcedure: "stp_PortalOperarios_BuscarRefaccionesAsociadas"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-incidencias-aviso-previo",
        Title = "Bitácora de Avisos Previos de Falla e Incidencias en Ruta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("NoticeFolio", "Folio Aviso", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true),
        new BrowserColumnDto("Severity", "Severidad", "badge", null, true, "center"),
        new BrowserColumnDto("DiagnosticTroubleCodes", "Códigos DTC / J1939", "string", null, true, "center"),
        new BrowserColumnDto("ReportedLocationDesc", "Ubicación / Tramo", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "badge", null, true, "center"),
        new BrowserColumnDto("RequiresRoadRescue", "Auxilio Vial", "boolean", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Reporte", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Unidad u Operador", "text"),
        new BrowserFilterDto("Severity", "Severidad", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_Incidencias_ReporteSelect_AvisoPrevio"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-contactos-beneficiario",
        Title = "Directorio de Contactos Ejecutivos y Apoderados de Beneficiario",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BeneficiaryName", "Beneficiario", "string"),
        new("FullName", "Nombre Contacto", "string"),
        new("JobTitle", "Puesto", "string"),
        new("Email", "Correo Electrónico", "string"),
        new("Phone", "Teléfono", "string"),
        new("Department", "Departamento", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Department", "Departamento", "select")
        }
        },
        storedProcedure: "stp_BeneficiarioContactos_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-general-historico-entradas-almacen",
        Title = "Histórico General de Entradas de Almacén y Recepción de Refacciones",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioMovimiento", "Folio Entrada", "string"),
        new("AlmacenCodigo", "Almacén", "string"),
        new("NumeroParte", "No. Parte", "string"),
        new("Descripcion", "Descripción", "string"),
        new("Cantidad", "Cantidad", "number"),
        new("CostoUnitario", "Costo Unitario", "currency"),
        new("TotalImporte", "Importe Total", "currency"),
        new("ReferenciaFolio", "Documento Ref.", "string"),
        new("FechaMovimiento", "Fecha Entrada", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioMovimiento", "Folio Entrada", "text"),
        new BrowserFilterDto("NumeroParte", "No. Parte", "text")
        }
        },
        storedProcedure: "stp_GeneralHistoricoEntradasAlmacen_Select_v1"
        );
    }
}
