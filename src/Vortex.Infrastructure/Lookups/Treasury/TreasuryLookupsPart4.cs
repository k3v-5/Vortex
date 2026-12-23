using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Treasury;

public static class TreasuryLookupsPart4
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-anticipos-gastos-viaje-detalle",
        DisplayName = "Detalle de Anticipos y Gastos de Viaje",
        StoredProcedureName = "stp_Liquidaciones_DepositoDetalle_Bitacora",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "FolioViaje",
        VisibleColumns = new[] { "ID", "FolioViaje", "Concepto", "Monto", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-anticipos",
        DisplayName = "Beneficiarios de Anticipos de Viaje",
        StoredProcedureName = "stp_Beneficiarios_List_v1",
        IdColumn = "IdBeneficiario",
        DescriptionColumn = "NombreBeneficiario",
        CodeColumn = "ClaveBeneficiario",
        VisibleColumns = new[] { "ClaveBeneficiario", "NombreBeneficiario", "RFC", "Banco", "Cuenta" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-bitacora",
        DisplayName = "Anticipos Registrados por Bitácora",
        StoredProcedureName = "stp_LiquidacionesGastos_Bitacora_list",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "ReferenciaViaje",
        VisibleColumns = new[] { "ID", "ReferenciaViaje", "Concepto", "Neto", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-pre-bitacora",
        DisplayName = "Pre-Anticipos Registrados en Pre-Bitácora",
        StoredProcedureName = "stp_PreBitacora_Anticipos_List",
        IdColumn = "ID",
        DescriptionColumn = "Concepto",
        CodeColumn = "FolioPreBitacora",
        VisibleColumns = new[] { "ID", "FolioPreBitacora", "Operador", "Importe", "Fecha" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-proveedores",
        DisplayName = "Anticipos a Proveedores Permisionarios",
        StoredProcedureName = "stp_Anticipo_TesoreriaProveedores_V2",
        IdColumn = "ID",
        DescriptionColumn = "Proveedor",
        CodeColumn = "FolioAnticipo",
        VisibleColumns = new[] { "ID", "FolioAnticipo", "Proveedor", "Importe", "Banco", "Cuenta" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-viaje-revision",
        DisplayName = "Revisión y Auditoría de Anticipos de Viaje",
        StoredProcedureName = "stp_Reporte_AnticiposGastos_Viaje_V3",
        IdColumn = "ID",
        DescriptionColumn = "Operador",
        CodeColumn = "Viaje",
        VisibleColumns = new[] { "ID", "Viaje", "Operador", "TotalAnticipo", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-viaje-revision-monitoreo",
        DisplayName = "Revisión de Anticipos en Monitoreo de Ruta",
        StoredProcedureName = "stp_gastos_SeleccionLayout_Movimientos_4",
        IdColumn = "ID",
        DescriptionColumn = "Operador",
        CodeColumn = "ReferenciaViaje",
        VisibleColumns = new[] { "ID", "ReferenciaViaje", "Operador", "Monto", "FechaMovimiento" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-anticipos-fijos",
        DisplayName = "Tabulador de Anticipos Fijos por Tramo",
        StoredProcedureName = "stp_activosfijos_select",
        IdColumn = "ID",
        DescriptionColumn = "Ruta",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "ID", "Codigo", "Ruta", "MontoFijo", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidaciones-socios",
        DisplayName = "Catálogo de Liquidaciones de Socios Permisionarios",
        StoredProcedureName = "stp_Propietario_ListSocio_v1",
        IdColumn = "id",
        DescriptionColumn = "Socio",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "Folio", "Socio", "RFC", "Estatus", "TotalLiquidado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidacion-aliados",
        DisplayName = "Liquidaciones a Líneas Transportistas Aliadas",
        StoredProcedureName = "stp_liquidacionAliadosList_v3",
        IdColumn = "id",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "id", "Folio", "RazonSocial", "RFC", "ImporteNeto", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-liquidacion-amarradores",
        DisplayName = "Cuadrilla y Personal de Amarradores de Plataforma",
        StoredProcedureName = "stp_Trbajadores_ReciboAmarradores",
        IdColumn = "ID",
        DescriptionColumn = "Trabajador",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Trabajador", "RFC", "Patio", "Turno", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-movimientos-patio-liquidacion",
        DisplayName = "Movimientos Operativos de Patio a Liquidar",
        StoredProcedureName = "stp_SeguimientoMovimientosPatio_select_v2",
        IdColumn = "id",
        DescriptionColumn = "FolioMovimiento",
        CodeColumn = "Patio",
        VisibleColumns = new[] { "id", "FolioMovimiento", "Patio", "TipoMovimiento", "Tractor", "Remolque", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-gastos-liquidaciones-socios",
        DisplayName = "Conceptos de Gasto y Deducción para Socios",
        StoredProcedureName = "stp_TipoGasto_Select_v2",
        IdColumn = "id",
        DescriptionColumn = "Concepto",
        CodeColumn = "ClaveContable",
        VisibleColumns = new[] { "id", "Concepto", "TipoDeduccion", "ClaveContable", "AplicaIVA", "AplicaRetencion" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-periodos-liquidacion-empresa",
        DisplayName = "Periodos de Corte de Liquidación por Empresa",
        StoredProcedureName = "stp_LiquidacionesPeriodos_List",
        IdColumn = "id",
        DescriptionColumn = "DescripcionPeriodo",
        CodeColumn = "CodigoCorte",
        VisibleColumns = new[] { "id", "DescripcionPeriodo", "CodigoCorte", "FechaInicio", "FechaFin", "Cerrado" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-motivos-cancela-desautoriza-liquidacion",
        DisplayName = "Motivos de Cancelación y Desautorización de Liquidación",
        StoredProcedureName = "stp_MotivosCancelacionLiquidacion_List",
        IdColumn = "id",
        DescriptionColumn = "Motivo",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "id", "Codigo", "Motivo", "RequiereEvidencia", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-deposito-detalle",
        DisplayName = "Detalle Analítico de Depósito Bancario",
        StoredProcedureName = "stp_DepositosDetalle_Select",
        IdColumn = "id",
        DescriptionColumn = "RazonDeMovimiento",
        CodeColumn = "Referencia",
        VisibleColumns = new[] { "id", "Referencia", "RazonDeMovimiento", "Importe", "Saldo", "Fecha", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-depositos-bitacora",
        DisplayName = "Depósitos Vinculados a Bitácora de Cobranza",
        StoredProcedureName = "stp_DepositosABitacora_List",
        IdColumn = "id",
        DescriptionColumn = "Observaciones",
        CodeColumn = "Referencia",
        VisibleColumns = new[] { "id", "Referencia", "Importe", "Saldo", "Observaciones", "FechaBanco", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-documentos-depositos",
        DisplayName = "Expediente Digital de Depósitos Bancarios",
        StoredProcedureName = "stp_DocumentosDepositos_List",
        IdColumn = "id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "DocumentType",
        VisibleColumns = new[] { "id", "NombreArchivo", "DocumentType", "FileSizeBytes", "CreatedAtUtc" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-adjuntar-documentos-depositos",
        DisplayName = "Fichas y Comprobantes SPEI por Adjuntar",
        StoredProcedureName = "stp_AdjuntarDocumentosDepositos_Select",
        IdColumn = "id",
        DescriptionColumn = "NombreArchivo",
        CodeColumn = "TipoDocumento",
        VisibleColumns = new[] { "id", "NombreArchivo", "TipoDocumento", "ContentType", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-depositos-directos",
        DisplayName = "Solicitudes de Depósito Directo",
        StoredProcedureName = "stp_SolicitudDepositoDirecto_Pick1_V1",
        IdColumn = "id",
        DescriptionColumn = "BeneficiarioNombre",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "Fecha", "BeneficiarioNombre", "Monto", "concepto", "Estatus" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitud-depositos-directos-completo",
        DisplayName = "Solicitudes de Depósito Directo Avanzado con Póliza",
        StoredProcedureName = "stp_SolicitudDepositoDirectoCompleto_Pick_2",
        IdColumn = "id",
        DescriptionColumn = "BeneficiarioNombre",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "id", "Folio", "Fecha", "BeneficiarioNombre", "BeneficiarioBanco", "BeneficiarioCuentaBanco", "Monto", "Estatus", "idPoliza" },
        RequiresCompanyId = true
        });

    }
}
