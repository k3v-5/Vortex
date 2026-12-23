using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Treasury;

public static class TreasuryBrowsersPart7
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-gastos-liquidaciones",
        Title = "Catálogo y Detalle de Gastos Comprobables en Liquidación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ExpenseConceptName", "Concepto de Gasto", "string"),
        new("ExpenseCategory", "Categoría", "string"),
        new("IsDeductible", "Es Deducible", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("ExpenseCategory", "Categoría", "select")
        }
        },
        storedProcedure: "STP_DetalleGastosLiquidacion"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-tesoreria-layout-liquidaciones",
        Title = "Historial de Layouts de Tesorería y Dispersión Bancaria",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LayoutFolio", "Folio Layout", "string"),
        new("BankEntity", "Banco", "string"),
        new("SettlementType", "Tipo", "string"),
        new("TotalBeneficiariesCount", "Beneficiarios", "number"),
        new("TotalDispersedAmount", "Monto Dispersado", "currency"),
        new("LayoutStatus", "Estado", "string"),
        new("GeneratedDateUtc", "Fecha Generación", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("BankEntity", "Banco", "select"),
        new BrowserFilterDto("LayoutStatus", "Estado", "select")
        }
        },
        storedProcedure: "stp_Amarradores_LayOut"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-cuentas-bancarias-beneficiario",
        Title = "Catálogo de Cuentas Bancarias e Interbancarias CLABE por Sucursal",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("BeneficiaryName", "Beneficiario", "string"),
        new("BranchName", "Sucursal", "string"),
        new("BankName", "Banco", "string"),
        new("ClabeNumber", "CLABE Interbancaria", "string"),
        new("AccountNumber", "No. Cuenta", "string"),
        new("Currency", "Moneda", "string"),
        new("IsDefault", "Principal", "boolean"),
        new("VerificationStatus", "Estatus Verificación", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("BankName", "Banco", "select"),
        new BrowserFilterDto("VerificationStatus", "Estatus Verificación", "select")
        }
        },
        storedProcedure: "stp_BeneficiarioCuentasBanco_Select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-aplicacion-cxp-pedidos",
        Title = "Aplicación de Pagos CXP a Pedidos",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioFactura", "Folio Factura", "string"),
        new("IdPedido", "ID Pedido", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("MontoAplicado", "Monto Aplicado", "currency"),
        new("FechaAplicacion", "Fecha Aplicación", "date"),
        new("Estatus", "Estatus", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("FolioFactura", "Folio Factura", "text")
        }
        },
        storedProcedure: "stp_AplicacionCXPaPedidos_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-conceptos-gastos-cxp",
        Title = "Catálogo de Conceptos de Gastos CXP",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Codigo", "Código Concepto", "string"),
        new("Concepto", "Nombre del Concepto", "string"),
        new("Descripcion", "Descripción Operativa", "string"),
        new("CuentaContable", "Cuenta Contable", "string"),
        new("EsDeducible", "Deducible Fiscal", "boolean"),
        new("RequiereXml", "Requiere XML", "boolean"),
        new("Estatus", "Activo", "boolean")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Concepto", "Concepto", "text"),
        new BrowserFilterDto("Codigo", "Código", "text")
        }
        },
        storedProcedure: "stp_ConceptosGastosCXP_Grid"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-separa-cxp-parcialidades",
        Title = "Separación y Prorrateo de CXP",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioFactura", "Folio Factura", "string"),
        new("Parcialidad", "No. Parcialidad", "number"),
        new("Importe", "Importe Parcial", "currency"),
        new("FechaVencimiento", "Vencimiento", "date"),
        new("CentroCostos", "Centro de Costos", "string"),
        new("Estatus", "Estatus Pago", "badge")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioFactura", "Folio Factura", "text"),
        new BrowserFilterDto("CentroCostos", "Centro de Costos", "text")
        }
        },
        storedProcedure: "stp_MuestraDetalle_CXP"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-catalogo-polizas-existentes",
        Title = "Pólizas Contables Emitidas y Conciliadas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "number"),
        new("Serie", "Serie", "string"),
        new("TipoPol", "Tipo", "string"),
        new("Fecha", "Fecha Póliza", "date"),
        new("Concepto", "Concepto General", "string"),
        new("Cargos", "Total Cargos", "currency"),
        new("Abonos", "Total Abonos", "currency"),
        new("ConCuadre", "Cuadrada", "boolean"),
        new("Estatus", "Estatus", "string"),
        new("Beneficiario", "Beneficiario", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("filtro", "Buscar Folio o Concepto", "text"),
        new BrowserFilterDto("TipoPol", "Tipo de Póliza", "text"),
        new BrowserFilterDto("Estatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_CatalogoPolizasExistentes_1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-detalle-polizas",
        Title = "Detalle y Asientos Partidas de Póliza Contable",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("NumMovto", "Renglón", "number"),
        new("Cuenta", "No. Cuenta", "string"),
        new("NombreCuenta", "Descripción Cuenta", "string"),
        new("TipoMovto", "Tipo Movimiento", "string"),
        new("Cargo", "Debe (Cargo)", "currency"),
        new("Abono", "Haber (Abono)", "currency"),
        new("Concepto", "Concepto del Asiento", "string"),
        new("Referencia", "Referencia Bancaria / Factura", "string"),
        new("UUID_CFDI", "UUID Fiscal SAT", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("IdPoliza", "ID de Póliza", "number"),
        new BrowserFilterDto("Cuenta", "Cuenta Contable", "text")
        }
        },
        storedProcedure: "stp_CatalogoPolizasDetalle"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-regenera-poliza",
        Title = "Monitor de Recálculo y Regeneración de Pólizas",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Póliza", "number"),
        new("Folio", "Folio", "number"),
        new("TipoPol", "Tipo", "string"),
        new("Fecha", "Fecha", "date"),
        new("Diferencia", "Descuadre / Diferencia", "currency"),
        new("OrigenModulo", "Módulo Origen", "string"),
        new("RequiereRecalculo", "Requiere Regenerar", "boolean"),
        new("UltimaRevision", "Fecha Auditoría", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
        new BrowserFilterDto("SoloDescuadradas", "Solo Descuadradas", "boolean", DefaultValue: "false")
        }
        },
        storedProcedure: "stp_RegeneraPoliza_GenericoByIdPoliza"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-auxiliar-contable",
        Title = "Auxiliar de Mayor y Movimientos por Cuenta Contable",
        Columns = new List<BrowserColumnDto>
        {
        new("Cuenta", "Cuenta", "string"),
        new("NombreCuenta", "Nombre de Cuenta", "string"),
        new("Fecha", "Fecha Movimiento", "date"),
        new("PolizaFolio", "Póliza", "string"),
        new("Concepto", "Concepto", "string"),
        new("Debe", "Cargos", "currency"),
        new("Haber", "Abonos", "currency"),
        new("SaldoAcumulado", "Saldo Acumulado", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Cuenta", "No. Cuenta Contable", "text"),
        new BrowserFilterDto("FechaInicio", "Fecha Inicio", "date"),
        new BrowserFilterDto("FechaFin", "Fecha Fin", "date")
        }
        },
        storedProcedure: "stp_Contabilidad_AuxiliarCuentas_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-balanza-comprobacion",
        Title = "Balanza de Comprobación Financiera y Analítica",
        Columns = new List<BrowserColumnDto>
        {
        new("Cuenta", "No. Cuenta", "string"),
        new("Nombre", "Nombre de la Cuenta", "string"),
        new("CodAgrupadorSAT", "Código SAT", "string"),
        new("Naturaleza", "Naturaleza", "string"),
        new("SaldoInicial", "Saldo Inicial", "currency"),
        new("TotalCargos", "Debe (Cargos)", "currency"),
        new("TotalAbonos", "Haber (Abonos)", "currency"),
        new("SaldoFinal", "Saldo Final", "currency")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Ejercicio", "Ejercicio Fiscal", "number"),
        new BrowserFilterDto("Periodo", "Periodo (Mes)", "number")
        }
        },
        storedProcedure: "stp_ContabilidadElectronica_Balanza_v3"
        );
    }
}
