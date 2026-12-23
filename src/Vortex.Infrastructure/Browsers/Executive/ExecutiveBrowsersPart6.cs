using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Executive;

public static class ExecutiveBrowsersPart6
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-centro-costos-obligaciones-patronales",
        Title = "Reporte de Obligaciones Patronales por Centro de Costos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("LiabilityCode", "Obligación Patronal", "string", null, true),
        new BrowserColumnDto("ConceptName", "Concepto Cuota", "string", null, true),
        new BrowserColumnDto("LiabilityType", "Régimen / Tipo", "string", null, true),
        new BrowserColumnDto("RatePercentage", "Porcentaje Cuota", "percentage", "0.00%", true, "right"),
        new BrowserColumnDto("DebitAccount", "Cuenta Cargo", "string", null, true),
        new BrowserColumnDto("CreditAccount", "Cuenta Abono", "string", null, true),
        new BrowserColumnDto("IsFiscal", "Es Fiscal", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("LiabilityType", "Tipo Obligación", "select"),
        new BrowserFilterDto("filtro", "Código o Concepto", "text")
        }
        },
        storedProcedure: "stp_CentroCostosObligacionesPatronales_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-marbetes-ptu",
        Title = "Control Documental y Marbetes de Entrega de PTU",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("MarbeteFolio", "Folio Marbete", "string", null, true),
        new BrowserColumnDto("EmployeeNumber", "Nómina", "string", null, true),
        new BrowserColumnDto("EmployeeFullName", "Trabajador", "string", null, true),
        new BrowserColumnDto("AmountPaid", "Importe Pagado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("PaymentMethod", "Forma Pago", "badge", null, true, "center"),
        new BrowserColumnDto("PhysicalReceiptBatchCode", "Lote Físico", "string", null, true),
        new BrowserColumnDto("BoxArchiveLocation", "Ubicación Archivero", "string", null, true),
        new BrowserColumnDto("IsSigned", "Firmado", "badge", null, true, "center"),
        new BrowserColumnDto("SignedAtUtc", "Fecha Firma", "datetime", "yyyy-MM-dd HH:mm", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Marbete, Nómina o Nombre", "text"),
        new BrowserFilterDto("FiscalYear", "Ejercicio Fiscal", "number")
        }
        },
        storedProcedure: "stp_MarbetesPTU_List"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-cartas-porte",
        Title = "Reporte de Cartas Porte y Pedidos Anexados",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Folio", "Folio CP", "string", null, true, "center"),
        new BrowserColumnDto("TripReferenceFolio", "Pedido / Viaje", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("TotalDistanceKm", "Recorrido Total", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("TotalGrossWeightKg", "Peso (Kg)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("StampingStatus", "Estatus Fiscal", "badge", null, true, "center")
        },
        Filters = new[] { new BrowserFilterDto("TripReferenceFolio", "Pedido / Folio", "text") }
        },
        storedProcedure: "stp_AnexarPedidos_Lista_OpcionMenu_v5"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-danos",
        Title = "Bitácora de Daños y Siniestros en Tránsito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("DamageFolio", "Folio Siniestro", "string", null, true, "center"),
        new BrowserColumnDto("EconomicNumber", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("VehicleVin", "VIN Automotriz", "string", null, true, "center"),
        new BrowserColumnDto("ClientName", "Cliente", "string", null, true),
        new BrowserColumnDto("DamageCodeVw", "Código Daño", "badge", null, true, "center"),
        new BrowserColumnDto("SeverityLevel", "Severidad", "badge", null, true, "center"),
        new BrowserColumnDto("EstimatedRepairCost", "Costo Estimado", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ClaimStatus", "Estado Reclamo", "badge", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio, Eco o VIN", "text"),
        new BrowserFilterDto("ClaimStatus", "Estado", "select")
        }
        },
        storedProcedure: "stp_Bitacora_ReporteDano_VIN_v1"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-liquidacion-aliados",
        Title = "Liquidaciones para Aliados Comerciales y Terceros",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("Folio", "Folio", "string"),
        new("PartnerName", "Aliado Comercial", "string"),
        new("NetPayableAmount", "Monto Liquidado", "currency"),
        new("Status", "Estado", "string"),
        new("SettlementDate", "Fecha", "date")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("PartnerName", "Aliado", "text")
        }
        },
        storedProcedure: "stp_Get_LiquidacionSocioComercial_Bitacoras_v2"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-liquidacion-masiva",
        Title = "Reporte Masivo de Selección para Layouts de Tesorería",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("LayoutFolio", "Folio Layout", "string"),
        new("BankEntity", "Banco", "string"),
        new("SettlementType", "Tipo Dispersión", "string"),
        new("TotalBeneficiariesCount", "Beneficiarios", "number"),
        new("TotalDispersedAmount", "Monto Dispersado", "currency"),
        new("LayoutStatus", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("BankEntity", "Banco", "select")
        }
        },
        storedProcedure: "stp_LiquidacionSocio_SeleccionLayout"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-config-liquidacion-empresa",
        Title = "Configuraciones Corporativas de Liquidación",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("CompanyId", "Empresa", "number"),
        new("DualApprovalThresholdAmount", "Umbral Doble Aprobación", "currency"),
        new("MaxAdvanceAllowedPercentage", "Máximo Anticipos %", "number"),
        new("TreasuryLayoutBankFormat", "Formato Banco", "string")
        },
        Filters = new List<BrowserFilterDto>()
        },
        storedProcedure: "stp_Get_ConceptosLiquidacionSocio"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-reporte-agrupacion-recibos-amarradores",
        Title = "Agrupación de Recibos de Amarradores para Nómina",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("GroupFolio", "Folio Agrupación", "string"),
        new("PeriodStartDate", "Inicio Periodo", "date"),
        new("PeriodEndDate", "Fin Periodo", "date"),
        new("TotalReceiptsCount", "Recibos", "number"),
        new("TotalGrossAmount", "Total Bruto", "currency"),
        new("TotalWithholdingAmount", "Retención Fiscal", "currency"),
        new("TotalGroupAmount", "Monto Total", "currency"),
        new("GroupStatus", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("GroupStatus", "Estado", "select")
        }
        },
        storedProcedure: "stp_Amarradores_AgruparReporteRecibos_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-recibos-amarradores",
        Title = "Bitácora Detallada de Recibos de Amarradores",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("ReceiptFolio", "Folio Recibo", "string"),
        new("LasherWorkerName", "Amarrador", "string"),
        new("OperationType", "Operación", "string"),
        new("VehiclePlates", "Placas", "string"),
        new("EconomicNumber", "Unidad", "string"),
        new("GrossPayAmount", "Importe Bruto", "currency"),
        new("NetPayAmount", "Neto", "currency"),
        new("Status", "Estado", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("Status", "Estado", "select")
        }
        },
        storedProcedure: "stp_Amarradores_ReporteRecibos_select"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "brw-mercancia-internacional-inbond",
        Title = "Tránsitos Aduanales y Mercancía Internacional In-Bond",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID", "number"),
        new("FolioPedido", "Folio Pedido", "string"),
        new("NumeroPedimento", "Pedimento Aduanal", "string"),
        new("Aduana", "Aduana Despacho", "string"),
        new("Patente", "Patente Aduanal", "string"),
        new("Regimen", "Régimen Fiscal", "string"),
        new("PaisOrigen", "País Origen", "string"),
        new("ValorAduanalUsd", "Valor Decl. USD", "currency"),
        new("ManifestUuid", "Folio ACE / FAST", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioPedido", "Folio Pedido", "text"),
        new BrowserFilterDto("NumeroPedimento", "Pedimento", "text")
        }
        },
        storedProcedure: "stp_add_mercanciasExternas_EDI204CHRobinson"
        );
        registerBrowser(new BrowserMetadataDto
        {
        Key = "detalle-seguimiento-bitacora",
        Title = "Inspección Analítica de Registros de Bitácora y Horas de Tránsito",
        Columns = new List<BrowserColumnDto>
        {
        new("Id", "ID Registro", "number"),
        new("FolioAsignacion", "Asignación", "string"),
        new("Tracto", "Tractocamión", "string"),
        new("Operador", "Operador Asignado", "string"),
        new("HorasManejo", "Horas de Conducción", "number"),
        new("HorasDescanso", "Horas de Descanso", "number"),
        new("HorasCarga", "Horas en Carga/Descarga", "number"),
        new("KmRecorridos", "Km Totales", "number"),
        new("EstatusCumplimiento", "Cumplimiento Horas de Servicio", "string")
        },
        Filters = new List<BrowserFilterDto>
        {
        new BrowserFilterDto("FolioAsignacion", "Folio de Asignación", "string"),
        new BrowserFilterDto("Operador", "Nombre del Operador", "string")
        }
        },
        storedProcedure: "stp_DetalleSeguimientoBitacora_Select"
        );
    }
}
