using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-solicitud-depositos",
        DisplayName = "Solicitudes de Depósitos y Viáticos Operativos",
        StoredProcedureName = "stp_Solicitud_Viaticos_Select_v1",
        IdColumn = "id",
        DescriptionColumn = "Operador",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "Operador", "MontoSolicitado", "FechaSolicitud", "Estatus", "idViaje" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-depositos-directos",
        DisplayName = "Beneficiarios de Depósitos Directos",
        StoredProcedureName = "stp_Beneficiarios_SolicitudDepositoDirecto_Global_Filtra_2_v1",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "Nombre", "RFC", "Banco", "Cuenta", "Clabe", "TipoBeneficiario" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-depositos",
        DisplayName = "Catálogo General de Beneficiarios de Depósitos Bancarios",
        StoredProcedureName = "stp_Beneficiarios_Filtra_TodasLasColumnas_v3",
        IdColumn = "id",
        DescriptionColumn = "Beneficiario",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "Beneficiario", "RFC", "Banco", "NumCuenta", "ClabeInterbancaria", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-depositos-reembolso",
        DisplayName = "Solicitudes de Depósito por Reembolso de Ruta",
        StoredProcedureName = "stp_SolicitudDepositosReembolso_Pick_V3",
        IdColumn = "id",
        DescriptionColumn = "Trabajador",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "Trabajador", "FechaSolicitud", "MontoReembolso", "Comentario", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-convenio-depositos-banco",
        DisplayName = "Convenios de Depósitos Bancarios",
        StoredProcedureName = "stp_Get_ConvenioDepositosBanco",
        IdColumn = "id",
        DescriptionColumn = "NombreConvenio",
        CodeColumn = "NumeroConvenio",
        VisibleColumns = new[] { "id", "NumeroConvenio", "NombreConvenio", "Banco", "CuentaDispersora", "Clabe", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas-gasto",
        DisplayName = "Casetas Imputables a Gastos de Viaje",
        StoredProcedureName = "stp_casetasgasto_List",
        IdColumn = "id",
        DescriptionColumn = "NombreCaseta",
        CodeColumn = "NoEconomico",
        VisibleColumns = new[] { "id", "NoEconomico", "NombreCaseta", "FechaCruce", "Importe", "Operador", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-agrega-casetas-liquidacion",
        DisplayName = "Casetas Disponibles para Anexar a Liquidación",
        StoredProcedureName = "stp_CasetasLiquidacion_List_v1",
        IdColumn = "id",
        DescriptionColumn = "Caseta",
        CodeColumn = "FolioViaje",
        VisibleColumns = new[] { "id", "FolioViaje", "Caseta", "FechaCruce", "Carril", "ImporteDebitado", "Operador", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas-conciliadas-liquidacion",
        DisplayName = "Casetas Conciliadas en Bitácora de Liquidación",
        StoredProcedureName = "stp_MuestraCasetasConciliadasBitacora_List",
        IdColumn = "id",
        DescriptionColumn = "Caseta",
        CodeColumn = "TagNumber",
        VisibleColumns = new[] { "id", "TagNumber", "Caseta", "FechaCruce", "ImporteCobrado", "ImporteConciliado", "Diferencia", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-casetas-gasto-agregar-directo",
        DisplayName = "Asignación Directa de Casetas a Gastos de Ruta",
        StoredProcedureName = "stp_casetasgasto_agregardirecto_List",
        IdColumn = "id",
        DescriptionColumn = "NombreCaseta",
        CodeColumn = "CodigoCaseta",
        VisibleColumns = new[] { "id", "CodigoCaseta", "NombreCaseta", "TramoCarretero", "ImporteSugerido", "TipoCruce" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-caja",
        DisplayName = "Selector de Accesorios de Cajas y Semirremolques",
        StoredProcedureName = "stp_GetAll_AccesoriosCaja",
        IdColumn = "id",
        DescriptionColumn = "Nombre",
        CodeColumn = "id",
        VisibleColumns = new[] { "id", "Nombre", "EsLuz", "Ubicacion", "Observaciones", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiario-depositos",
        DisplayName = "Beneficiarios y Clientes de Depósitos Bancarios",
        StoredProcedureName = "stp_Beneficiario_Depositos_List_v1",
        IdColumn = "id",
        DescriptionColumn = "NombreBeneficiario",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "RFC", "NombreBeneficiario", "CuentaBancaria", "ClabeInterbancaria", "Banco", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiario-depositos-directos",
        DisplayName = "Clientes para Dispersión y Depósito Directo",
        StoredProcedureName = "stp_Beneficiario_DepositosDirectos_List_v1",
        IdColumn = "id",
        DescriptionColumn = "NombreBeneficiario",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "RFC", "NombreBeneficiario", "CuentaBancaria", "Moneda", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-terceros-convenio",
        DisplayName = "Depósitos de Terceros bajo Convenio Comercial",
        StoredProcedureName = "stp_DepositoTercerosConvenio_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "NombreTercero",
        CodeColumn = "ConvenioFolio",
        VisibleColumns = new[] { "id", "ConvenioFolio", "NombreTercero", "FechaDeposito", "ImporteTotal", "SaldoDisponible", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-depositos-a-bitacora",
        DisplayName = "Depósitos para Conciliación con Bitácora de Tráfico y Caja",
        StoredProcedureName = "stp_DepositosABitacora_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "Concepto",
        CodeColumn = "ReferenciaSpei",
        VisibleColumns = new[] { "id", "ReferenciaSpei", "FechaDeposito", "ImporteTotal", "BancoNombre", "Conciliado", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-evidencia-movimientos-cajas-extranjeras",
        DisplayName = "Evidencias de Remolques Extranjeros (PickEvidenciaMovimientosCajasExtranjeras)",
        StoredProcedureName = "stp_EvidenciaCajasExtranjeras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "PhotographicEvidenceUrl",
        CodeColumn = "SpecificComponent",
        VisibleColumns = new[] { "Id", "TrailerInterchangeRecordId", "SpecificComponent", "PhotographicEvidenceUrl", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-linea-caja",
        DisplayName = "Líneas de Remolques y Cajas (PickLineaCaja)",
        StoredProcedureName = "stp_LineaCaja_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LineName",
        CodeColumn = "ScacCode",
        VisibleColumns = new[] { "Id", "LineCode", "LineName", "ScacCode", "Country", "FreeDaysAllowed", "DefaultDailyPerDiemUsd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja",
        DisplayName = "Movimientos de Remolques en Patio (PickMovimientosCaja)",
        StoredProcedureName = "stp_MovimientosCaja_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "MovementFolio",
        CodeColumn = "TrailerNumber",
        VisibleColumns = new[] { "Id", "MovementFolio", "TrailerNumber", "MovementType", "SourceYardLocation", "DestinationYardLocation", "MovementDateUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-pedido-cajas-extranjeras",
        DisplayName = "Asignación de Cajas Extranjeras a Pedidos (PickPedidoCajasExtranjeras)",
        StoredProcedureName = "stp_PedidoCajasExtranjeras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "MovementFolio",
        VisibleColumns = new[] { "Id", "MovementFolio", "TrailerNumber", "RelatedOrderFolio", "DestinationYardLocation" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja-extranjera",
        DisplayName = "Movimientos Activos de Cajas Extranjeras (pickMovimientosCajaExtranjera)",
        StoredProcedureName = "stp_MovimientosCajaExtranjera_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "MovementFolio",
        VisibleColumns = new[] { "Id", "MovementFolio", "TrailerNumber", "MovementType", "DaysInYard", "DemurrageStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-caja-extranjera-larmont",
        DisplayName = "Movimientos Convenio Internacional (pickMovimientosCajaExtranjeraLARMONT)",
        StoredProcedureName = "stp_MovimientosCajaExtranjeraLarmont_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "TrailerNumber",
        CodeColumn = "MovementFolio",
        VisibleColumns = new[] { "Id", "MovementFolio", "TrailerNumber", "DestinationYardLocation", "DemurrageDays", "TotalDemurrageAmountUsd" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contab-electronica-cuentas",
        DisplayName = "Envíos de Catálogo de Cuentas XML 1.3 SAT (PickContabilidadElectronicaCuentas)",
        StoredProcedureName = "usp_Accounting_SatCuentasXml_List",
        IdColumn = "Id",
        DescriptionColumn = "SubmissionFolio",
        CodeColumn = "Rfc",
        VisibleColumns = new[] { "Id", "SubmissionFolio", "Rfc", "FiscalYear", "FiscalMonth", "TotalAccountsOrPolicies", "Status" },
        RequiresCompanyId = true
        });

    }
}
