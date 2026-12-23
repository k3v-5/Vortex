using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fleet;

public static class FleetBrowsersPart13
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-codigo-unidad",
        Title = "Homologación de Códigos Internos y Claves SAT de Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("InternalCode", "Código Interno", "string"),
        new("UnitEconomicNumber", "No. Económico", "string"),
        new("SatVehicleCode", "Clave SAT", "string"),
        new("Vin", "VIN / Número Serie", "string"),
        new("PlateNumber", "Placas", "string"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Código / Unidad / VIN", "string")
        }
        },
        storedProcedure: "stp_CodigoUnidad_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-unidades-extranjeras",
        Title = "Padrón de Unidades Extranjeras y Transfer Transfronterizo",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("UnitEconomicNumber", "No. Económico", "string"),
        new("Vin", "VIN / Serie", "string"),
        new("UsDotNumber", "US DOT", "string"),
        new("McNumber", "MC Number", "string"),
        new("ForeignPlateState", "Estado Placa", "string"),
        new("ForeignPlateNumber", "No. Placa USA", "string"),
        new("SctCrossBorderPermit", "Permiso SCT Transfer", "string"),
        new("CarrierOwner", "Carrier Propietario", "string"),
        new("CrossBorderStatus", "Estatus Cruce", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Unidad / DOT / VIN", "string"),
        new("estatus", "Estatus Cruce", "string")
        }
        },
        storedProcedure: "stp_UnidadesExtranjeras_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-modifica-unidad-operador",
        Title = "Bitácora y Modificación de Unidad u Operador en Viajes",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripFolio", "Folio Viaje", "string"),
        new("OrderFolio", "Orden Asignación", "string"),
        new("TractorAnterior", "Tractor Anterior", "string"),
        new("TractorNuevo", "Tractor Nuevo", "string"),
        new("OperadorAnterior", "Operador Anterior", "string"),
        new("OperadorNuevo", "Operador Nuevo", "string"),
        new("MotivoCambio", "Motivo de Reasignación", "string"),
        new("FechaCambio", "Fecha / Hora", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Viaje / Unidad / Operador", "string")
        }
        },
        storedProcedure: "stp_ModificaUnidadOperador_Browser_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-historial-bitacoras",
        Title = "Historial Operativo de Eventos y Odómetros de Bitácoras",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("UnitEconomicNumber", "Unidad", "string"),
        new("CurrentLocation", "Última Ubicación", "string"),
        new("OdometerKm", "Odómetro Capturado", "number"),
        new("Status", "Estatus Ruta", "string"),
        new("LastEventUtc", "Fecha Último Reporte", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Unidad", "string"),
        new("status", "Estatus Ruta", "string")
        }
        },
        storedProcedure: "stp_seguimiento_Asignacion_v25"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-historial-bitacoras-logistica",
        Title = "Trazabilidad Logística de Carretera y Tiempos de Carga/Descarga",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioBitacora", "Folio Bitácora", "string"),
        new("UnitEconomicNumber", "Tractor", "string"),
        new("TrailerNumber", "Remolque", "string"),
        new("CurrentLocation", "Punto Carretero", "string"),
        new("DelayMinutes", "Minutos Demora", "number"),
        new("Status", "Estatus Despacho", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Folio / Tractor / Remolque", "string"),
        new("status", "Estatus Despacho", "string")
        }
        },
        storedProcedure: "stp_Seguimiento_Asignacion_Logistica_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-asignacion-amarres-bitacoras",
        Title = "Control y Liquidación de Cuadrillas de Amarre de Carga",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("TripMasterLogId", "Bitácora ID", "number"),
        new("WorkerName", "Amarrador", "string"),
        new("LashingDateUtc", "Fecha Amarre", "date"),
        new("ShiftType", "Turno", "string"),
        new("DaytimeHours", "Horas Diurnas", "number"),
        new("NighttimeHours", "Horas Nocturnas", "number"),
        new("LaborCost", "Costo Mano Obra", "currency"),
        new("Status", "Estatus", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Amarrador / Bitácora", "string"),
        new("shiftType", "Turno", "string")
        }
        },
        storedProcedure: "stp_AsignacionAmarresBitacoras_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-conciliar-arrendamiento-factura",
        Title = "Conciliación de Facturas con Arrendamiento de Equipo y Flota",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FiscalUuid", "UUID Factura", "string"),
        new("SupplierName", "Arrendadora", "string"),
        new("UnitSubtype", "Subtipo Equipo", "string"),
        new("LeaseAmount", "Importe Arrendamiento", "currency"),
        new("InvoiceAmount", "Importe Factura", "currency"),
        new("DifferenceAmount", "Diferencia", "currency"),
        new("Status", "Estatus Conciliación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar UUID / Arrendadora", "string"),
        new("status", "Estatus Conciliación", "string")
        }
        },
        storedProcedure: "stp_ConciliarFactura_Arrendamiento_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-categoria-sueldo-operador",
        Title = "Tabulador de Categorías Salariales y Rendimiento",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CategoryCode", "Código", "string"),
        new("CategoryName", "Nombre Categoría", "string"),
        new("TripType", "Tipo de Viaje", "string"),
        new("BaseDailySalary", "Sueldo Diario ($)", "currency"),
        new("PerformanceBonusPercentage", "Bono Rendimiento (%)", "number"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Categoría / Código", "string"),
        new("tripType", "Tipo de Viaje", "string")
        }
        },
        storedProcedure: "stp_ReglasValidacion_CategoriaSueldoOperador"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "abc-deducciones-por-grupo-oper",
        Title = "Deducciones y Retenciones Especiales para Operadores",
        AllowExport = true,
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DeductionCode", "Concepto", "string"),
        new("TargetGroup", "Grupo", "string"),
        new("RateValue", "Tasa Descuento", "number"),
        new("Periodicity", "Periodicidad", "string"),
        new("IsActive", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new("filtro", "Buscar Concepto", "string")
        }
        },
        storedProcedure: "stp_deducciones_PorGrupo_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-disponibilidad-unidades",
        Title = "Disponibilidad y Ubicación de Remolques y Equipos en Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("TrailerNumber", "Económico Remolque", "string"),
        new("EquipmentType", "Tipo Equipo", "string"),
        new("YardName", "Patio Ubicación", "string"),
        new("SpotName", "Cajón / Bahía", "string"),
        new("DwellHours", "Horas en Patio", "number"),
        new("CargoStatus", "Estatus Carga", "string"),
        new("SealNumber", "Número Sello", "string")
        }
        },
        storedProcedure: "stp_DisponibilidadUnidades_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historial-trazabilidad-unidades",
        Title = "Historial de Trazabilidad y Reubicaciones de Unidades en Patio",
        Columns = new List<BrowserColumnDto>
        {
        new("MovementFolio", "Folio Maniobra", "string"),
        new("UnitIdentifier", "Unidad / Remolque", "string"),
        new("YardName", "Patio", "string"),
        new("SourceSpot", "Origen", "string"),
        new("TargetSpot", "Destino", "string"),
        new("HostlerOperator", "Operador Hostler", "string"),
        new("TimestampUtc", "Fecha Movimiento", "string"),
        new("Observations", "Observaciones", "string")
        }
        },
        storedProcedure: "stp_HistorialTrazabilidadUnidades_List"
        );
    }
}
