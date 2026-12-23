using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "aportaciones-caja-ahorro",
        DisplayName = "Aportaciones de Caja de Ahorro",
        StoredProcedureName = "stp_ReporteAportacionesCajadeAhorro_SelectPick",
        IdColumn = "Id",
        DescriptionColumn = "ContributionType",
        CodeColumn = "ContributionFolio",
        VisibleColumns = new[] { "Id", "ContributionFolio", "ContributionType", "ContributionAmount", "ContributionDateUtc", "PaymentModule", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "fondos-caja-chica-activos",
        DisplayName = "Fondos Fijos de Caja Chica Activos",
        StoredProcedureName = "stp_cajachica_list",
        IdColumn = "Id",
        DescriptionColumn = "FundName",
        CodeColumn = "FundCode",
        VisibleColumns = new[] { "Id", "FundCode", "FundName", "CustodianFullName", "AssignedLimitAmount", "CurrentBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "conceptos-gasto-cajachica",
        DisplayName = "Conceptos de Gasto Contables de Caja Chica",
        StoredProcedureName = "stp_ConceptosCajaChica_Select",
        IdColumn = "Id",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "CategoryName", "GeneralLedgerAccount", "MaximumAmountAllowed", "RequiresCfdiProof" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "comprobantes-cajachica-pendientes",
        DisplayName = "Comprobantes y Gastos Pendientes de Reposición",
        StoredProcedureName = "stp_CajaChicaComprobacion_Select",
        IdColumn = "Id",
        DescriptionColumn = "ConceptDescription",
        CodeColumn = "TransactionFolio",
        VisibleColumns = new[] { "Id", "TransactionFolio", "BeneficiaryName", "ConceptDescription", "TotalAmount", "Status", "ProofTicketFolio" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-chica",
        DisplayName = "Selector de Caja Chica (PickCajaChica)",
        StoredProcedureName = "stp_cajachica_list",
        IdColumn = "Id",
        DescriptionColumn = "FundName",
        CodeColumn = "FundCode",
        VisibleColumns = new[] { "Id", "FundCode", "FundName", "CustodianFullName", "AssignedLimitAmount", "CurrentBalance", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-caja-chica-solicitud-autorizacion-reposicion",
        DisplayName = "Solicitudes de Reposición por Autorizar (PickCajaChicaSolicitudAutorizacionReposicion)",
        StoredProcedureName = "stp_CajaChica_Reposicion_Filtro",
        IdColumn = "Id",
        DescriptionColumn = "ReplenishmentFolio",
        CodeColumn = "ReplenishmentFolio",
        VisibleColumns = new[] { "Id", "ReplenishmentFolio", "FundCode", "TotalExpensesCount", "TotalReplenishmentAmount", "Status", "RequestDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencias-movimientos-caja-chica",
        DisplayName = "Evidencias y Adjuntos de Caja Chica (PickEvidenciasMovimientosCajaChica)",
        StoredProcedureName = "stp_CajaChica_Movimientos_Evidencias_Select",
        IdColumn = "Id",
        DescriptionColumn = "FileName",
        CodeColumn = "FileType",
        VisibleColumns = new[] { "Id", "PettyCashTransactionId", "FileName", "FileType", "FileSizeBytes", "DocumentFolio", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-caja-chica",
        DisplayName = "Conceptos de Gasto Autorizados (PickGastosCajaChica)",
        StoredProcedureName = "stp_ConceptosCajaChica_Select",
        IdColumn = "Id",
        DescriptionColumn = "CategoryName",
        CodeColumn = "CategoryCode",
        VisibleColumns = new[] { "Id", "CategoryCode", "CategoryName", "GeneralLedgerAccount", "MaximumAmountAllowed" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-extraordinarios",
        DisplayName = "Gastos Extraordinarios de Ruta",
        StoredProcedureName = "stp_GastosExtraordinarios_Select2",
        IdColumn = "Id",
        DescriptionColumn = "ConceptName",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "ConceptName", "DriverFullName", "Amount", "ExpenseDateUtc", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-conceptos-gastos-extra",
        DisplayName = "Catálogo de Conceptos de Gastos Extraordinarios",
        StoredProcedureName = "stp_Registro_Gastos_Tipo",
        IdColumn = "Id",
        DescriptionColumn = "Name",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "Name", "Category", "RequiresProofFile", "DefaultMaxLimit" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-recibos-gastos-extra",
        DisplayName = "Recibos de Comprobación y Liquidación de Gastos",
        StoredProcedureName = "stp_ReciboGastosExtraordinarios_Pick",
        IdColumn = "Id",
        DescriptionColumn = "DriverFullName",
        CodeColumn = "ReceiptFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "DriverFullName", "TotalExpensesPerception", "NetSettlementAmount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-liquidacion",
        DisplayName = "Viajes y Bitácoras Pendientes de Liquidar",
        StoredProcedureName = "stp_PickBitacoraLiquidacion_v4",
        IdColumn = "Id",
        DescriptionColumn = "AssignmentOrderFolio",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "AssignmentOrderFolio", "RouteOrigin", "RouteDestination", "DistanceKm", "FreightAmount", "DeliveryDateUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-cancela-liquidacion",
        DisplayName = "Catálogo de Motivos de Cancelación / Desautorización",
        StoredProcedureName = "stp_PickMotivoCancelaLiquidacion_v1",
        IdColumn = "Id",
        DescriptionColumn = "ReasonName",
        CodeColumn = "ReasonCode",
        VisibleColumns = new[] { "Id", "ReasonCode", "ReasonName", "RequiresSupervisoryApproval", "IsActive" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-liquidacion",
        DisplayName = "Gastos de Ruta Comprobados para Liquidación",
        StoredProcedureName = "stp_PickLiquidacionGastos_v2",
        IdColumn = "Id",
        DescriptionColumn = "ExpenseCategory",
        CodeColumn = "TicketNumber",
        VisibleColumns = new[] { "Id", "TicketNumber", "ExpenseCategory", "VendorName", "Amount", "IsReimbursable", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-concepto-gastos-cxp",
        DisplayName = "Conceptos de Gastos e Insumos Operativos CxP",
        StoredProcedureName = "stp_Get_ComprobanteFiscal_Conceptos_Proveedor_v40",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "ClaveProdServ",
        VisibleColumns = new[] { "Id", "ClaveProdServ", "Descripcion", "ClaveUnidad" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-contabilidad-polizas",
        DisplayName = "Catálogo de Pólizas Contables Registradas",
        StoredProcedureName = "stp_ContabilidadPoliza_Muestra_6",
        IdColumn = "Id",
        DescriptionColumn = "Concepto",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "TipoPol", "Fecha", "Concepto", "Cargos", "Abonos", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cuentas-contables",
        DisplayName = "Catálogo Maestro de Cuentas Contables y Agrupador SAT",
        StoredProcedureName = "stp_Reporte_BalanzaComprobacion_BuscaCuenta_v2",
        IdColumn = "Id",
        DescriptionColumn = "NombreCuenta",
        CodeColumn = "CuentaContable",
        VisibleColumns = new[] { "Id", "CuentaContable", "NombreCuenta", "Nivel", "Naturaleza", "SatGroupCode", "Afectable" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-cuenta-contable-polizas",
        DisplayName = "Asignación de Cuentas Contables para Pólizas",
        StoredProcedureName = "stp_ContabilidadPolizas_ObtenDetalle_SisOrigen",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Cuenta",
        VisibleColumns = new[] { "Id", "Cuenta", "Nombre", "CentroCosto", "DebeHaber" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-contabilidad",
        DisplayName = "Ejercicios y Periodos Fiscales Contables",
        StoredProcedureName = "stp_PeriodosContabilidad_SelectPoliza",
        IdColumn = "Id",
        DescriptionColumn = "PeriodoDesc",
        CodeColumn = "Ejercicio",
        VisibleColumns = new[] { "Id", "Ejercicio", "Mes", "Estatus", "BancosCerrado", "CxPCerrado", "CxCCerrado" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
