using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-convenios-grid",
        Title = "Reporte Maestro y Padrón de Convenios Comerciales de Venta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("AgreementName", "Nombre Convenio", "string", null, true, "left"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("AgreementType", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Moneda", "string", null, true, "center"),
        new BrowserColumnDto("PaymentCreditTermsDays", "Plazo Crédito", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedBy", "Aprobado Por", "string", null, true, "center"),
        new BrowserColumnDto("ApprovedAtUtc", "Fecha Aprobación", "date", "{0:yyyy-MM-dd}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Nombre o Cliente", "text"),
        new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_ReporteConvenios_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "listado-modulos-grid",
        Title = "Catálogo Maestro y Árbol de Módulos del Sistema ERP",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("MODULO_PPAL", "Módulo Principal", "string", null, true, "left"),
        new BrowserColumnDto("SUBMODULO", "Submódulo", "string", null, true, "left"),
        new BrowserColumnDto("PantallaOpcion", "Opción de Pantalla", "string", null, true, "left"),
        new BrowserColumnDto("sReferencia", "Referencia ASPX", "string", null, true, "left"),
        new BrowserColumnDto("IMPLEM", "Estatus Implementación", "string", null, true, "center"),
        new BrowserColumnDto("rutaOpcion", "Ruta Jerárquica Completa", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("ModuloPPAL", "Módulo Principal", "text"),
        new BrowserFilterDto("SubModulo", "Submódulo", "text"),
        new BrowserFilterDto("Opcion", "Opción o Pantalla", "text"),
        new BrowserFilterDto("NombreModulo", "Referencia ASPX", "text")
        }
        },
        storedProcedure: "stp_Listado_Modulos_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "log-paginas-visitadas-grid",
        Title = "Auditoría Forense de Navegación y Páginas Visitadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Opcion Menu", "Opción de Menú / Pantalla", "string", null, true, "left"),
        new BrowserColumnDto("visitas", "Total de Visitas Registradas", "number", "{0:N0}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("fechaini", "Fecha Inicio", "date"),
        new BrowserFilterDto("fechafin", "Fecha Fin", "date"),
        new BrowserFilterDto("Pagina", "Buscar por Pantalla", "text")
        }
        },
        storedProcedure: "stp_ReporteLog_paginasVisitadasRangoFechas"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "configuracion-empresa-grid",
        Title = "Configuración y Parámetros Operativos por Empresa",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ParameterKey", "Clave Parámetro", "string", null, true, "left"),
        new BrowserColumnDto("ParameterValue", "Valor Configurado", "string", null, true, "left"),
        new BrowserColumnDto("ValueType", "Tipo de Dato", "string", null, true, "center"),
        new BrowserColumnDto("ParameterCategory", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("Description", "Descripción Funcional", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Parámetro", "text"),
        new BrowserFilterDto("Categoria", "Categoría", "text")
        }
        },
        storedProcedure: "stp_GetValidacionesConfiguracionEmpresa_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "parametrizacion-compatibilidad-grid",
        Title = "Matriz de Compatibilidad y Banderas de Sistema",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FlagKey", "Clave Compatibilidad", "string", null, true, "left"),
        new BrowserColumnDto("FlagName", "Nombre de Característica", "string", null, true, "left"),
        new BrowserColumnDto("IsEnabled", "Habilitado", "boolean", null, true, "center"),
        new BrowserColumnDto("Scope", "Alcance", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar Bandera", "text")
        }
        },
        storedProcedure: "stp_ParametrizacionCompatibilidad_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recolecciones-pedido-grid",
        Title = "Bandeja y Bitácora de Órdenes de Recolección de Residuos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CollectionFolio", "Folio Recolección", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("ScheduledDate", "Fecha Programada", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("CollectionAddress", "Dirección / Ubicación", "string", null, true, "left"),
        new BrowserColumnDto("RouteOrder", "Orden Ruta", "number", null, true, "center"),
        new BrowserColumnDto("EstimatedWeightKg", "Peso Estimado (kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("AgreedAmount", "Tarifa Acordada", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("AssignedVehiclePlates", "Vehículo Asignado", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Dirección", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_RecoleccionesPedido_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tareas-maquinaria-grid",
        Title = "Bitácora Diaria de Tareas de Maquinaria y Horómetros",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TaskCode", "Código Tarea", "string", null, true, "center"),
        new BrowserColumnDto("TaskDescription", "Descripción del Trabajo", "string", null, true, "left"),
        new BrowserColumnDto("WorkDate", "Fecha Trabajo", "datetime", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("InitialHourMeter", "Horómetro Inicial", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("FinalHourMeter", "Horómetro Final", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalHoursWorked", "Horas Operadas", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("HourlyRate", "Cuota / Hora", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SubtotalAmount", "Importe Subtotal", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("OperatorName", "Operador", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Tarea u Operador", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_TareaMaquinaria_Grid"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "master-pick-ferri-grid",
        Title = "Control y Reservaciones de Cruces en Transbordador y Ferri",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("CrossingFolio", "Folio Cruce", "string", null, true, "center"),
        new BrowserColumnDto("FerryShippingLine", "Naviera / Línea", "string", null, true, "left"),
        new BrowserColumnDto("RoutePath", "Ruta Marítima", "string", null, true, "left"),
        new BrowserColumnDto("VesselName", "Embarcación", "string", null, true, "left"),
        new BrowserColumnDto("DepartureScheduledUtc", "Salida Programada", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("TractorPlates", "Placas Tractor", "string", null, true, "center"),
        new BrowserColumnDto("TrailerPlates", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("CrossingFareAmount", "Tarifa de Cruce", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("BookingConfirmationCode", "Código Reservación", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Naviera o Placas", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_MasterPickFerri_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-remesas-grid",
        Title = "Auditoría de Remesas Financieras y Valores Entre Terminales",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("RemittanceFolio", "Folio Remesa", "string", null, true, "center"),
        new BrowserColumnDto("OriginTerminalName", "Terminal Origen", "string", null, true, "left"),
        new BrowserColumnDto("DestinationTerminalName", "Terminal Destino", "string", null, true, "left"),
        new BrowserColumnDto("TotalAmountMxn", "Monto Enviado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("CourierTrackingReference", "Guía de Traslado", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedByUserId", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("DispatchedAtUtc", "Fecha Envío", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Origen o Destino", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteRemesa_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "catalogo-danos-grid",
        Title = "Catálogo de Daños, Averías y Descuentos Operativos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("DamageCode", "Código Daño", "string", null, true, "center"),
        new BrowserColumnDto("DamageDescription", "Descripción", "string", null, true, "left"),
        new BrowserColumnDto("SeverityLevel", "Nivel Severidad", "string", null, true, "center"),
        new BrowserColumnDto("StandardRepairCostMxn", "Costo Reparación", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ChargeToOperator", "Cargo a Operador", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Código o Descripción", "text")
        }
        },
        storedProcedure: "stp_DanosCatalogo_List"
        );
    }
}
