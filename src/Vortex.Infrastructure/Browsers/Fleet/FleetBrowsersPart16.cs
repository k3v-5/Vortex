using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart16
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "corporate-expense-cards-grid",
        Title = "Tarjetas Corporativas Operativas y Operadores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CardNumberMasked", "Número Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("BankOrVendorName", "Banco / Emisor", "string", null, true, "left"),
        new BrowserColumnDto("CardType", "Tipo Tarjeta", "string", null, true, "center"),
        new BrowserColumnDto("CreditLimitMxn", "Límite Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentBalanceMxn", "Saldo Utilizado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedEmployeeName", "Operador / Empleado Asignado", "string", null, true, "left"),
        new BrowserColumnDto("ExpirationDateUtc", "Vencimiento", "date", "yyyy-MM", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Tarjeta, Banco o Empleado", "text"),
        new BrowserFilterDto("cardType", "Tipo Tarjeta", "text")
        }
        },
        storedProcedure: "stp_CorporateExpenseCards_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "checklists-documentacion-requisicion",
        Title = "Checklists Documentales de Requisición y Evidencias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SectionCode", "Sección", "string", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código Requisito", "string", null, true, "center"),
        new BrowserColumnDto("ItemDescription", "Descripción Documento", "string", null, true, "left"),
        new BrowserColumnDto("DocumentType", "Tipo Documento", "string", null, true, "center"),
        new BrowserColumnDto("IsMandatory", "Obligatorio", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresFileAttachment", "Requiere Adjunto", "boolean", null, true, "center"),
        new BrowserColumnDto("ExpiryValidationRequired", "Valida Vigencia", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Requisito", "text"),
        new BrowserFilterDto("documentType", "Tipo Documento", "text")
        }
        },
        storedProcedure: "stp_PersonnelChecklistItems_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "unidades-no-liberadas-grid",
        Title = "Unidades Pendientes de Liberar por el Cliente",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DestinationFacility", "Patio / Instalación", "string", null, true, "left"),
        new BrowserColumnDto("ArrivalAtFacilityUtc", "Llegada al Patio", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("HoursOnSite", "Horas en Sitio", "number", "0.0", true, "right"),
        new BrowserColumnDto("MaxAllowedFreeHours", "Horas Libres", "number", "0.0", true, "right"),
        new BrowserColumnDto("HasDemurrageCharge", "Genera Estadía", "boolean", null, true, "center"),
        new BrowserColumnDto("DemurrageAmountEstimated", "Estadía Estimada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReleaseStatus", "Estatus Retención", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Cliente", "text"),
        new BrowserFilterDto("status", "Estatus Retención", "text")
        }
        },
        storedProcedure: "Stp_Reporte_Unidades_Pendientes_Liberar"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "unidades-por-base-grid",
        Title = "Distribución y Reasignación de Unidades por Base Operativa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Plates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("BaseName", "Base Operativa", "string", null, true, "left"),
        new BrowserColumnDto("UnitType", "Tipo de Unidad", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "center"),
        new BrowserColumnDto("OperationalStatus", "Estatus Operativo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico, Placas o Base", "text")
        }
        },
        storedProcedure: "stp_UnidadesPorBase_Listar"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "trazabilidad-unidades-grid",
        Title = "Historial de Movimientos y Trazabilidad de Unidades",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("MovementDateUtc", "Fecha Movimiento", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("MovementType", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("OriginLocation", "Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationLocation", "Destino", "string", null, true, "left"),
        new BrowserColumnDto("StatusDescription", "Detalle / Estatus", "string", null, true, "left"),
        new BrowserColumnDto("RegisteredBy", "Registrado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "No. Económico o Movimiento", "text")
        }
        },
        storedProcedure: "stp_HistorialMovimientos_Unidades"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "historico-bajas-unidades-grid",
        Title = "Reporte Histórico de Bajas y Arrendamiento de Unidades",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("SerialNumber", "Número de Serie", "string", null, true, "center"),
        new BrowserColumnDto("UnitType", "Tipo Vehículo", "string", null, true, "center"),
        new BrowserColumnDto("DeactivationDate", "Fecha de Baja", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("DeactivationReason", "Motivo de Baja", "string", null, true, "left"),
        new BrowserColumnDto("LeaseContractNumber", "Contrato Arrendamiento", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "No. Económico o Serie", "text")
        }
        },
        storedProcedure: "stp_historicos_BajasUnidades2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "asignaciones-llantas-grid",
        Title = "Asignación y Montaje de Neumáticos en Flota",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireEconomicNumber", "No. Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad Vehicular", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición Eje", "string", null, true, "center"),
        new BrowserColumnDto("AxleNumber", "No. Eje", "number", "0", true, "center"),
        new BrowserColumnDto("IsDualPosition", "Posición Dual", "boolean", null, true, "center"),
        new BrowserColumnDto("DualMateEconomicNumber", "Llanta Gemela", "string", null, true, "center"),
        new BrowserColumnDto("MountDateUtc", "Fecha Montaje", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("MountOdometerKm", "Odómetro Montaje (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("MountTreadDepthMm", "Profundidad (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("IsCurrentlyMounted", "Montada Activa", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Llanta o Unidad", "text")
        }
        },
        storedProcedure: "stp_ReporteLlantasAsignadas_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "inspecciones-llantas-grid",
        Title = "Historial Técnico de Inspecciones de Llantas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TireEconomicNumber", "No. Llanta", "string", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PositionCode", "Posición", "string", null, true, "center"),
        new BrowserColumnDto("InspectionDateUtc", "Fecha", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PressurePsi", "Presión (PSI)", "number", "0.0", true, "right"),
        new BrowserColumnDto("AverageDepthMm", "Prof. Promedio (mm)", "number", "0.0", true, "right"),
        new BrowserColumnDto("WearStatus", "Semáforo", "string", null, true, "center"),
        new BrowserColumnDto("HasDamage", "Presenta Daño", "boolean", null, true, "center"),
        new BrowserColumnDto("InspectorName", "Inspector", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Llanta o Inspector", "text")
        }
        },
        storedProcedure: "stp_ReporteLlantasInspeccion_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "posicion-activos-v2-grid",
        Title = "Telemetría Satelital Avanzada con Geocercas y Sensores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleUnitEconomic", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("SpeedKmh", "Velocidad", "number", "0.0", true, "right"),
        new BrowserColumnDto("BatteryPercent", "Batería %", "number", "0%", true, "center"),
        new BrowserColumnDto("IgnitionOn", "Motor Encendido", "boolean", null, true, "center"),
        new BrowserColumnDto("GeocodedAddress", "Dirección Geocodificada", "string", null, true, "left"),
        new BrowserColumnDto("TelematicsProvider", "Proveedor GPS", "string", null, true, "center"),
        new BrowserColumnDto("TimestampUtc", "Fecha/Hora GPS", "datetime", "yyyy-MM-dd HH:mm:ss", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Dirección", "text")
        }
        },
        storedProcedure: "stp_PosicionesSatelite_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rastreo-activos-grid",
        Title = "Historial de Rastreo Satelital AVL y Asignaciones Activas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("VehicleUnitEconomic", "Tractocamión", "string", null, true, "center"),
        new BrowserColumnDto("ShipmentFolio", "Folio Viaje", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "string", null, true, "center"),
        new BrowserColumnDto("Longitude", "Longitud", "string", null, true, "center"),
        new BrowserColumnDto("SpeedKmh", "Velocidad", "number", "0", true, "right"),
        new BrowserColumnDto("NearestLocationName", "Población Cercana", "string", null, true, "left"),
        new BrowserColumnDto("TelematicsProvider", "Dispositivo", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad o Folio", "text")
        }
        },
        storedProcedure: "stp_Bitacoras_UltimaPosicionTranstekAVL"
        );
    }
}
