using System;
using System.Collections.Generic;
using Vortex.Domain.Lookups;

namespace Vortex.Infrastructure.Lookups.Billing;

public static class BillingLookupsPart1
{
    public static void Register(LookupRegistrationCallback register)
    {
        register(new LookupDefinition
        {
        Key = "clientes",
        DisplayName = "Clientes Comerciales",
        StoredProcedureName = "stp_Beneficiarios_Filtra9",
        IdColumn = "ID",
        DescriptionColumn = "Razon",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Razon", "RFC", "Alias", "Telefono", "EdoMun" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["C"] = null,
        ["P"] = null,
        ["A"] = null,
        ["AT"] = null,
        ["AL"] = null,
        ["FiltroTipoBeneficiario"] = "C",
        ["Frfc"] = string.Empty,
        ["DeudorDiverso"] = false
        }
        });

        register(new LookupDefinition
        {
        Key = "convenios-venta",
        DisplayName = "Convenios de Venta por Cliente",
        StoredProcedureName = "stp_PickClientesConvenios_Select",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "ID",
        VisibleColumns = new[] { "ID", "Nombre" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["Filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "facturas-cfdi",
        DisplayName = "Facturas CFDI Emitidas",
        StoredProcedureName = "stp_depositosFacturas_List",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "id", "Folio", "Cliente", "Total", "Fecha", "UUID" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "cartas-porte",
        DisplayName = "Complementos Carta Porte",
        StoredProcedureName = "stp_cartaporte_list",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "id", "Folio", "Origen", "Destino", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "empresas-activas",
        DisplayName = "Empresas del Grupo Corporativo",
        StoredProcedureName = "stp_Empresas_List_v1",
        IdColumn = "idEmpresa",
        DescriptionColumn = "RazonSocial",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "idEmpresa", "RazonSocial", "RFC", "NombreCorto", "Estatus" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "liquidaciones-activas",
        DisplayName = "Liquidaciones de Viaje Activas",
        StoredProcedureName = "stp_Liquidacion_List_v4",
        IdColumn = "idLiquidacion",
        DescriptionColumn = "Folio",
        CodeColumn = "Folio",
        VisibleColumns = new[] { "idLiquidacion", "Folio", "Operador", "Unidad", "FechaLiquidacion", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "facturas-pendientes-pago",
        DisplayName = "Facturas con Saldo Pendiente para Complemento REP",
        StoredProcedureName = "stp_banco_FacturasPendientes_Deposito_v1",
        IdColumn = "idFactura",
        DescriptionColumn = "Folio",
        CodeColumn = "UUID",
        VisibleColumns = new[] { "idFactura", "Folio", "Cliente", "Total", "SaldoInsoluto", "FechaEmision" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "clientes-activos-cxc",
        DisplayName = "Catálogo de Clientes y Líneas de Crédito",
        StoredProcedureName = "stp_Beneficiario_Select",
        IdColumn = "ID",
        DescriptionColumn = "Nombre",
        CodeColumn = "RFC",
        VisibleColumns = new[] { "ID", "Codigo", "Nombre", "RFC", "DiasCredito", "ImporteCredito", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "facturas-pendientes-cobro",
        DisplayName = "Facturas Pendientes de Cobro",
        StoredProcedureName = "stp_Facturas_PendientesCobro_List_v1",
        IdColumn = "idFactura",
        DescriptionColumn = "Folio",
        CodeColumn = "Cliente",
        VisibleColumns = new[] { "idFactura", "Folio", "Cliente", "Total", "SaldoPendiente", "DiasVencido" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "custodias-misiones-activas",
        DisplayName = "Misiones de Custodia Satelital y Patrulla Armada",
        StoredProcedureName = "stp_CustodiasSeguridad_Pick_v1",
        IdColumn = "id",
        DescriptionColumn = "Folio",
        CodeColumn = "TipoCustodia",
        VisibleColumns = new[] { "id", "Folio", "TipoCustodia", "Tracto", "Cliente", "CorredorRiesgo", "Estatus" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "facturas-proveedor-pendientes",
        DisplayName = "Facturas de Proveedor Pendientes de Pago (CFDI 4.0)",
        StoredProcedureName = "stp_ComprobanteFiscalProveedores_List",
        IdColumn = "ID",
        DescriptionColumn = "Comprobante",
        CodeColumn = "CFDuuid",
        VisibleColumns = new[] { "ID", "Fecha", "Comprobante", "NombreCliente", "RFCCliente", "Subtotal", "Total", "CFDuuid" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty,
        ["Complemento"] = 0
        }
        });

        register(new LookupDefinition
        {
        Key = "tarifas-rutas-clientes",
        DisplayName = "Tarifario Comercial de Rutas por Cliente",
        StoredProcedureName = "stp_TarifasRutasClientes_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "RouteDescription",
        CodeColumn = "RouteCode",
        VisibleColumns = new[] { "Id", "RouteCode", "RouteDescription", "VehicleConfiguration", "BaseFreightRate", "Currency", "TollsAmount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "citas-muelle-activas",
        DisplayName = "Citas de Muelle y Descarga Programadas",
        StoredProcedureName = "stp_CitasMuelle_Pick_v1",
        IdColumn = "Id",
        DescriptionColumn = "Folio",
        CodeColumn = "VehiclePlates",
        VisibleColumns = new[] { "Id", "Folio", "AppointmentType", "ScheduledStartUtc", "AssignedDockDoor", "VehiclePlates", "DriverName", "Status" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "solicitudes-descarga-sat",
        DisplayName = "Solicitudes de Descarga Masiva SAT",
        StoredProcedureName = "stp_descargaMasiva_getSolicitudesToVerify_v1",
        IdColumn = "Id",
        DescriptionColumn = "RequestSatId",
        CodeColumn = "RequestType",
        VisibleColumns = new[] { "Id", "RequestSatId", "RequestType", "Direction", "Status", "PackagesCount" },
        RequiresCompanyId = true,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

        register(new LookupDefinition
        {
        Key = "estatus-sat-cfdi",
        DisplayName = "Estatus de CFDI ante el SAT",
        StoredProcedureName = "stp_Sat_EstatusCFDI_Pick_v1",
        IdColumn = "Clave",
        DescriptionColumn = "Descripcion",
        CodeColumn = "Clave",
        VisibleColumns = new[] { "Clave", "Descripcion", "RequiereCancelacionAceptacion" },
        RequiresCompanyId = false,
        DefaultParameters = new Dictionary<string, object?>
        {
        ["filtro"] = string.Empty
        }
        });

    }
}
