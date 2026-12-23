using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart15
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "formas-metodos-pago-sat-grid",
        Title = "Catálogo SAT de Formas, Métodos y Modalidades de Pago",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Code", "Clave SAT", "string"),
        new("Description", "Descripción del Medio de Pago", "string"),
        new("TermType", "Clasificación SAT", "string"),
        new("IsElectronic", "Es Electrónico", "boolean"),
        new("RequiresVoucher", "Requiere Comprobante", "boolean"),
        new("DefaultDays", "Días de Crédito", "number"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_FormasMetodosPagoSAT_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "politicas-timbrado-clientes-grid",
        Title = "Matriz de Políticas y Frecuencia de Facturación por Cliente",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CustomerId", "ID Cliente", "number"),
        new("CustomerRfc", "RFC Cliente", "string"),
        new("CustomerName", "Razón Social", "string"),
        new("BillingFrequency", "Frecuencia de Corte", "string"),
        new("EnforceStampBeforeDispatch", "Timbrado Mandatorio Previo", "boolean"),
        new("EnforceCartaPorteXml", "Carta Porte XML Requerido", "boolean"),
        new("PaymentTermsDays", "Plazo Días Crédito", "number"),
        new("IsActive", "Activo", "boolean")
        }
        },
        storedProcedure: "stp_PoliticasTimbradoClientes_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "solicitudes-cancelacion-sat-grid",
        Title = "Bitácora y Estatus de Solicitudes de Cancelación SAT",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("DocumentUuid", "UUID Documento", "string"),
        new("DocumentFolio", "Folio", "string"),
        new("DocumentType", "Tipo Comprobante", "string"),
        new("CancellationReasonSatCode", "Motivo SAT", "string"),
        new("ReplacementUuid", "UUID Sustitución", "string"),
        new("CancellationStatus", "Estatus Cancelación", "string"),
        new("RequestedBy", "Solicitante", "string"),
        new("RequestedAtUtc", "Fecha Solicitud", "date")
        }
        },
        storedProcedure: "stp_SolicitudesCancelacionSAT_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "facturas-contrarecibo-asociadas-grid",
        Title = "Relación de Facturas y Contrarrecibos de Clientes",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Registro", "number"),
        new("ContraReceiptFolio", "Folio Contrarrecibo", "string"),
        new("InvoiceFolio", "Factura Asociada", "string"),
        new("CustomerBusinessName", "Cliente", "string"),
        new("TotalAmount", "Importe Factura ($)", "currency"),
        new("ContraReceiptDate", "Fecha Recepción", "date"),
        new("EstimatedPaymentDate", "Fecha Promesa Pago", "date"),
        new("Status", "Estatus Cobro", "string")
        }
        },
        storedProcedure: "stp_FacturasContraRecibo_Relacion_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "complementos-pago-adjuntos-grid",
        Title = "Auditoría de Complementos de Pago REP y Carta Porte Adjuntos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("InvoiceFolio", "Factura", "string"),
        new("ComplementType", "Tipo Complemento", "string"),
        new("ComplementUuid", "UUID Complemento", "string"),
        new("AmountApplied", "Importe Aplicado ($)", "currency"),
        new("Currency", "Moneda", "string"),
        new("AttachmentDateUtc", "Fecha Aplicación", "date"),
        new("AttachedBy", "Operador / Usuario", "string")
        }
        },
        storedProcedure: "stp_ComplementosPagoAdjuntos_List_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pedidos-pendientes-facturar-grid",
        Title = "Órdenes de Transporte Entregadas Pendientes de Facturación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Pedido", "number"),
        new("OrderFolio", "Folio Pedido", "string"),
        new("ClientName", "Cliente", "string"),
        new("DeliveredDate", "Fecha Entrega", "date"),
        new("DeliveredVehicles", "Vehículos Entregados", "number"),
        new("TotalAmountToBill", "Importe a Facturar ($)", "currency"),
        new("ProofOfDeliveryStatus", "Estatus Evidencia POD", "string")
        }
        },
        storedProcedure: "stp_PedidosPendientesFacturar_List_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "pronosticos-cobranza-grid",
        Title = "Pronóstico y Calendario de Cobranza a Clientes (Cuentas por Cobrar)",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Pronóstico", "number"),
        new("ForecastFolio", "Folio Pronóstico", "string"),
        new("PartnerName", "Cliente", "string"),
        new("InvoiceNumber", "Factura", "string"),
        new("DueDateUtc", "Fecha Vencimiento", "date"),
        new("ForecastedPaymentDateUtc", "Fecha Estimada Cobro", "date"),
        new("ExpectedAmount", "Importe Esperado ($)", "currency"),
        new("ActualReceivedAmount", "Cobrado Real ($)", "currency"),
        new("ProbabilityPercentage", "Probabilidad (%)", "number"),
        new("Status", "Estatus Cobranza", "string")
        }
        },
        storedProcedure: "stp_PronosticosCobranza_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "pedimentos-aduanales-grid",
        Title = "Bitácora y Validación de Pedimentos Aduanales SAT",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DeclarationNumber", "No. Pedimento", "string", null, true, "center"),
        new BrowserColumnDto("CustomsOfficeCode", "Aduana", "string", null, true, "center"),
        new BrowserColumnDto("CustomsBrokerPatent", "Patente", "string", null, true, "center"),
        new BrowserColumnDto("OperationType", "Operación", "string", null, true, "center"),
        new BrowserColumnDto("CustomsRegimeCode", "Régimen", "string", null, true, "center"),
        new BrowserColumnDto("ValidationDateUtc", "Fecha Validación", "date", null, true, "center"),
        new BrowserColumnDto("ExchangeRate", "T.C. Pedimento", "currency", null, true, "right"),
        new BrowserColumnDto("TotalUsdValue", "Valor Total USD", "currency", null, true, "right"),
        new BrowserColumnDto("TotalCustomsValueMxn", "Valor Aduana MXN", "currency", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "No. Pedimento, Aduana o Patente", "text")
        }
        },
        storedProcedure: "stp_ComprobanteFiscal_DocumentosAdicionales_select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "facturas-comercio-exterior-grid",
        Title = "Facturación CFDI 4.0 con Complemento Comercio Exterior 2.0",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("InvoiceDateUtc", "Fecha Factura", "date", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente / Receptor", "string", null, true, "left"),
        new BrowserColumnDto("OperationType", "Tipo Operación", "string", null, true, "center"),
        new BrowserColumnDto("IncotermCode", "Incoterm", "string", null, true, "center"),
        new BrowserColumnDto("ExchangeRate", "Tipo Cambio", "currency", null, true, "right"),
        new BrowserColumnDto("TotalAmountUsd", "Total USD", "currency", null, true, "right"),
        new BrowserColumnDto("TotalAmountMxn", "Total MXN", "currency", null, true, "right"),
        new BrowserColumnDto("SatStampStatus", "Estatus Timbrado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o UUID", "text")
        }
        },
        storedProcedure: "stp_FacturaUSA_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "agencias-aduanales-grid",
        Title = "Directorio de Agencias Aduanales y Patentes Autorizadas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgencyCode", "Código Agencia", "string", null, true, "center"),
        new BrowserColumnDto("AgencyTradeName", "Nombre Comercial", "string", null, true, "left"),
        new BrowserColumnDto("PatentNumber", "Patente", "string", null, true, "center"),
        new BrowserColumnDto("PrincipalBrokerName", "Agente Titular", "string", null, true, "left"),
        new BrowserColumnDto("BorderCrossingPort", "Puerto Fronterizo", "string", null, true, "left"),
        new BrowserColumnDto("ContactEmail", "Correo", "string", null, true, "left"),
        new BrowserColumnDto("ContactPhone", "Teléfono", "string", null, true, "center"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", null, true, "right"),
        new BrowserColumnDto("CreditLimitUsd", "Límite Crédito USD", "currency", null, true, "right"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Agencia, Patente o Agente", "text")
        }
        },
        storedProcedure: "stp_FacturaUSA_Beneficiarios_Select"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "cuentas-cobrar-crossborder-grid",
        Title = "Mesa de Control de Cuentas por Cobrar en USD Transfronterizas",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("CustomerTaxId", "Tax ID / RFC", "string", null, true, "center"),
        new BrowserColumnDto("CustomerName", "Cliente Deudor", "string", null, true, "left"),
        new BrowserColumnDto("OriginalAmountUsd", "Importe Original USD", "currency", null, true, "right"),
        new BrowserColumnDto("BalanceDueUsd", "Saldo Insoluto USD", "currency", null, true, "right"),
        new BrowserColumnDto("DueDateUtc", "Fecha Vencimiento", "date", null, true, "center"),
        new BrowserColumnDto("CreditDays", "Días Crédito", "number", null, true, "right"),
        new BrowserColumnDto("ContrareciboFolio", "Contra-recibo", "string", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus Cobranza", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Cliente o Contra-recibo", "text")
        }
        },
        storedProcedure: "stp_ContraRecibosCliente_Facturas_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "monitoreo-timbrado-cfdi-grid",
        Title = "Monitor de Timbrado y Validación de CFDI de Comercio Exterior",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("InvoiceFolio", "Folio Factura", "string", null, true, "center"),
        new BrowserColumnDto("FiscalUuid", "Folio Fiscal UUID", "string", null, true, "center"),
        new BrowserColumnDto("StampDateUtc", "Fecha Timbrado", "date", null, true, "center"),
        new BrowserColumnDto("CustomerTaxId", "Receptor Tax ID", "string", null, true, "center"),
        new BrowserColumnDto("TotalUsd", "Monto USD", "currency", null, true, "right"),
        new BrowserColumnDto("PacResponseCode", "Código PAC", "string", null, true, "center"),
        new BrowserColumnDto("SatStampStatus", "Estatus Timbrado", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, UUID o Receptor", "text")
        }
        },
        storedProcedure: "Stp_Timbradofactura_2"
        );
    }
}
