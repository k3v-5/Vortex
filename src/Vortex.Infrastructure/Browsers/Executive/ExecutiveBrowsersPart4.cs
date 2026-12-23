using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart4
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-registro-danos-aiag",
        Title = "Bitácora Maestra de Inspección de Daños Automotrices AIAG",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ClaimFolio", "Folio Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("Vin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("FullAiagCode", "Código AIAG", "string", null, true, "center"),
        new BrowserColumnDto("AiagPartDescription", "Parte Afectada (PE)", "string", null, true, "left"),
        new BrowserColumnDto("AiagDamageTypeDescription", "Tipo de Daño (TD)", "string", null, true, "left"),
        new BrowserColumnDto("AiagSeverityDescription", "Severidad (SD)", "string", null, true, "left"),
        new BrowserColumnDto("AiagLocationSideDescription", "Lado (LD)", "string", null, true, "center"),
        new BrowserColumnDto("InspectionType", "Momento Inspección", "string", null, true, "left"),
        new BrowserColumnDto("RepairCostMxn", "Costo Estimado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("DriverLiability", "Cargo Operador", "boolean", null, true, "center"),
        new BrowserColumnDto("QualityApproved", "Validado Calidad", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("vin", "Buscar por VIN", "text"),
        new BrowserFilterDto("codigoAiag", "Código AIAG", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_ReporteRelacionDanos_v6"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-desligar-vines",
        Title = "Auditoría de Desestiba y Desligue de VINs de Madrinas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Vin", "VIN", "string", null, true, "center"),
        new BrowserColumnDto("CarrierEconomicNumber", "Madrina", "string", null, true, "center"),
        new BrowserColumnDto("PositionNumber", "Posición Física", "number", "#0", true, "center"),
        new BrowserColumnDto("UnstowedAtUtc", "Fecha Desestiba", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("UnstowReason", "Motivo Desligue", "string", null, true, "left"),
        new BrowserColumnDto("UpdatedBy", "Desestibado Por", "string", null, true, "left"),
        new BrowserColumnDto("CurrentStatus", "Estatus Actual", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por VIN o Madrina", "text"),
        new BrowserFilterDto("motivo", "Motivo", "text")
        }
        },
        storedProcedure: "stp_Bitacora_Vines_DesligadosPorBitacora_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-reporte-convenios",
        Title = "Reporte Consolidado y Trazabilidad de Convenios de Adeudo Registrados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("Cliente", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("Concepto", "Concepto de Adeudo", "string", null, true, "left"),
        new BrowserColumnDto("Importe", "Importe Conveniado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NoPagares", "Cuotas / Pagarés", "number", "#0", true, "center"),
        new BrowserColumnDto("FechaInicio", "Fecha Inicio", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("TotalAbonado", "Total Amortizado (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SaldoRemanente", "Saldo Insoluto (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("SuspenderCobro", "Suspendido por Incumplimiento", "boolean", null, true, "center"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Cliente", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text"),
        new BrowserFilterDto("fechaInicio", "Fecha Desde", "date"),
        new BrowserFilterDto("fechaFin", "Fecha Hasta", "date")
        }
        },
        storedProcedure: "stp_ReporteConvenios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-embargos-precautorios",
        Title = "Padrón Maestro de Embargos Judiciales y Aseguramiento de Bienes Muebles/Inmuebles",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("EmbargoFolio", "Folio Embargo", "string", null, true, "center"),
        new BrowserColumnDto("CaseFolio", "Expediente Judicial", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Deudor Ejecutado", "string", null, true, "left"),
        new BrowserColumnDto("AssetType", "Tipo de Bien", "string", null, true, "center"),
        new BrowserColumnDto("AssetDescription", "Descripción del Bien Embargado", "string", null, true, "left"),
        new BrowserColumnDto("EstimatedAssetValueMxn", "Valor Avalúo (MXN)", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("EmbargoDateUtc", "Fecha Traba Embargo", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("OfficialActuatorName", "Actuario Judicial", "string", null, true, "left"),
        new BrowserColumnDto("DepositaryTrusteeName", "Depositario", "string", null, true, "left"),
        new BrowserColumnDto("CourtOrderFolio", "Oficio Judicial", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio, Cliente o Bien", "text"),
        new BrowserFilterDto("tipoBien", "Tipo de Bien", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_EmbargosPrecautorios_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "browser-disponibilidad-tractos",
        Title = "Disponibilidad Específica y Trazabilidad Operativa de Tractocamiones",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("NoEconomico", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("Placas", "Placas", "string", null, true, "center"),
        new BrowserColumnDto("MarcaModelo", "Marca y Modelo", "string", null, true, "left"),
        new BrowserColumnDto("OperadorTitular", "Operador Titular", "string", null, true, "left"),
        new BrowserColumnDto("CelulaAsignada", "Célula", "string", null, true, "left"),
        new BrowserColumnDto("PatioActual", "Ubicación / Patio", "string", null, true, "left"),
        new BrowserColumnDto("OdometroActualKm", "Odómetro (km)", "number", "#,##0", true, "right"),
        new BrowserColumnDto("EstatusDisponibilidad", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("EnTaller", "En Mantenimiento", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por No. Ec., Placas u Operador", "text"),
        new BrowserFilterDto("estatus", "Estatus", "text"),
        new BrowserFilterDto("ubicacion", "Patio / Ubicación", "text")
        }
        },
        storedProcedure: "stp_DisponibilidadTractos_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-reporte-liquidacion-masiva",
        Title = "Reporte Masivo de Liquidaciones y Rentabilidad",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("FolioLiquidacion", "Folio Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("TipoLiquidacion", "Tipo Liquidación", "string", null, true, "center"),
        new BrowserColumnDto("Beneficiario", "Beneficiario", "string", null, true, "left"),
        new BrowserColumnDto("RFC", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("ViajesLiquidados", "Viajes Liquidados", "number", null, true, "center"),
        new BrowserColumnDto("TotalFlete", "Total Flete", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("GastosDeducibles", "Gastos Deducibles", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("NetoPagar", "Neto a Pagar", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("TipoLiquidacion", "Tipo Liquidación", "text"),
        new BrowserFilterDto("Beneficiario", "Beneficiario", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "STP_RentabilidadxLiquidacion_Universal"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "brw-configuracion-liquidacion-empresa",
        Title = "Configuración de Reglas y Políticas de Liquidación",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ID", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Empresa", "Empresa", "string", null, true, "left"),
        new BrowserColumnDto("PorcentajeComision", "Comisión Administración", "number", "0.00%", true, "right"),
        new BrowserColumnDto("PermiteSaldoNegativo", "Permite Saldo Deudor", "boolean", null, true, "center"),
        new BrowserColumnDto("RetencionFiscalObligatoria", "Retención Fiscal 4%", "boolean", null, true, "center"),
        new BrowserColumnDto("TarifaAmarradorDefecto", "Tarifa Amarrador Base", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("TarifaMovimientoPatioDefecto", "Tarifa Patio Base", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Estatus", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("Empresa", "Empresa", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ConfiguracionLiquidacionEmpresa_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-historico-accesorios",
        Title = "Bitácora Histórica de Altas, Bajas, Traspasos y Devoluciones de Accesorios",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID Bitácora", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("CodigoAccesorio", "Clave", "string", null, true, "center"),
        new BrowserColumnDto("Accesorio", "Accesorio", "string", null, true, "left"),
        new BrowserColumnDto("TipoMovimiento", "Tipo Movimiento", "string", null, true, "center"),
        new BrowserColumnDto("Origen", "Origen", "string", null, true, "center"),
        new BrowserColumnDto("Destino", "Destino", "string", null, true, "center"),
        new BrowserColumnDto("CustodioAnterior", "Custodio Anterior", "string", null, true, "left"),
        new BrowserColumnDto("CustodioNuevo", "Custodio Nuevo", "string", null, true, "left"),
        new BrowserColumnDto("Motivo", "Motivo / Justificación", "string", null, true, "left"),
        new BrowserColumnDto("AutorizadoPor", "Autorizado Por", "string", null, true, "center"),
        new BrowserColumnDto("FechaMovimiento", "Fecha Evento", "date", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("CodigoAccesorio", "Clave Accesorio", "text"),
        new BrowserFilterDto("TipoMovimiento", "Tipo Movimiento", "select"),
        new BrowserFilterDto("Origen", "Origen", "text"),
        new BrowserFilterDto("Destino", "Destino", "text"),
        new BrowserFilterDto("AutorizadoPor", "Autorizador", "text")
        }
        },
        storedProcedure: "stp_ReporteHistoricoAccesorios1_R20250318"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-documentos-iso",
        Title = "Matriz y Control Maestro de Documentos SGC ISO 9001:2015",
        Columns = new[]
        {
        new BrowserColumnDto("DocumentCode", "Clave ISO", "string", null, true, "center"),
        new BrowserColumnDto("Title", "Título del Documento", "string", null, true, "left"),
        new BrowserColumnDto("HierarchyLevel", "Jerarquía", "string", null, true, "center"),
        new BrowserColumnDto("DocumentTypeName", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("DepartmentName", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("RevisionNumber", "Rev.", "number", "#,##0", true, "center"),
        new BrowserColumnDto("ReleaseDate", "Liberación", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("NextReviewDate", "Próxima Revisión", "date", "yyyy-MM-dd", true, "center"),
        new BrowserColumnDto("RetentionPolicyName", "Retención Legal", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("DocumentCode", "Clave / Título", "text"),
        new BrowserFilterDto("DocumentTypeName", "Tipo", "select"),
        new BrowserFilterDto("Status", "Estatus", "select")
        }
        },
        storedProcedure: "stp_ReporteConsultarDocumentosISO_List_v1"
        );
    }
}
