using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "balanza-comprobacion-analitica",
        Title = "Balanza de Comprobación Analítica SAT Anexo 24",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AccountCode", "Código Cuenta", "string", null, true, "center"),
        new BrowserColumnDto("AccountName", "Descripción de la Cuenta", "string", null, true),
        new BrowserColumnDto("SatGroupCode", "Agrupador SAT", "string", null, true, "center"),
        new BrowserColumnDto("InitialDebit", "Saldo Inicial Debe", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("InitialCredit", "Saldo Inicial Haber", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PeriodDebits", "Cargos del Mes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("PeriodCredits", "Abonos del Mes", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("FinalDebit", "Saldo Final Debe", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("FinalCredit", "Saldo Final Haber", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Cuenta o Nombre", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("FiscalMonth", "Mes", "number", DefaultValue: DateTime.UtcNow.Month)
        }
        },
        storedProcedure: "stp_Reporte_BalanzaComprobacion_select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-preeliminar-diot",
        Title = "Reporte Preeliminar y Auditoría DIOT SAT (A-29)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("VendorRfc", "RFC Proveedor", "string", null, true, "center"),
        new BrowserColumnDto("VendorName", "Razón Social Proveedor", "string", null, true),
        new BrowserColumnDto("ThirdPartyType", "Tipo Tercero", "string", null, true, "center"),
        new BrowserColumnDto("OperationType", "Tipo Operación", "string", null, true, "center"),
        new BrowserColumnDto("BasePaidAt16Vat", "Base Gravada 16%", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("BasePaidAt8VatBorder", "Base Gravada 8% Frontera", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("BasePaidAt0Vat", "Base Tasa 0%", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("ExemptAmount", "Importe Exento", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("RetainedVatAmount", "IVA Retenido", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalPaidAmount", "Total Erogación Pagada", "currency", "{0:C2}", true, "right")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por RFC o Razón Social", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("FiscalMonth", "Mes DIOT", "number", DefaultValue: DateTime.UtcNow.Month)
        }
        },
        storedProcedure: "STP_Detalle_reportePreeliminar_DIOT_R20260630"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "contabilidad-electronica-polizaxml",
        Title = "Generación y Auditoría de Pólizas XML SAT Anexo 24",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio Póliza", "string", null, true, "center"),
        new BrowserColumnDto("TipoPol", "Tipo", "string", null, true, "center"),
        new BrowserColumnDto("Fecha", "Fecha", "date", "{0:yyyy-MM-dd}", true, "center"),
        new BrowserColumnDto("Concepto", "Concepto", "string", null, true),
        new BrowserColumnDto("TotalCargos", "Total Cargos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalAbonos", "Total Abonos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalComprobantes", "CFDIs Asociados", "number", null, true, "center"),
        new BrowserColumnDto("XmlStatus", "Estatus XML SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("FiscalMonth", "Mes", "number", DefaultValue: DateTime.UtcNow.Month)
        }
        },
        storedProcedure: "stp_Contabilidad_Aplicacion_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "contabilidad-electronica-balanzaxml",
        Title = "Exportación de Balanza Mensual XML SAT (Contabilidad Electrónica 1.3)",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Ejercicio", "Ejercicio", "number", null, true, "center"),
        new BrowserColumnDto("Mes", "Mes", "number", null, true, "center"),
        new BrowserColumnDto("TipoBalanza", "Tipo (Normal/Complementaria)", "string", null, true, "center"),
        new BrowserColumnDto("FechaGeneracion", "Fecha Generación", "date", "{0:yyyy-MM-dd HH:mm}", true, "center"),
        new BrowserColumnDto("TotalCuentas", "Total Cuentas Agrupadas", "number", null, true, "center"),
        new BrowserColumnDto("TotalCargos", "Suma de Cargos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalAbonos", "Suma de Abonos", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("EstatusEnvio", "Estatus SAT", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number", DefaultValue: DateTime.UtcNow.Year),
        new BrowserFilterDto("FiscalMonth", "Mes Fiscal", "number", DefaultValue: DateTime.UtcNow.Month)
        }
        },
        storedProcedure: "stp_Reporte_BalanzaComprobacion_select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "recibos-nomina-monitor",
        Title = "Monitor General de Recibos de Nómina y CFDI 4.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeNumber", "No. Empleado", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeName", "Colaborador", "string", null, true, "left"),
        new BrowserColumnDto("EmployeeRfc", "RFC", "string", null, true, "center"),
        new BrowserColumnDto("Department", "Departamento", "string", null, true, "left"),
        new BrowserColumnDto("DailySalary", "Salario Diario", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalGrossPerceptions", "Percepciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("TotalDeductions", "Deducciones", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("NetSalaryToPay", "Neto a Pagar", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "UUID SAT", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("ReceiptFolio", "Folio Recibo", "text"),
        new BrowserFilterDto("EmployeeName", "Colaborador", "text"),
        new BrowserFilterDto("EmployeeNumber", "No. Empleado", "text"),
        new BrowserFilterDto("Department", "Departamento", "text"),
        new BrowserFilterDto("Status", "Estatus", "text")
        ]
        },
        storedProcedure: "stp_Nomina_Recibos_Browse_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-timbrado-nomina",
        Title = "Monitor Fiscal de Timbrado CFDI 4.0 con Complemento Nómina 1.2",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("ReceiptFolio", "Folio Recibo", "string", null, true, "center"),
        new BrowserColumnDto("EmployeeRfc", "RFC Receptor", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal SAT (UUID)", "string", null, true, "center"),
        new BrowserColumnDto("StampedDateTimeUtc", "Fecha Timbrado", "datetime", "{0:yyyy-MM-dd HH:mm:ss}", true, "center"),
        new BrowserColumnDto("PacProviderName", "Proveedor PAC", "string", null, true, "center"),
        new BrowserColumnDto("NetSalaryToPay", "Neto CFDI", "currency", "{0:C2}", true, "right"),
        new BrowserColumnDto("DigitalSealCfd", "Sello Digital Emisor", "string", null, true, "center"),
        new BrowserColumnDto("DigitalSealSat", "Sello SAT", "string", null, true, "center")
        },
        Filters =
        [
        new BrowserFilterDto("FiscalUuid", "UUID SAT", "text"),
        new BrowserFilterDto("EmployeeRfc", "RFC", "text"),
        new BrowserFilterDto("ReceiptFolio", "Folio", "text")
        ]
        },
        storedProcedure: "stp_Nomina_ReporteTimbrado_Browse_v4"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cotizaciones-proveedor-comparativa",
        Title = "Cuadro Comparativo de Cotizaciones de Proveedores",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio Cotización", "string", null, true, "center"),
        new BrowserColumnDto("PurchaseRequisitionId", "ID Requisición", "number", null, true, "center"),
        new BrowserColumnDto("VendorName", "Proveedor", "string", null, true, "left"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", null, true, "center"),
        new BrowserColumnDto("DeliveryDays", "Días Entrega", "number", null, true, "center"),
        new BrowserColumnDto("TotalAmount", "Monto Cotizado", "number", "$#,##0.00", true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("SelectedByUser", "Seleccionado Por", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("requisitionId", "ID Requisición", "number"),
        new BrowserFilterDto("vendorName", "Proveedor", "text"),
        new BrowserFilterDto("status", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CotizacionesProveedores_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "remisiones-selladas-clientes",
        Title = "Remisiones Firmadas y Selladas por Cliente",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("PodFolio", "Folio POD", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DocumentTypeName", "Tipo Documento", "string", null, true, "center"),
        new BrowserColumnDto("FileName", "Nombre Archivo", "string", null, true, "left"),
        new BrowserColumnDto("RecipientFullName", "Recibió en Destino", "string", null, true, "left"),
        new BrowserColumnDto("RecipientIdNumber", "Identificación / INE", "string", null, true, "center"),
        new BrowserColumnDto("HasOfficialStamp", "Sello Legible", "boolean", null, true, "center"),
        new BrowserColumnDto("HasRecipientSignature", "Firma Recibido", "boolean", null, true, "center"),
        new BrowserColumnDto("IsLegible", "Legibilidad 100%", "boolean", null, true, "center"),
        new BrowserColumnDto("AuditStatus", "Estatus Auditoría", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("auditStatus", "Estatus Documental", "select", DefaultValue: "TODOS")
        }
        },
        storedProcedure: "stp_RemisionesSelladasClientes_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "expedientes-liberados-facturacion",
        Title = "Expedientes POD Liberados para Facturación y Cobranza",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("Folio", "Folio POD", "string", null, true, "center"),
        new BrowserColumnDto("AssignmentOrderFolio", "Orden Asignación", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente", "string", null, true, "left"),
        new BrowserColumnDto("DeliveryDestinationCity", "Ciudad Entrega", "string", null, true, "left"),
        new BrowserColumnDto("LiberatedForBillingAtUtc", "Fecha Liberación", "date", "yyyy-MM-dd HH:mm", true, "center"),
        new BrowserColumnDto("LiberatedByUsername", "Auditor Documental", "string", null, true, "left"),
        new BrowserColumnDto("DualSupervisorApprover", "Supervisor Facturación", "string", null, true, "left"),
        new BrowserColumnDto("DigitalSealSha256", "Sello Digital Integridad", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("fechaInicio", "Desde", "date"),
        new BrowserFilterDto("fechaFin", "Hasta", "date")
        }
        },
        storedProcedure: "stp_ExpedientesLiberadosFacturacion_Browse_v1"
        );
    }
}
