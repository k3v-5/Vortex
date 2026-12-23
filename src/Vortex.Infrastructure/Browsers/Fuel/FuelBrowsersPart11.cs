using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Fuel;

public static class FuelBrowsersPart11
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "repositorio-archivos-multimedia-grid",
        Title = "Repositorio Central de Archivos Multimedia y Evidencias",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("FileCode", "Código Archivo", "string", null, true, "center"),
        new BrowserColumnDto("FileName", "Nombre Archivo", "string", null, true, "left"),
        new BrowserColumnDto("ContentType", "MIME Type", "string", null, true, "center"),
        new BrowserColumnDto("FileSizeBytes", "Tamaño (Bytes)", "number", null, true, "right"),
        new BrowserColumnDto("Category", "Categoría", "string", null, true, "center"),
        new BrowserColumnDto("DestinationEntity", "Módulo Destino", "string", null, true, "center"),
        new BrowserColumnDto("IsCompanyLogo", "Es Logo", "boolean", null, true, "center"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Carga", "date", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre o Código", "text"),
        new BrowserFilterDto("category", "Categoría (LOGO/EVIDENCIA/FTP)", "text")
        }
        },
        storedProcedure: "stp_CargaArchivo"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "tipos-carga-transporte-grid",
        Title = "Clasificación de Tipos de Carga para Despacho de Flete",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Tipo de Carga", "string", null, true, "left"),
        new BrowserColumnDto("SatClaveProdServDefault", "SAT ProdServ", "string", null, true, "center"),
        new BrowserColumnDto("RequiresHazmatEndorsement", "Requiere HAZMAT", "boolean", null, true, "center"),
        new BrowserColumnDto("RequiresTemperatureControl", "Temp. Controlada", "boolean", null, true, "center"),
        new BrowserColumnDto("TargetTemperatureMinCelsius", "Temp Mín (°C)", "number", null, true, "right"),
        new BrowserColumnDto("TargetTemperatureMaxCelsius", "Temp Máx (°C)", "number", null, true, "right"),
        new BrowserColumnDto("RequiresSanitaryWashingCertificate", "Certif. Lavado", "boolean", null, true, "center"),
        new BrowserColumnDto("InsuranceRiskFactor", "Factor Riesgo Seguro", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código o Tipo de Carga", "text")
        }
        },
        storedProcedure: "stp_TipoCarga_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "rendimiento-anio-modelo-grid",
        Title = "Tarifas y Rendimiento Objetivo de Combustible por Año/Modelo",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("ModelCommercialName", "Modelo Vehicular", "string", null, true, "left"),
        new BrowserColumnDto("ModelYear", "Año Modelo", "number", null, true, "center"),
        new BrowserColumnDto("EngineFamily", "Familia Motor", "string", null, true, "left"),
        new BrowserColumnDto("LoadedKmLiterTarget", "Meta Cargado (km/L)", "number", null, true, "right"),
        new BrowserColumnDto("EmptyKmLiterTarget", "Meta Vacío (km/L)", "number", null, true, "right"),
        new BrowserColumnDto("CombinedBaselineKmLiter", "Línea Base Combinada", "number", null, true, "right"),
        new BrowserColumnDto("FuelBonusThresholdKmLiter", "Umbral Bono (km/L)", "number", null, true, "right"),
        new BrowserColumnDto("TariffPerKmChargeMxn", "Tarifa Cobro/Km MXN", "currency", null, true, "right"),
        new BrowserColumnDto("MaxToleratedDeviationPercent", "Tolerancia (%)", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Modelo o Motor", "text")
        }
        },
        storedProcedure: "stp_TarifaRendimientoAnioModelo_List_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "corredores-logisticos-grid",
        Title = "Corredores Logísticos Carreteros de Carga y Cruces Fronterizos",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Code", "Código Corredor", "string", null, true, "center"),
        new BrowserColumnDto("Name", "Nombre del Corredor", "string", null, true, "left"),
        new BrowserColumnDto("OriginHub", "Origen Hub", "string", null, true, "left"),
        new BrowserColumnDto("DestinationHub", "Destino Hub", "string", null, true, "left"),
        new BrowserColumnDto("HighwayClassification", "Tipo Carretera SCT", "string", null, true, "center"),
        new BrowserColumnDto("DistanceKm", "Distancia (km)", "number", null, true, "right"),
        new BrowserColumnDto("EstimatedTollCostMxn", "Casetas Estimadas MXN", "currency", null, true, "right"),
        new BrowserColumnDto("MaxSpeedKmh", "Vel. Máx (km/h)", "number", null, true, "right"),
        new BrowserColumnDto("IsHazmatPermitted", "Permite HAZMAT", "boolean", null, true, "center"),
        new BrowserColumnDto("AllowsDoubleArticulatedFull", "Permite Full", "boolean", null, true, "center"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Código, Nombre o Hub", "text")
        }
        },
        storedProcedure: "stp_Corredor_List"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "boveda-archivos-grid",
        Title = "Bóveda Digital y Repositorio de Archivos Metadata",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("OriginalFileName", "Nombre de Archivo", "string", null, true, "left"),
        new BrowserColumnDto("MimeType", "Tipo MIME", "string", null, true, "center"),
        new BrowserColumnDto("FileSizeBytes", "Tamaño (Bytes)", "number", null, true, "right"),
        new BrowserColumnDto("PurposeCategory", "Categoría / Propósito", "string", null, true, "center"),
        new BrowserColumnDto("UploadedBy", "Subido Por", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha Carga", "date", null, true, "center"),
        new BrowserColumnDto("Sha256Checksum", "Checksum Integridad", "string", null, true, "left")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Nombre Archivo o Propósito", "text")
        }
        },
        storedProcedure: "stp_CargaDeArchivosMetadata_Brw_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "direct-payment-agreements-grid",
        Title = "Convenios de Pago Directo y Líneas de Crédito",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("AgreementFolio", "Folio Convenio", "string", null, true, "center"),
        new BrowserColumnDto("PayorEntityName", "Razón Social Pagadora", "string", null, true, "left"),
        new BrowserColumnDto("AuthorizedCreditLimitMxn", "Límite Crédito ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("CurrentBalanceMxn", "Saldo Utilizado ($)", "number", "0.00", true, "right"),
        new BrowserColumnDto("PaymentTermDays", "Días Crédito", "number", null, true, "right"),
        new BrowserColumnDto("IsActive", "Activo", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Folio o Razón Social", "text")
        }
        },
        storedProcedure: "stp_DirectPaymentAgreements_Browse_v1"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "reporte-almacen-tanques-grid",
        Title = "Monitor de Existencias en Almacén y Niveles de Tanques",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("WarehouseCode", "Código Almacén", "string", null, true, "center"),
        new BrowserColumnDto("WarehouseName", "Almacén / Tanque", "string", null, true, "left"),
        new BrowserColumnDto("ProductCode", "Código Producto", "string", null, true, "center"),
        new BrowserColumnDto("ProductName", "Producto Almacenado", "string", null, true, "left"),
        new BrowserColumnDto("CurrentStock", "Nivel / Existencia", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("Capacity", "Capacidad Total", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("MeasurementUnit", "Unidad", "string", null, true, "center"),
        new BrowserColumnDto("IsLiquidOrBulk", "Granel / Líquido", "boolean", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Almacén o Producto", "text")
        }
        },
        storedProcedure: "stp_AlmacenProducto_list"
        );
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "kilometros-semanales-grid",
        Title = "Bitácora Semanal de Kilómetros Recorridos y Rendimiento Diésel",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("TractorEconomicNumber", "No. Económico", "string", null, true, "center"),
        new BrowserColumnDto("CalendarWeekNumber", "Semana", "number", null, true, "center"),
        new BrowserColumnDto("CalendarYear", "Año", "number", null, true, "center"),
        new BrowserColumnDto("StartOdometerKm", "Km Inicial", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("EndOdometerKm", "Km Final", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("TotalTraveledKm", "Km Recorridos", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("LitersConsumedDiesel", "Litros Diésel", "number", "#,##0.0", true, "right"),
        new BrowserColumnDto("FuelEfficiencyKmPerLiter", "Rendimiento (Km/Lt)", "number", "#,##0.00", true, "right"),
        new BrowserColumnDto("RouteCorridor", "Corredor / Ruta", "string", null, true, "left"),
        new BrowserColumnDto("Status", "Estatus", "string", null, true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por No. Económico o Ruta", "text"),
        new BrowserFilterDto("CalendarYear", "Año Fiscal", "number")
        }
        },
        storedProcedure: "stp_KilometrosSemanales_List"
        );
    }
}
