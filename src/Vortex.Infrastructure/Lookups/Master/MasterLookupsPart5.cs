using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart5
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "pick-periodo-balanza-comprobacion",
        DisplayName = "Periodos Oficiales para Balanza SAT Anexo 24",
        StoredProcedureName = "stp_PeriodoBalanzaComprobacion_List",
        IdColumn = "Id",
        DescriptionColumn = "MesNombre",
        CodeColumn = "PeriodoFiscal",
        VisibleColumns = new[] { "Id", "Ejercicio", "Mes", "MesNombre", "TipoBalanza", "EstatusEnvioSat" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-permisionarios",
        DisplayName = "Catálogo de Permisionarios y Propietarios Terceros",
        StoredProcedureName = "stp_pickPermisionarios_List",
        IdColumn = "idPropietario",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "idPropietario", "Codigo", "RazonSocial", "RFC", "PermisoSCT", "Telefono", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-propietarios",
        DisplayName = "Selector Maestro de Propietarios de Unidades",
        StoredProcedureName = "stp_Propietarios_List_v2",
        IdColumn = "idPropietario",
        DescriptionColumn = "NombreCompleto",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "idPropietario", "Clave", "NombreCompleto", "RFC", "TipoPersona", "Activo" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-beneficiarios-permisionarios",
        DisplayName = "Beneficiarios de Pago de Fletes y Anticipos a Permisionarios",
        StoredProcedureName = "stp_Beneficiario_Permisionarios_List",
        IdColumn = "idBeneficiario",
        DescriptionColumn = "NombreBeneficiario",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "idBeneficiario", "NombreBeneficiario", "RFC", "Banco", "Clabe" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-formatos-inspeccion",
        DisplayName = "Formatos y Criterios Oficiales de Inspección Físico-Mecánica-SCT",
        StoredProcedureName = "stp_FormatosInspeccion_List",
        IdColumn = "idFormato",
        DescriptionColumn = "NombreFormato",
        CodeColumn = "CodigoFormato",
        VisibleColumns = new[] { "idFormato", "CodigoFormato", "NombreFormato", "TipoVehiculo", "PuntosChecklist", "EsNom068Oficial", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-inspecciones-fisicomecanicas",
        DisplayName = "Dictámenes Periciales Físico-Mecánicos SCT",
        StoredProcedureName = "stp_InspeccionesFisicoMecanicas_List",
        IdColumn = "idInspeccion",
        DescriptionColumn = "FolioInspeccion",
        CodeColumn = "NumeroEconomico",
        VisibleColumns = new[] { "idInspeccion", "FolioInspeccion", "NumeroEconomico", "Placas", "Inspector", "ResultadoGlobal", "AptoCircular", "Vigencia" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-puntos-checklist-nom068",
        DisplayName = "54 Puntos Críticos Físico-Mecánica-SCT por Componente",
        StoredProcedureName = "stp_PuntosChecklistNom068_List",
        IdColumn = "idPuntoChecklist",
        DescriptionColumn = "NombreComponente",
        CodeColumn = "CategoriaComponente",
        VisibleColumns = new[] { "idPuntoChecklist", "NumeroPunto", "CategoriaComponente", "NombreComponente", "Especificacion", "SeveridadDefecto" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-accesorios-inspeccion",
        DisplayName = "Accesorios y Equipo de Seguridad para Inspección",
        StoredProcedureName = "stp_AccesoriosInspeccion_List",
        IdColumn = "idAccesorio",
        DescriptionColumn = "DescripcionAccesorio",
        CodeColumn = "CodigoAccesorio",
        VisibleColumns = new[] { "idAccesorio", "CodigoAccesorio", "DescripcionAccesorio", "Categoria", "ObligatorioSct", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-danos-evidencia-inspeccion",
        DisplayName = "Evidencias Fotográficas y Registro de Daños de Inspección",
        StoredProcedureName = "stp_EvidenciasDanosInspeccion_List",
        IdColumn = "idDanioEvidencia",
        DescriptionColumn = "ReferenciaComponente",
        CodeColumn = "TipoDanio",
        VisibleColumns = new[] { "idDanioEvidencia", "ReferenciaComponente", "TipoDanio", "Posicion", "EsCritico", "UrlFoto" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-ordenes-externas",
        DisplayName = "Órdenes de Mantenimiento Externo en Agencias Autorizadas",
        StoredProcedureName = "stp_Seguimiento_Mtto_Externo",
        IdColumn = "idOrdenExterna",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idOrdenExterna", "Folio", "idProveedor", "NombreProveedor", "MontoPresupuestado", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viaticos-solicitudes",
        DisplayName = "Solicitudes de Viáticos y Anticipos en Ruta",
        StoredProcedureName = "stp_Viaticos_Solicitudes_Pick",
        IdColumn = "idViatico",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idViatico", "Folio", "Operador", "Unidad", "MontoAutorizado", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-viaticos-madrinas",
        DisplayName = "Viáticos Especializados de Madrinas y Nodrizas",
        StoredProcedureName = "stp_Viaticos_Madrinas_Pick",
        IdColumn = "idViatico",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idViatico", "Folio", "MadrinaNo", "Operador", "Ruta", "Monto" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-comprobacion-viaticos-cxp",
        DisplayName = "Facturas de Proveedores para Comprobación CxP",
        StoredProcedureName = "stp_ComprobacionViaticosCXP_Pick",
        IdColumn = "idFactura",
        DescriptionColumn = "FolioFactura",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "idFactura", "UUID", "FolioFactura", "ProveedorRFC", "ProveedorNombre", "Total" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-solicitudes-viaticos-unir",
        DisplayName = "Solicitudes de Viáticos Complementarias a Unificar",
        StoredProcedureName = "stp_SolicitudesViaticos_Unir_Pick",
        IdColumn = "idViatico",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idViatico", "Folio", "Operador", "MontoSolicitado", "FechaSalida" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-soporte-entrega-adjuntos",
        DisplayName = "Expedientes POD y Soportes de Entrega de Viaje",
        StoredProcedureName = "stp_SoporteEntregaAdjuntos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "AssignmentOrderFolio",
        VisibleColumns = new[] { "Id", "Folio", "AssignmentOrderFolio", "CustomerName", "DeliveryDestinationCity", "Status", "IsLiberatedForBilling" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-tipos-evidencia-entrega",
        DisplayName = "Tipos Normativos de Evidencia POD",
        StoredProcedureName = "stp_TiposEvidenciaEntrega_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Nombre",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "Nombre" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-discrepancias-entrega",
        DisplayName = "Actas de Discrepancia, Faltantes y Mermas",
        StoredProcedureName = "stp_DiscrepanciasEntrega_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "DiscrepancyNotes",
        CodeColumn = "ProductSku",
        VisibleColumns = new[] { "Id", "DiscrepancyType", "ProductSku", "ShortageQuantity", "EstimatedLossAmount", "IsResolved" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-antiguedad-saldos",
        DisplayName = "Rangos y Buckets de Antigüedad de Saldos",
        StoredProcedureName = "stp_RangosAntiguedadSaldos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "NombreRango",
        CodeColumn = "Codigo",
        VisibleColumns = new[] { "Id", "Codigo", "NombreRango", "DiasMinimo", "DiasMaximo" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-instituciones-bancarias",
        DisplayName = "Catálogo Institucional de Bancos SAT / Banxico",
        StoredProcedureName = "stp_InstitucionesBancarias_Pick_v1",
        IdColumn = "Code",
        DescriptionColumn = "BankName",
        CodeColumn = "Code",
        VisibleColumns = new[] { "Code", "BankName", "ShortName", "Rfc" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

        register(new LookupDefinition
        {
        Key = "pick-extractos-bancarios-lotes",
        DisplayName = "Lotes de Extractos Electrónicos Importados",
        StoredProcedureName = "stp_BankStatementBatches_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "BatchFolio",
        CodeColumn = "BankAccountAlias",
        VisibleColumns = new[] { "Id", "BatchFolio", "BankAccountAlias", "PeriodYear", "PeriodMonth", "StatementClosingBalance", "TotalItemsCount", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?> { ["filtro"] = string.Empty }
        });

    }
}
