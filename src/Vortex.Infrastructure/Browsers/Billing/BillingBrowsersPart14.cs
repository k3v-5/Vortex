using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart14
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-factura-conceptos",
        Title = "Desglose Maestro de Conceptos y Partidas Facturadas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("SatProductCode", "Clave Producto", "string"),
        new("SatUnitCode", "Clave Unidad", "string"),
        new("Description", "Descripción del Servicio", "string"),
        new("Quantity", "Cantidad", "number"),
        new("UnitPrice", "Precio Unitario", "number"),
        new("SubtotalAmount", "Subtotal", "number"),
        new("TotalAmount", "Total Partida", "number")
        }
        },
        storedProcedure: "stp_FacturaConceptos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-frecuencia-facturacion",
        Title = "Configuración de Frecuencias y Términos de Facturación por Cliente",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ClientId", "ID Cliente", "number"),
        new("ClientBusinessName", "Razón Social Cliente", "string"),
        new("FrequencyType", "Frecuencia de Corte", "string"),
        new("CutoffDay", "Día Corte", "number"),
        new("CreditDaysAllowed", "Días Crédito", "number"),
        new("MaxCreditAmount", "Límite Crédito ($)", "number"),
        new("RequiresProofOfDeliveryPod", "Exige POD", "string")
        }
        },
        storedProcedure: "stp_FrecuenciaFacturacion_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "clientes-comerciales-grid",
        Title = "Directorio Maestro de Clientes Comerciales y Límites de Crédito",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("AccountCode", "Código Cliente", "string"),
        new("BusinessName", "Razón Social", "string"),
        new("CommercialName", "Nombre Comercial", "string"),
        new("RfcTaxId", "RFC", "string"),
        new("CreditLimitAmount", "Límite de Crédito", "number"),
        new("CurrentCreditBalance", "Saldo Utilizado", "number"),
        new("CreditDays", "Días Crédito", "number"),
        new("IsCreditBlocked", "Bloqueado", "string"),
        new("HomologationStatus", "Homologación", "string")
        }
        },
        storedProcedure: "stp_ClientesComerciales_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "estados-cuenta-clientes-grid",
        Title = "Estados de Cuenta B2B, Facturas Emitidas y Saldos Vencidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("InvoiceFolio", "Folio Factura", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("FiscalUuid", "Folio Fiscal SAT", "string"),
        new("IssueDateUtc", "Fecha Emisión", "datetime"),
        new("DueDateUtc", "Fecha Vencimiento", "datetime"),
        new("TotalAmount", "Monto Total ($)", "number"),
        new("OutstandingBalance", "Saldo Insoluto ($)", "number"),
        new("DaysOverdue", "Días Vencido", "number"),
        new("Status", "Estatus Cartera", "string")
        }
        },
        storedProcedure: "stp_EstadosCuentaClientes_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "reporte-pagos-cliente-grid",
        Title = "Historial de Pagos, Complementos de Recepción y Conciliación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("InvoiceFolio", "Factura Liquidada", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("TotalAmount", "Monto Factura ($)", "number"),
        new("PaidAmount", "Monto Aplicado ($)", "number"),
        new("OutstandingBalance", "Saldo Restante ($)", "number"),
        new("LastPaymentDateUtc", "Último Pago", "datetime"),
        new("Status", "Estatus Conciliación", "string")
        }
        },
        storedProcedure: "stp_ReportePagosCliente_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "comparacion-saldos-pronostico-grid",
        Title = "Comparación de Saldos, Pronóstico de Cobranza y Flujo Proyectado",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CommercialAccountName", "Cuenta Comercial", "string"),
        new("AccountCode", "Código Cuenta", "string"),
        new("CreditLimitAmount", "Límite Autorizado ($)", "number"),
        new("CurrentBalance", "Saldo Vigente ($)", "number"),
        new("OverdueBalance", "Saldo Vencido ($)", "number"),
        new("ForecastWeek1", "Pronóstico Sem 1 ($)", "number"),
        new("ForecastWeek2", "Pronóstico Sem 2 ($)", "number"),
        new("ForecastMonth", "Total Mes Proyectado ($)", "number")
        }
        },
        storedProcedure: "stp_ComparacionSaldosPronosticoCobranzaPagoProveedores_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-desligados-facturas-grid",
        Title = "Auditoría de Pedidos Desligados de Facturas Fiscales",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("InvoiceFolio", "Factura Anterior", "string"),
        new("UnlinkReason", "Motivo Desasociación", "string"),
        new("UnlinkedBy", "Usuario Auditor", "string"),
        new("UnlinkedDateUtc", "Fecha Desasociación", "datetime"),
        new("FreightTotalAmount", "Monto Flete ($)", "number"),
        new("RiskLevel", "Nivel Riesgo", "string")
        }
        },
        storedProcedure: "stp_ReportePedidosDesligadosFacturas_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-sin-importes-facturados-grid",
        Title = "Reporte de Pedidos Entregados sin Importes Facturados",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FreightOrderFolio", "Folio Pedido", "string"),
        new("CommercialAccountName", "Cliente", "string"),
        new("DeliveryDateUtc", "Fecha Entrega", "date"),
        new("DeliveryProofFolio", "Folio POD", "string"),
        new("ExpectedFreightRevenue", "Ingreso Estimado ($)", "number"),
        new("Currency", "Moneda", "string"),
        new("ElapsedDaysSinceDelivery", "Días Transcurridos", "number"),
        new("BillingStatus", "Estatus Facturación", "string")
        }
        },
        storedProcedure: "stp_ReportePedidosSinImportesFacturados_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "timbrado-aguinaldo-grid",
        Title = "Bandeja de Timbrado CFDI 4.0 y Provisiones de Aguinaldo",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BatchFolio", "Folio Lote", "string"),
        new("FiscalYear", "Ejercicio", "number"),
        new("TotalEmployees", "Recibos", "number"),
        new("TotalNetAmount", "Monto Dispersión ($)", "number"),
        new("CfdiTimbreUuid", "UUID Fiscal SAT", "string"),
        new("StampedAtUtc", "Fecha Timbrado", "date"),
        new("ProvisionAccountingVoucher", "Póliza Provisión", "string"),
        new("Status", "Estatus Timbrado", "string")
        }
        },
        storedProcedure: "stp_NominaReporteTimbradoAguinaldo_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "acumulado-nomina-timbrado-lista-raya-grid",
        Title = "Lista de Raya Oficial y Monitor de Timbrado de Recibos CFDI 4.0",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("EmployeeNumber", "Clave", "string"),
        new("EmployeeName", "Colaborador", "string"),
        new("Rfc", "RFC", "string"),
        new("Curp", "CURP", "string"),
        new("Nss", "NSS", "string"),
        new("JobPosition", "Puesto", "string"),
        new("Department", "Departamento", "string"),
        new("DaysWorked", "Días", "number"),
        new("GrossPerceptionsTotal", "Percepciones ($)", "number"),
        new("TotalDeductions", "Deducciones ($)", "number"),
        new("NetPayableAmount", "Neto Recibo ($)", "number"),
        new("CfdiUuid", "UUID CFDI 4.0", "string"),
        new("Status", "Estatus Timbre", "string")
        }
        },
        storedProcedure: "stp_AcumuladoNominaTimbradoListaRaya_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "movimientos-afiliatorios-altas-grid",
        Title = "Lotes y Movimientos de Altas/Reingresos ante el IMSS (IDSE)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Folio Movimiento", "number"),
        new("SocialSecurityNumber", "NSS", "string"),
        new("WorkerFullName", "Colaborador", "string"),
        new("Curp", "CURP", "string"),
        new("IntegratedDailySalary", "SBC / SDI ($)", "currency"),
        new("MovementDate", "Fecha Movimiento", "date"),
        new("MedicalUnitClinic", "UMF", "string"),
        new("Status", "Estatus IDSE", "string"),
        new("DigitalSignatureHash", "Firma Digital Integridad", "string")
        }
        },
        storedProcedure: "stp_MovimientosAfiliatoriosAltaReingreso_v2_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "notas-credito-cargo-fiscales-grid",
        Title = "Notas de Crédito y Cargo Fiscales CFDI 4.0",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "Folio ID", "number"),
        new("Folio", "Folio Fiscal", "string"),
        new("NoteType", "Tipo de Nota", "string"),
        new("CustomerRfc", "RFC Receptor", "string"),
        new("CustomerBusinessName", "Razón Social Cliente", "string"),
        new("RelatedInvoiceFolio", "Factura Relacionada", "string"),
        new("CfdiRelationType", "Tipo Relación SAT", "string"),
        new("Subtotal", "Subtotal ($)", "currency"),
        new("TaxVatAmount", "IVA 16% ($)", "currency"),
        new("TaxRetentionAmount", "Retención 4% ($)", "currency"),
        new("TotalAmount", "Total ($)", "currency"),
        new("Status", "Estatus CFDI", "string"),
        new("PacUuid", "Folio Fiscal UUID", "string")
        }
        },
        storedProcedure: "stp_NotasCreditoCargo_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "conceptos-facturacion-catalogo-grid",
        Title = "Catálogo de Conceptos y Partidas de Facturación SAT",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ConceptCode", "Clave Concepto", "string"),
        new("ConceptName", "Descripción del Concepto", "string"),
        new("ConceptGroupName", "Grupo / Familia", "string"),
        new("SatProductServiceCode", "Clave ProdServ SAT", "string"),
        new("SatUnitCode", "Unidad SAT", "string"),
        new("DefaultUnitPrice", "Precio Base ($)", "currency"),
        new("VatRate", "Tasa IVA", "number"),
        new("VatRetentionRate", "Tasa Retención", "number"),
        new("IsCashBillable", "Facturable Contado", "boolean"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_ConceptosFacturacion_List_v2"
        );
    }
}
