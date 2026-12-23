using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Executive;

public static class ExecutiveLookupsPart2
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-periodos-contabilidad",
        DisplayName = "Periodos Contables y Ejercicios Fiscales (PickPeriodosContabilidad)",
        StoredProcedureName = "getPeriodosContables_Saldos",
        IdColumn = "Id",
        DescriptionColumn = "PeriodLockStatus",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "FiscalYear", "FiscalMonth", "PeriodLockStatus", "LockedModulesList" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aux-contable",
        DisplayName = "Auxiliar Contable de Movimientos y Pólizas",
        StoredProcedureName = "stp_Reporte_Auxiliar_Contable_ReporteAuxiliar_v1",
        IdColumn = "Id",
        DescriptionColumn = "Concept",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "EntryDate", "JournalEntryFolio", "Debit", "Credit", "RunningBalance" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-aux-contable-fiscal",
        DisplayName = "Auxiliar Contable Fiscal con Validación CFDI",
        StoredProcedureName = "stp_Reporte_Auxiliar_Contable_ReporteAuxiliarFiscal",
        IdColumn = "Id",
        DescriptionColumn = "Concept",
        CodeColumn = "AccountCode",
        VisibleColumns = new[] { "Id", "AccountCode", "AccountName", "EntryDate", "JournalEntryFolio", "Debit", "Credit", "CfdiUuid" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacora-sin-liquidar",
        DisplayName = "Bitácoras y Órdenes de Viaje Pendientes de Liquidar",
        StoredProcedureName = "stp_BitacorasSinLiquidar_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ClientName",
        CodeColumn = "TripFolio",
        VisibleColumns = new[] { "Id", "TripFolio", "WaybillNumber", "OriginLocation", "DestinationLocation", "ClientName", "LoadedKm", "BaseFreightAmount" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reporte-mtto",
        DisplayName = "Bitácoras e Historial de Mantenimiento",
        StoredProcedureName = "stp_PickReporteMtto_Select",
        IdColumn = "Id",
        DescriptionColumn = "EconomicNumber",
        CodeColumn = "EconomicNumber",
        VisibleColumns = new[] { "Id", "EconomicNumber", "CurrentOdometerKms", "NextServiceTargetKms", "AlertStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-ayuda-danos",
        DisplayName = "Catálogo de Códigos de Daño Automotriz AIAG/VW",
        StoredProcedureName = "stp_Bitacora_ReporteDano_VIN_v1",
        IdColumn = "Id",
        DescriptionColumn = "DamageTypeName",
        CodeColumn = "DamageCode",
        VisibleColumns = new[] { "Id", "DamageCode", "DamageAreaName", "DamageTypeName", "StandardSeverity" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-recibos-amarradores",
        DisplayName = "Recibos de Pago a Amarradores y Maniobras",
        StoredProcedureName = "stp_Amarradores_ReporteRecibos_select",
        IdColumn = "Id",
        DescriptionColumn = "LasherWorkerName",
        CodeColumn = "ReceiptFolio",
        VisibleColumns = new[] { "Id", "ReceiptFolio", "LasherWorkerName", "OperationType", "GrossPayAmount", "NetPayAmount", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-ejecutivos",
        DisplayName = "Beneficiarios con Ejecutivos Comerciales Asignados",
        StoredProcedureName = "stp_BeneficiariosEjecutivos_List",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "TaxId",
        VisibleColumns = new[] { "Id", "TaxId", "LegalName", "CommercialZone", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-orden-pedido-mercancia-internacional",
        DisplayName = "Mercancía de Comercio Exterior y Tránsito Aduanal In-Bond",
        StoredProcedureName = "stp_add_mercanciasExternas_EDI204CHRobinson",
        IdColumn = "Id",
        DescriptionColumn = "DescripcionMercancia",
        CodeColumn = "NumeroPedimento",
        VisibleColumns = new[] { "Id", "NumeroPedimento", "AduanaDespacho", "PatenteAduanal", "RegimenAduanero", "ValorAduanalUsd", "ManifestUuid" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-contabilidad-balanza",
        DisplayName = "Balanza de Comprobación y Emisiones Fiscales",
        StoredProcedureName = "stp_ContabilidadElectronica_Balanza_List",
        IdColumn = "Id",
        DescriptionColumn = "PeriodoEjercicio",
        CodeColumn = "Periodo",
        VisibleColumns = new[] { "Id", "Ejercicio", "Periodo", "TotalCargos", "TotalAbonos", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-seguimiento-bitacora",
        DisplayName = "Bitácoras Activas de Viaje y Seguimiento en Ruta",
        StoredProcedureName = "stp_PickBitacora_Select",
        IdColumn = "Id",
        DescriptionColumn = "AssignmentOrderFolio",
        CodeColumn = "TractorEconomicNumber",
        VisibleColumns = new[] { "Id", "AssignmentOrderFolio", "TractorEconomicNumber", "TrailerEconomicNumber", "DriverFullName", "Origin", "Destination", "CurrentStatus", "CurrentOdometer" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-bitacora-seguimiento",
        DisplayName = "Catálogo de Comentarios Tipificados de Seguimiento",
        StoredProcedureName = "stp_ComentariosBitacora_List",
        IdColumn = "Id",
        DescriptionColumn = "Comentario",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Comentario", "TipoEvento", "EsCritico" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-comentarios-bitacora-seguimiento-v1",
        DisplayName = "Comentarios Estandarizados de Bitácora Operativa",
        StoredProcedureName = "stp_ComentariosBitacora_List_v1",
        IdColumn = "Id",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Id", "Clave", "Descripcion", "Categoria", "AccionRecomendada" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-estatus-bitacora-seguimiento-logistica",
        DisplayName = "Estatus Logísticos de Bitácora y Operación en Ruta",
        StoredProcedureName = "stp_EstatusBitacoraLogistica_List",
        IdColumn = "Id",
        DescriptionColumn = "NombreEstatus",
        CodeColumn = "CodigoEstatus",
        VisibleColumns = new[] { "Id", "CodigoEstatus", "NombreEstatus", "RequiereOdometro", "RequiereTemperatura", "ColorHex" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-viaticos-madrinas",
        DisplayName = "Solicitudes de Viáticos Transporte Nodriza / Madrinas",
        StoredProcedureName = "stp_MuestraReporteSolicitudViaticos",
        IdColumn = "Id",
        DescriptionColumn = "OperadorNombre",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "Id", "Folio", "OperadorNombre", "Unidad", "Ruta", "MontoSolicitado", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-detalle-bitacora",
        DisplayName = "Detalle de Entregas por Distribuidor en Bitácora de Viaje",
        StoredProcedureName = "stp_DistribuidorDetalleBitacora_Pick",
        IdColumn = "ID",
        DescriptionColumn = "Distribuidor",
        CodeColumn = "FolioBitacora",
        VisibleColumns = new[] { "ID", "FolioBitacora", "Distribuidor", "FechaArribo", "EstatusEntrega" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-reporte-detalle-apoyo",
        DisplayName = "Detalle y Desglose de Apoyos Otorgados",
        StoredProcedureName = "stp_Apoyo_Detalle_Pick_v1",
        IdColumn = "idApoyo",
        DescriptionColumn = "beneficiario",
        CodeColumn = "folioApoyo",
        VisibleColumns = new[] { "idApoyo", "folioApoyo", "beneficiario", "montoAprobado", "saldoPendiente", "estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-distribuidor-detalle-bitacora",
        DisplayName = "Puntos de Distribución y Pedidos en Bitácora",
        StoredProcedureName = "stp_pickDistribucionDetalle_select",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "DistributorCode",
        VisibleColumns = new[] { "Id", "DistributorCode", "CustomerName", "DeliverySequence", "DeliveryStatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivo-exepcion-bitacora",
        DisplayName = "Motivos de Excepción y Cancelación de Bitácora",
        StoredProcedureName = "stp_Bitacora_Exepcion_PorId",
        IdColumn = "Id",
        DescriptionColumn = "CancellationReason",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Id", "Code", "CancellationReason", "PenaltyAmount", "IsActive" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-bitacoras-para-liquidar",
        DisplayName = "Bitácoras Concluidas para Liquidación Operativa",
        StoredProcedureName = "stp_bitacoras_para_liquidar",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "UnitEconomicNumber",
        VisibleColumns = new[] { "Id", "Folio", "UnitEconomicNumber", "PrimaryOperatorName", "ScheduledArrivalUtc", "Status" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-relacionar-cargas-bitacoras",
        DisplayName = "Cargas de Diesel para Relacionar a Bitácoras",
        StoredProcedureName = "stp_RelacionarCargasBitacoras_Bitacoras_List_V1",
        IdColumn = "Id",
        DescriptionColumn = "FuelVoucherFolio",
        CodeColumn = "GasStationName",
        VisibleColumns = new[] { "Id", "FuelVoucherFolio", "GasStationName", "Liters", "TotalAmount", "FuelDateUtc" },
        RequiresCompanyId = true
        });

    }
}
