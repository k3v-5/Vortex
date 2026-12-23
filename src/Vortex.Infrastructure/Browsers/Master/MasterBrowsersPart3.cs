using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Master;

public static class MasterBrowsersPart3
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenio-venta-browser",
        Title = "Directorio y Navegador de Convenios Comerciales de Venta",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Razón Social Cliente", "string", null, true, "left"),
        new BrowserColumnDto("CustomerRfc", "RFC Cliente", "string", null, true, "center"),
        new BrowserColumnDto("Currency", "Divisa", "string", null, true, "center"),
        new BrowserColumnDto("CreditLimitMxn", "Límite Crédito", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("EffectiveStartDate", "Inicio Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ExpirationDate", "Fin Vigencia", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("HasHazmatCargo", "Hazmat", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o RFC", "text"),
        new BrowserFilterDto("estatus", "Estatus", "select", "estados-convenio")
        }
        },
        storedProcedure: "stp_ConvenioVenta_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "convenios-aliados-browser",
        Title = "Navegador de Acuerdos y Convenios con Aliados B1",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PartnerCarrierFolio", "Folio Aliado", "string", null, true, "center"),
        new BrowserColumnDto("PartnerName", "Nombre de Aliado / Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("PartnerRfc", "RFC Aliado", "string", null, true, "center"),
        new BrowserColumnDto("AgreementType", "Tipo de Convenio", "string", null, true, "center"),
        new BrowserColumnDto("CommissionPercentage", "% Comisión", "number", "0.00", true, "right"),
        new BrowserColumnDto("RetentionPercentage", "% Retención", "number", "0.00", true, "right"),
        new BrowserColumnDto("AllowsAdvancePayment", "Permite Anticipos", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Aliado", "text"),
        new BrowserFilterDto("tipo", "Tipo de Convenio", "text")
        }
        },
        storedProcedure: "stp_ConveniosAliados_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "confirmar-traspasos-autoconsumo-browser",
        Title = "Mesa de Recepción y Confirmación de Traspasos de Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("TransferFolio", "Folio Traspaso", "string", null, true, "center"),
        new BrowserColumnDto("SourceYardLocation", "Patio Origen", "string", null, true, "left"),
        new BrowserColumnDto("TargetYardLocation", "Patio Destino", "string", null, true, "left"),
        new BrowserColumnDto("TransferredLitersSent", "Litros Despachados", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TransferredLitersReceived", "Litros Físicos Medidos", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("LossPercentage", "% Merma Traslado", "number", "0.00%", true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("ConfirmedBy", "Confirmado Por", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Patio", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ConfirmarTraspasosAutoconsumo_Browser_v9"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-autorizar-convenios",
        Title = "Mesa de Autorización y Validación de Convenios de Reestructuración",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FolioConvenio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("Cliente", "Cliente Deudor", "string", null, true, "left"),
        new BrowserColumnDto("FechaConvenio", "Fecha Firma", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("ImporteOriginal", "Adeudo Original (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("QuitaAutorizada", "Quita / Descuento (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ImporteReestructurado", "Adeudo Neto Conveniado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NoPagares", "No. Pagarés", "number", "#0", true, "center"),
        new BrowserColumnDto("Frecuencia", "Frecuencia", "string", null, true, "center"),
        new BrowserColumnDto("UserAutoriza", "Autorizado Por", "string", null, true, "left"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("estatus", "Estatus Convenio", "text")
        }
        },
        storedProcedure: "stp_Convenio_Autoriza_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-autorizacion-liquidaciones-socios",
        Title = "Bandeja de Autorización de Liquidaciones de Socios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("Socio", "Socio Permisionario", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Tractor", "Tractor", "string", null, true, "center"),
        new BrowserColumnDto("Periodo", "Periodo", "string", null, true, "center"),
        new BrowserColumnDto("TotalIngresos", "Total Ingresos", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Deducciones", "Deducciones", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoNeto", "Saldo Neto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FechaAutoriza", "Fecha Autorización", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("Socio", "Socio Permisionario", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_AutorizacionLiquidacionesSocios_Grid"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-liquidacion-aliados",
        Title = "Navegador de Liquidaciones de Líneas Aliadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("LineaAliada", "Línea Aliada", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("ViajesSubcontratados", "Viajes Subcontratados", "number", null, true, "center"),
        new BrowserColumnDto("TarifaPactada", "Tarifa Pactada", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("RetencionFlete", "Retención 4%", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoNeto", "Saldo Neto", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Folio", "Folio", "text"),
        new BrowserFilterDto("LineaAliada", "Línea Aliada", "text"),
        new BrowserFilterDto("RFC", "RFC", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_LiquidacionAliados_Browser"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-diagnostico-fugas-neumaticas",
        Title = "Diagnóstico Ultrasónico de Fugas y Válvulas Neumáticas",
        Columns = new[]
        {
        new BrowserColumnDto("TrailerNumber", "Remolque", "string", null, true, "center"),
        new BrowserColumnDto("ValveCode", "Válvula / Componente", "string", null, true, "left"),
        new BrowserColumnDto("LeakLocation", "Ubicación Fuga", "string", null, true, "left"),
        new BrowserColumnDto("Severity", "Severidad", "string", null, true, "center"),
        new BrowserColumnDto("ActionRequired", "Acción Correctiva", "string", null, true, "left"),
        new BrowserColumnDto("Technician", "Técnico", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TrailerNumber", "Remolque", "text"),
        new BrowserFilterDto("Severity", "Severidad", "select")
        }
        },
        storedProcedure: "stp_DiagnosticoFugasNeumaticas_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-seguimiento-finiquito",
        Title = "Seguimiento y Estatus de Finiquitos y Liquidaciones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeCode", "Código", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true, "left"),
        new BrowserColumnDto("CalculationType", "Tipo Cálculo", "string", null, true, "center"),
        new BrowserColumnDto("TerminationDate", "Fecha Baja", "date", null, true, "center"),
        new BrowserColumnDto("NetSettlementAmount", "Neto Finiquito", "number", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("IsDisbursed", "Dispersado", "boolean", null, true, "center"),
        new BrowserColumnDto("IsStampedCFDI", "Timbrado", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Código o Trabajador", "text"),
        new BrowserFilterDto("status", "Estatus", "text"),
        new BrowserFilterDto("calculationType", "Tipo de Cálculo", "text")
        }
        },
        storedProcedure: "stp_FiniquitoSeguimiento_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-posicion-de-activos-1",
        Title = "Consola de Última Posición de Tractocamiones en Tiempo Real",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Plates", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("Brand", "Marca", "string", null, true, "center"),
        new BrowserColumnDto("Model", "Modelo", "string", null, true, "center"),
        new BrowserColumnDto("Latitude", "Latitud", "number", null, true, "right"),
        new BrowserColumnDto("Longitude", "Longitud", "number", null, true, "right"),
        new BrowserColumnDto("SpeedKmH", "Velocidad (Km/h)", "number", null, true, "right"),
        new BrowserColumnDto("IsIgnitionOn", "Ignición", "boolean", null, true, "center"),
        new BrowserColumnDto("LastReportUtc", "Último Reporte", "date", null, true, "center"),
        new BrowserColumnDto("LocationDescription", "Ubicación Actual", "string", null, true, "left"),
        new BrowserColumnDto("HasPanicAlert", "Alerta Pánico", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Económico o Placas", "text")
        }
        },
        storedProcedure: "stp_PosicionDeActivos_Tractos_Brw_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-autoriza-reposicion",
        Title = "Bandeja de Autorización de Reposición de Hardware GPS y Módems",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ReplacementFolio", "Folio Reposición", "string", null, true, "center"),
        new BrowserColumnDto("IncidentDateUtc", "Fecha Incidente", "date", null, true, "center"),
        new BrowserColumnDto("UnitEconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("FailureReason", "Causa Falla/Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("EstimatedReplacementCost", "Costo Reposición", "number", null, true, "right"),
        new BrowserColumnDto("ChargeToDriver", "Cobro Operador", "boolean", null, true, "center"),
        new BrowserColumnDto("ResponsibleDriverFullName", "Operador Responsable", "string", null, true, "left"),
        new BrowserColumnDto("ApprovalStatus", "Estatus Dictamen", "string", null, true, "center"),
        new BrowserColumnDto("AuthorizedBy", "Aprobado Por", "string", null, true, "center"),
        new BrowserColumnDto("SecurityHmacToken", "Firma HMAC Control Interno", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Unidad", "text"),
        new BrowserFilterDto("status", "Estatus Dictamen", "text")
        }
        },
        storedProcedure: "stp_AutorizaReposicion_Brw_v1"
        );
    }
}
