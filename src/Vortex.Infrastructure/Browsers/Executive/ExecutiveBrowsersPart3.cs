using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-herramientas-activos",
        Title = "Catálogo General de Herramientas, Telefonía y Dispositivos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ItemCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre de Herramienta / Equipo", "string", null, true, "left"),
        new BrowserColumnDto("CategoryName", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("SerialNumber", "No. Serie / IMEI", "string", null, true, "center"),
        new BrowserColumnDto("CommercialValue", "Valor Comercial", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ReplacementCost", "Costo Reposición", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CurrentCondition", "Estado Físico", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Disponibilidad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda (Código, Nombre, Serie)", "text"),
        new BrowserFilterDto("categoryId", "Categoría", "select", DefaultValue: "TODAS"),
        new BrowserFilterDto("status", "Estatus Disponibilidad", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_EquipoHerramientas_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "clonar-pedido",
        Title = "Bitácora y Herramienta de Clonación Recurrente de Pedidos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SourceFolio", "Folio Origen", "string", null, true, "center"),
        new BrowserColumnDto("TargetFolio", "Folio Generado", "string", null, true, "center"),
        new BrowserColumnDto("ClonedByUser", "Usuario que Clonó", "string", null, true, "center"),
        new BrowserColumnDto("ClonedAtUtc", "Fecha Clonación", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("TargetScheduledLoadingDateUtc", "Nueva Fecha Carga", "datetime", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("Notes", "Observaciones", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio Origen / Destino / Usuario", "text")
        }
        },
        storedProcedure: "stp_clonarpedidos_V2"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autoriza-cambios-liquidaciones",
        Title = "Auditoría de Modificaciones y Cambios en Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("DriverFullName", "Operador", "string", null, true),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("RevokedByUser", "Modificado Por", "string", null, true),
        new BrowserColumnDto("RevocationReason", "Justificación Cambio", "string", null, true)
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar", "text")
        }
        },
        storedProcedure: "stp_AutorizaCambiosLiquidaciones_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "demoras-estadias-monitor",
        Title = "Monitor de Demoras y Cálculo de Estadías Excedentes",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TariffCode", "Código Tarifa", "string", null, true, "center"),
        new BrowserColumnDto("ConceptDescription", "Concepto Demora", "string", null, true, "left"),
        new BrowserColumnDto("VehicleClassification", "Clasificación Vehicular", "string", null, true, "left"),
        new BrowserColumnDto("FreeHoursAllowed", "Horas Libres", "number", "{0:N1}", true, "right"),
        new BrowserColumnDto("RatePerHourAfterFreeTime", "Tarifa / Hora Excedente", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("TariffCode", "Código", "text"),
        new BrowserFilterDto("ConceptDescription", "Concepto", "text"),
        new BrowserFilterDto("VehicleClassification", "Tipo Vehículo", "text")
        ]
        },
        storedProcedure: "stp_CatalogoDemoras_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "autorizar-cambios-liquidaciones",
        Title = "Bandeja de Autorización y Reapertura de Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("SettlementFolio", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("ReasonForChange", "Motivo de Reapertura", "string", null, true, "left"),
        new BrowserColumnDto("PreviousNetPayable", "Neto Anterior", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NewNetPayable", "Neto Propuesto", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RequestedByUsername", "Solicitante", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedByDirectorName", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedAtUtc", "Fecha Autorización", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("IsApproved", "Aprobado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("isApproved", "Aprobado", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_AutorizarCambiosLiquidaciones_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "mesa-control-pod-monitor",
        Title = "Mesa de Control de Evidencias de Entrega (POD) y Remisiones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio POD", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DeliveryDestinationCity", "Ciudad Entrega", "string", null, true, "left"),
        new BrowserColumnDto("PlannedDeliveryUtc", "Entrega Planificada", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("ActualDeliveryUtc", "Entrega Real", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("Status", "Estatus POD", "string", null, true, "center"),
        new BrowserColumnDto("HasDiscrepancy", "Discrepancia", "boolean", null, true, "center"),
        new BrowserColumnDto("IsLiberatedForBilling", "Liberado Facturación", "boolean", null, true, "center"),
        new BrowserColumnDto("LiberatedByUsername", "Liberado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("status", "Estatus POD", "select", DefaultValue: "TODOS"),
        new BrowserFilterDto("isLiberated", "Liberado Facturación", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_MesaControlPod_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "evidencias-rechazadas-calidad",
        Title = "Evidencias Rechazadas por Ilegibilidad o Incompletas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PodFolio", "Folio POD", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("FileName", "Archivo", "string", null, true, "left"),
        new BrowserColumnDto("AuditStatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("AuditNotes", "Motivo de Rechazo", "string", null, true, "left"),
        new BrowserColumnDto("AuditedByUsername", "Auditado Por", "string", null, true, "left"),
        new BrowserColumnDto("AuditedAtUtc", "Fecha Auditoría", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text")
        }
        },
        storedProcedure: "stp_EvidenciasRechazadasCalidad_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "lotes-renovado-recauchutado",
        Title = "Control de Lotes de Cascos y Certificaciones en Plantas de Renovado",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("TireCode", "Código Casco", "string", null, true, "center"),
        new BrowserColumnDto("RetreadCycleNumber", "No. Renovado", "number", null, true, "center"),
        new BrowserColumnDto("RetreadPlantName", "Planta Renovado", "string", null, true, "left"),
        new BrowserColumnDto("AppliedTreadPattern", "Diseño Banda", "string", null, true, "center"),
        new BrowserColumnDto("AppliedTreadDepthMm", "Profundidad (mm)", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("RetreadUnitCost", "Costo ($)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CasingAcceptanceVerdict", "Dictamen Casco", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Lote", "string", null, true, "center"),
        new BrowserColumnDto("SentDateUtc", "Fecha Envío", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("PlantWarrantyCertificate", "Garantía", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Lote, Casco o Planta", "text"),
        new BrowserFilterDto("status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_TireRetreadBatches_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-ligar-vines-madrina",
        Title = "Mesa de Asignación y Amarre de VINs en Madrinas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Vin", "Número de Serie (VIN)", "string", null, true, "center"),
        new BrowserColumnDto("OemManufacturer", "Armadora OEM", "string", null, true, "left"),
        new BrowserColumnDto("VehicleModel", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("ColorDescription", "Color", "string", null, true, "left"),
        new BrowserColumnDto("DestinationDealershipName", "Agencia Destino", "string", null, true, "left"),
        new BrowserColumnDto("CarrierEconomicNumber", "Madrina Asignada", "string", null, true, "center"),
        new BrowserColumnDto("StowagePosition", "Posición Estiba (1-10)", "number", "#0", true, "center"),
        new BrowserColumnDto("DeckLevel", "Nivel Piso", "string", null, true, "center"),
        new BrowserColumnDto("CurrentStatus", "Estatus VIN", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtroVin", "Buscar por VIN o Modelo", "text"),
        new BrowserFilterDto("madrina", "Madrina", "text"),
        new BrowserFilterDto("cliente", "Armadora / Cliente", "text")
        }
        },
        storedProcedure: "stp_LigarVinesBitacora_Select_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-vines-cambiar-direccion",
        Title = "Mesa de Reasignación de Distribuidor y Dirección de Entrega de VINs",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Vin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("VehicleModel", "Modelo", "string", null, true, "left"),
        new BrowserColumnDto("DestinationDealershipCode", "Clave Distribuidor", "string", null, true, "center"),
        new BrowserColumnDto("DestinationDealershipName", "Nombre Concesionario", "string", null, true, "left"),
        new BrowserColumnDto("DestinationCity", "Ciudad", "string", null, true, "left"),
        new BrowserColumnDto("DestinationState", "Estado", "string", null, true, "left"),
        new BrowserColumnDto("CarrierEconomicNumber", "Madrina en Tránsito", "string", null, true, "center"),
        new BrowserColumnDto("CurrentStatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por VIN o Distribuidor", "text"),
        new BrowserFilterDto("distribuidorId", "ID Distribuidor", "text")
        }
        },
        storedProcedure: "stp_VinesCambiarDireccion_Select_v1"
        );
    }
}
