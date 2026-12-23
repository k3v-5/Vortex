using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart14
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "conciliacion-supervisor-flota-grid",
        Title = "Conciliación de Gastos y Viáticos de Supervisión de Flota",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("MovementFolio", "Folio Conciliación", "string"),
        new("ValueDate", "Fecha", "date"),
        new("Amount", "Monto ($)", "number"),
        new("ReferenceNumber", "Referencia", "string"),
        new("LinkedTripLogisticsId", "ID Viaje Logístico", "number"),
        new("Description", "Detalle de Supervisión", "string")
        }
        },
        storedProcedure: "stp_ConciliacionSupervisorTractores_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "historial-medico-operadores-grid",
        Title = "Expedientes Clínicos y Evaluaciones de Salud Ocupacional",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("WorkerEmployeeNumber", "No. Empleado", "string"),
        new("WorkerFullName", "Nombre del Colaborador", "string"),
        new("WorkerJobRole", "Puesto / Rol", "string"),
        new("EvaluationDate", "Fecha Evaluación", "date"),
        new("AptitudeStatus", "Aptitud Psicofísica", "string"),
        new("ToxicologyResult", "Antidoping", "string"),
        new("BodyMassIndex", "IMC", "number"),
        new("GlucoseMgDl", "Glucosa (mg/dL)", "number"),
        new("ResponsibleDoctor", "Médico Examinador", "string"),
        new("NextEvaluationDueDate", "Próxima Cita", "date")
        }
        },
        storedProcedure: "stp_HistorialMedico_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "localidades-pedido-calidad-grid",
        Title = "Geocercas y Puntos de Entrega Homologados con Calidad",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LocationCode", "Código Localidad", "string"),
        new("LocationName", "Nombre Localidad", "string"),
        new("FullAddress", "Dirección Georreferenciada", "string"),
        new("Latitude", "Latitud", "number"),
        new("Longitude", "Longitud", "number"),
        new("GeofenceRadiusMeters", "Radio Geocerca (m)", "number"),
        new("RequiresUnloadingInspectionProtocol", "Inspección Descarga", "boolean"),
        new("MaxAllowedWaitMinutes", "Espera Máx (min)", "number")
        }
        },
        storedProcedure: "stp_LocalidadesPedido_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "ordenes-mantenimiento-taller-grid",
        Title = "Órdenes de Trabajo y Mantenimiento Mecánico de Flota",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("WorkOrderNumber", "Folio Orden", "string"),
        new("UnitCode", "Unidad / Tracto", "string"),
        new("TrailerCode", "Remolque", "string"),
        new("WorkOrderType", "Tipo Servicio", "string"),
        new("Priority", "Prioridad", "string"),
        new("Status", "Estatus", "string"),
        new("OdometerReading", "Odómetro (KM)", "number"),
        new("TotalLaborCost", "Mano Obra ($)", "currency"),
        new("TotalPartsCost", "Refacciones ($)", "currency"),
        new("TotalCost", "Costo Total ($)", "currency"),
        new("EntryDateUtc", "Fecha Ingreso", "date")
        }
        },
        storedProcedure: "stp_OrdenesMantenimientoTaller_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "kits-mantenimiento-preventivo-grid",
        Title = "Kits y Paquetes de Refacciones para Servicios Preventivos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Kit", "number"),
        new("KitCode", "Clave Kit", "string"),
        new("KitName", "Nombre Kit Preventivo", "string"),
        new("MaintenanceServiceType", "Tipo de Servicio", "string"),
        new("EstimatedLaborHours", "Horas Estimadas", "number"),
        new("StandardKitCost", "Costo Estándar ($)", "currency"),
        new("IncludedItemsSummary", "Refacciones Incluidas", "string"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_KitsMantenimientoPreventivo_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "centros-costo-grid",
        Title = "Catálogo Corporativo de Centros de Costos y Unidades de Negocio",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Centro", "number"),
        new("Code", "Clave", "string"),
        new("Name", "Nombre Centro de Costos", "string"),
        new("Description", "Descripción", "string"),
        new("BusinessUnitName", "Unidad de Negocio", "string"),
        new("CostType", "Tipo de Costo", "string"),
        new("Address", "Ubicación / Sucursal", "string"),
        new("Status", "Estatus", "string"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_CentrosCosto_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "seguimiento-viajes-en-ruta-grid",
        Title = "Bitácora y Eventos de Seguimiento de Viajes en Ruta",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Registro", "number"),
        new("TripFolio", "Folio Viaje", "string"),
        new("UnitCode", "Tractocamión", "string"),
        new("OperatorName", "Operador", "string"),
        new("CheckpointName", "Punto / Checkpoint", "string"),
        new("EventType", "Evento", "string"),
        new("EventTimestampUtc", "Fecha Evento", "date"),
        new("OdometerKm", "Odómetro (KM)", "number"),
        new("SpeedKmh", "Velocidad (KM/H)", "number"),
        new("FuelLevelPercent", "Combustible (%)", "number"),
        new("SeverityLevel", "Severidad", "string"),
        new("Comments", "Observaciones", "string")
        }
        },
        storedProcedure: "stp_seguimiento_Asignacion_Completa_v11"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-viajes-integral-grid",
        Title = "Navegador y Reporte Integral de Viajes de Flota",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Viaje", "number"),
        new("TripFolio", "Folio", "string"),
        new("WaybillFolio", "Carta Porte", "string"),
        new("CustomerName", "Cliente", "string"),
        new("UnitCode", "Unidad", "string"),
        new("OperatorName", "Operador", "string"),
        new("RouteName", "Ruta", "string"),
        new("TripStatus", "Estatus", "string"),
        new("TotalKm", "KM Totales", "number"),
        new("RevenueAmount", "Ingreso Flete", "number"),
        new("Currency", "Moneda", "string")
        }
        },
        storedProcedure: "stp_Generico_ReporteViajes_01"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "configuracion-reembarques-grid",
        Title = "Configuración y Transferencias de Reembarque entre Unidades",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Reembarque", "number"),
        new("Folio", "Folio Reembarque", "string"),
        new("OriginalTripFolio", "Viaje Origen", "string"),
        new("NewTripFolio", "Viaje Destino", "string"),
        new("OriginUnitCode", "Unidad Emisora", "string"),
        new("TargetUnitCode", "Unidad Receptora", "string"),
        new("TransferTerminal", "Terminal / Patio", "string"),
        new("TransferReason", "Motivo Transbordo", "string"),
        new("AuthorizedBy", "Autorizado Por", "string"),
        new("ScheduledTransferUtc", "Fecha Programada", "date"),
        new("Status", "Estatus", "string")
        }
        },
        storedProcedure: "stp_ReglasReembarque_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "telemetria-activos-moviles-grid",
        Title = "Monitor Telemático de Rastreo de Activos Móviles",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("UnitCode", "Unidad / Activo", "string", null, true, "center"),
        new BrowserColumnDto("UnitType", "Tipo Activo", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "right"),
        new BrowserColumnDto("SpeedKmh", "Velocidad (KM/H)", "number", null, true, "right"),
        new BrowserColumnDto("OdometerKm", "Odómetro (KM)", "number", null, true, "right"),
        new BrowserColumnDto("LastPositionUtc", "Último Reporte", "date", null, true, "center"),
        new BrowserColumnDto("BatteryPercent", "Batería %", "number", null, true, "center"),
        new BrowserColumnDto("IgnitionStatus", "Ignición", "string", null, true, "center"),
        new BrowserColumnDto("OperationalBase", "Base Asignada", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Unidad, Tipo o Base", "text")
        }
        },
        storedProcedure: "Stp_SeleccionaPosicion1_TTK"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "asignaciones-vin-garantia-grid",
        Title = "Trazabilidad de Cobertura de Garantía por VIN y Unidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VehicleVin", "VIN / Número Serie", "string", null, true, "center"),
        new BrowserColumnDto("UnitNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("PolicyFolio", "Póliza", "string", null, true, "center"),
        new BrowserColumnDto("OemManufacturer", "Fabricante OEM", "string", null, true, "left"),
        new BrowserColumnDto("DeliveryDateUtc", "Fecha Entrega", "date", null, true, "center"),
        new BrowserColumnDto("InitialKilometers", "Km Inicial", "number", null, true, "right"),
        new BrowserColumnDto("WarrantyStatus", "Estatus Garantía", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "VIN, Unidad o Póliza", "text")
        }
        },
        storedProcedure: "stp_GarantiaUnidades_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "fabricantes-oem-grid",
        Title = "Catálogo Maestro de Fabricantes OEM de Flota y Componentes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre / Razón Social", "string", null, true, "left"),
        new BrowserColumnDto("CountryOfOrigin", "País Origen", "string", null, true, "center"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("TaxId", "RFC / Tax ID", "string", null, true, "center"),
        new BrowserColumnDto("ContactEmail", "Email Soporte", "string", null, true, "left"),
        new BrowserColumnDto("SupportPhone", "Teléfono Soporte", "string", null, true, "center"),
        new BrowserColumnDto("RequiresCertifiedTechnicians", "Técnicos Certificados", "boolean", null, true, "center"),
        new BrowserColumnDto("HasDirectWarrantyChannel", "Canal Garantía Directo", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o RFC", "text")
        }
        },
        storedProcedure: "stp_Fabricantes_List_v1"
        );
    }
}
