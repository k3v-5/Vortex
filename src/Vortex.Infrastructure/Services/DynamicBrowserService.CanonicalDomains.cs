using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Services;

public partial class DynamicBrowserService
{
    private static void RegisterCanonicalDomainBrowsers(Action<BrowserMetadataDto, string> register)
    {
        register(new BrowserMetadataDto
        {
            Key = "unidades-flota-grid",
            Title = "Catálogo de Unidades y Equipo Motriz",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("EconomicNumber", "No. Económico", "string", null, true, "center"),
                new BrowserColumnDto("Plate", "Placas", "string", null, true, "center"),
                new BrowserColumnDto("Vin", "VIN", "string", null, true, "center"),
                new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
                new BrowserColumnDto("ModelYear", "Año", "number", null, true, "center"),
                new BrowserColumnDto("UnitType", "Tipo", "string", null, true, "center"),
                new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("EconomicNumber", "No. Económico", "text"),
                new BrowserFilterDto("Plate", "Placas", "text"),
                new BrowserFilterDto("Status", "Estatus", "select", DefaultValue: "TODOS")
            }
        }, "usp_Fleet_Unit_List");

        register(new BrowserMetadataDto
        {
            Key = "empresas-corporativo-grid",
            Title = "Empresas del Grupo Corporativo",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("CompanyCode", "Clave", "string", null, true, "center"),
                new BrowserColumnDto("BusinessName", "Razón Social", "string", null, true, "left"),
                new BrowserColumnDto("TradeName", "Nombre Comercial", "string", null, true, "left"),
                new BrowserColumnDto("Rfc", "RFC", "string", null, true, "center"),
                new BrowserColumnDto("EnvironmentType", "Ambiente", "string", null, true, "center"),
                new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("Rfc", "RFC", "text")
            }
        }, "usp_Master_Company_List");

        register(new BrowserMetadataDto
        {
            Key = "reglas-negocio-empresa-grid",
            Title = "Reglas de Negocio por Empresa",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("RuleKey", "Clave de Regla", "string", null, true, "left"),
                new BrowserColumnDto("RuleValue", "Valor Configurado", "string", null, true, "left"),
                new BrowserColumnDto("IsActive", "Activa", "boolean", null, true, "center"),
                new BrowserColumnDto("UpdatedAtUtc", "Actualizado", "date", "yyyy-MM-dd HH:mm", true, "center"),
                new BrowserColumnDto("UpdatedBy", "Modificado Por", "string", null, true, "left")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Buscar Clave o Valor", "text"),
                new BrowserFilterDto("RuleKey", "Clave", "text")
            }
        }, "usp_Master_TenantBusinessRule_List");

        register(new BrowserMetadataDto
        {
            Key = "activos-llantas-grid",
            Title = "Inventario y Ciclo de Vida de Llantas",
            AllowExport = true,
            Columns = new[]
            {
                new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
                new BrowserColumnDto("TireCode", "Código Llanta", "string", null, true, "center"),
                new BrowserColumnDto("SerialNumber", "No. Serie / DOT", "string", null, true, "center"),
                new BrowserColumnDto("Brand", "Marca", "string", null, true, "left"),
                new BrowserColumnDto("Model", "Modelo", "string", null, true, "left"),
                new BrowserColumnDto("Size", "Medida", "string", null, true, "center"),
                new BrowserColumnDto("CurrentUnitNumber", "Unidad", "string", null, true, "center"),
                new BrowserColumnDto("AxlePosition", "Posición", "string", null, true, "center"),
                new BrowserColumnDto("CurrentTreadDepthMm", "Dibujo (mm)", "number", "0.0", true, "right"),
                new BrowserColumnDto("ConditionStatus", "Condición", "string", null, true, "center")
            },
            Filters = new[]
            {
                new BrowserFilterDto("filtro", "Búsqueda Rápida", "text"),
                new BrowserFilterDto("TireCode", "Código", "text"),
                new BrowserFilterDto("ConditionStatus", "Condición", "select", DefaultValue: "TODOS")
            }
        }, "usp_Fleet_TireAsset_List");
    }
}
