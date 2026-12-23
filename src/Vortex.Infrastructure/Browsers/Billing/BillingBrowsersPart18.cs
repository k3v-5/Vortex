using System;
using Vortex.Application.Features.Browsers.DTOs;

namespace Vortex.Infrastructure.Browsers.Billing;

public static class BillingBrowsersPart18
{
    public static void Register(BrowserRegistrationCallback registerBrowser)
    {
        registerBrowser(metadata: new BrowserMetadataDto
        {
        Key = "subir-facturas-cfdi-grid",
        Title = "Historial de Paquetes y Lotes de Ingestión Masiva de XML CFDI",
        AllowExport = true,
        Columns = new[]
        {
        new BrowserColumnDto("Id", "ID", "number", null, true, "center"),
        new BrowserColumnDto("BatchFolio", "Folio Lote", "string", null, true, "center"),
        new BrowserColumnDto("BatchType", "Tipo Comprobante", "string", null, true, "center"),
        new BrowserColumnDto("PackageFileName", "Archivo ZIP / XML", "string", null, true, "left"),
        new BrowserColumnDto("TotalFilesCount", "Total Archivos", "number", null, true, "center"),
        new BrowserColumnDto("ValidFilesCount", "Archivos Válidos", "number", null, true, "center"),
        new BrowserColumnDto("RejectedFilesCount", "Rechazados", "number", null, true, "center"),
        new BrowserColumnDto("TotalBatchAmount", "Monto Total Lote", "currency", "$#,##0.00", true, "right"),
        new BrowserColumnDto("ProcessingStatus", "Estatus Procesamiento", "string", null, true, "center"),
        new BrowserColumnDto("CreatedAtUtc", "Fecha de Carga", "datetime", "{0:yyyy-MM-dd HH:mm}", true, "center")
        },
        Filters = new[]
        {
        new BrowserFilterDto("filtro", "Buscar por Folio o Archivo", "text"),
        new BrowserFilterDto("BatchType", "Tipo de Lote", "text"),
        new BrowserFilterDto("ProcessingStatus", "Estatus", "text")
        }
        },
        storedProcedure: "stp_SubirFacturasIngreso_List"
        );
    }
}
