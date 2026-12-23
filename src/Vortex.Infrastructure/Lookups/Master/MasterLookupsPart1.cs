using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Master;

public static class MasterLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "sublineas-negocio",
        DisplayName = "Sub-líneas de Negocio",
        StoredProcedureName = "stp_SubLineasNegocio_List_v1",
        IdColumn = "idSubLinea",
        DescriptionColumn = "nombreSubLinea",
        CodeColumn = "nombreLinea",
        VisibleColumns = new[] { "idSubLinea", "nombreSubLinea", "nombreLinea", "NombrePropietario" },
        RequiresCompanyId = true
        });

        register(new LookupDefinition
        {
        Key = "tipos-orden-mtto",
        DisplayName = "Tipos de Orden de Mantenimiento",
        StoredProcedureName = "stp_TipoOrdenMtto_List",
        IdColumn = "clave",
        DescriptionColumn = "nombre",
        CodeColumn = "clave",
        VisibleColumns = new[] { "clave", "nombre" },
        RequiresCompanyId = false
        });

        register(new LookupDefinition
        {
        Key = "departamentos",
        DisplayName = "Departamentos de la Empresa",
        StoredProcedureName = "stp_Departamentos_List",
        IdColumn = "idDepartamento",
        DescriptionColumn = "NombreDepartamento",
        CodeColumn = "idDepartamento",
        VisibleColumns = new[] { "idDepartamento", "NombreDepartamento" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "aseguradoras-catalog",
        DisplayName = "Compañías Aseguradoras Autorizadas",
        StoredProcedureName = "stp_Aseguradoras_List_v1",
        IdColumn = "idAseguradora",
        DescriptionColumn = "NombreAseguradora",
        CodeColumn = "idAseguradora",
        VisibleColumns = new[] { "idAseguradora", "NombreAseguradora", "TelefonoSiniestros" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "formas-pago-sat",
        DisplayName = "Formas de Pago SAT (Catálogo c_FormaPago)",
        StoredProcedureName = "stp_CatFormasPago_List",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Descripcion", "Bancarizado" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cruces-transfer-activos",
        DisplayName = "Cruces Fronterizos Transfer / Drayage",
        StoredProcedureName = "stp_MovimientosTransfer_List_v1",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "TipoMovimiento",
        VisibleColumns = new[] { "id", "Folio", "TipoMovimiento", "Tracto", "Operador", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "puentes-internacionales",
        DisplayName = "Puertos de Entrada y Puentes Internacionales",
        StoredProcedureName = "stp_CatPuentesInternacionales_List",
        IdColumn = "Clave",
        DescriptionColumn = "Nombre",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Nombre", "CiudadAduana", "TipoCruce" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "protocolos-paro-motor",
        DisplayName = "Historial de Comandos de Paro de Motor Remoto",
        StoredProcedureName = "stp_ParoMotor_Historial_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "MotivoDisparo",
        VisibleColumns = new[] { "id", "Folio", "Tracto", "MotivoDisparo", "SolicitadoPor", "VelocidadEjecucion", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "periodos-conciliacion-activos",
        DisplayName = "Expedientes de Conciliación Bancaria Mensual",
        StoredProcedureName = "stp_PeriodosConciliacion_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "Period",
        VisibleColumns = new[] { "Id", "Folio", "BankAccountAlias", "Period", "Status", "Difference" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "extractos-bancarios-pendientes",
        DisplayName = "Movimientos de Extracto Bancario Pendientes de Conciliar",
        StoredProcedureName = "stp_ExtractosPendientes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "ConceptOrReference",
        CodeColumn = "TrackingKeyOrCheckNumber",
        VisibleColumns = new[] { "Id", "ValueDateUtc", "ConceptOrReference", "Amount", "FlowType", "TrackingKeyOrCheckNumber", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "flujo-efectivo-conceptos",
        DisplayName = "Conceptos de Flujo de Caja e Ingresos/Egresos",
        StoredProcedureName = "stp_FlujoConceptos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Category",
        CodeColumn = "FlowType",
        VisibleColumns = new[] { "Id", "Category", "Description", "FlowType", "CertaintyLevel" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "activos-fijos-activos",
        DisplayName = "Catálogo de Activos Fijos Vigentes",
        StoredProcedureName = "stp_ActivosFijos_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Description",
        CodeColumn = "AssetCode",
        VisibleColumns = new[] { "Id", "AssetCode", "Description", "AssetType", "OriginalAcquisitionCost", "CurrentBookValue", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "convenios-venta-activos",
        DisplayName = "Convenios Comerciales de Venta Vigentes",
        StoredProcedureName = "stp_ConveniosVenta_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "CustomerName",
        CodeColumn = "AgreementFolio",
        VisibleColumns = new[] { "Id", "AgreementFolio", "CustomerName", "Currency", "CreditDays", "AgreementType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "muelles-descarga-disponibles",
        DisplayName = "Muelles y Bahías de Descarga para Citas",
        StoredProcedureName = "stp_MuellesDescarga_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "SpotCode",
        CodeColumn = "Zone",
        VisibleColumns = new[] { "Id", "SpotCode", "Zone", "SpotType", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "listas-negras-sat",
        DisplayName = "Listas Negras del SAT (Art. 69 y 69-B CFF)",
        StoredProcedureName = "stp_Sat_ListasNegras_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "LegalName",
        CodeColumn = "Rfc",
        VisibleColumns = new[] { "Id", "Rfc", "LegalName", "ListType", "TaxpayerSituation", "DofPublicationDateUtc" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "alertas-torre-control",
        DisplayName = "Alertas Activas de la Torre de Control Logística",
        StoredProcedureName = "stp_ControlTowerAlerts_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Title",
        CodeColumn = "AlertCode",
        VisibleColumns = new[] { "Id", "AlertCode", "Title", "Category", "Severity", "TriggeredAtUtc" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
