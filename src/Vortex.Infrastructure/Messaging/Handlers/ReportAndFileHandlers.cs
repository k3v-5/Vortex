using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Documents;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Application.Common.Storage;
using Vortex.Application.Observability;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging.Handlers;

/// <summary>
/// Generates report artifacts (PDF/CSV/JSON), stores them in IFileStorageService, and updates AsyncReportExecutionRequest.
/// </summary>
public sealed class GenerateReportHandler : IMessageHandler<GenerateReportCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<GenerateReportHandler> _logger;

    public GenerateReportHandler(IServiceProvider serviceProvider, ILogger<GenerateReportHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(GenerateReportCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
        var pdfService = scope.ServiceProvider.GetService<IPdfDocumentService>();
        var storage = scope.ServiceProvider.GetService<IFileStorageService>();

        AsyncReportExecutionRequest? requestRow = null;
        try
        {
            if (message.ReportId > 0)
            {
                requestRow = await db.AsyncReportExecutionRequests
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(r => r.Id == message.ReportId && !r.IsDeleted, ct);
            }

            if (requestRow == null)
            {
                requestRow = new AsyncReportExecutionRequest
                {
                    CompanyId = message.CompanyId > 0 ? message.CompanyId : 1,
                    RequestFolio = $"ASYNC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Math.Abs(message.ReportId)}",
                    ReportIdentifier = message.ReportCode,
                    ReportTitle = message.ReportCode,
                    RequestedByUsername = message.RequestedByUserId.ToString(),
                    RequestParametersJson = JsonSerializer.Serialize(message.Parameters ?? new Dictionary<string, string>()),
                    DesiredFormat = message.Format.ToUpperInvariant(),
                    Status = "PROCESANDO",
                    ProgressPercent = 10,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = message.RequestedByUserId.ToString()
                };
                db.AsyncReportExecutionRequests.Add(requestRow);
            }
            else
            {
                requestRow.Status = "PROCESANDO";
                requestRow.ProgressPercent = 10;
                requestRow.UpdatedAtUtc = DateTime.UtcNow;
            }
            await db.SaveChangesAsync(ct);

            (byte[] contentBytes, string contentType, string ext) = BuildReportPayload(message, pdfService);
            string objectKey = $"{requestRow.CompanyId}/reports/{SanitizeToken(message.ReportCode)}_{requestRow.Id}_{DateTime.UtcNow:yyyyMMddHHmmss}.{ext}";
            string outputUrl = $"/api/v1/storage/reports/{objectKey}";

            if (storage != null)
            {
                using var ms = new MemoryStream(contentBytes, writable: false);
                var upload = await storage.UploadAsync("reports", objectKey, ms, contentType, ct: ct);
                outputUrl = upload.LocationUrl;
            }

            sw.Stop();
            requestRow.Status = "COMPLETADO";
            requestRow.ProgressPercent = 100;
            requestRow.TotalRowsProcessed = Math.Max(1, message.Parameters?.Count ?? 1);
            requestRow.FileSizeBytes = contentBytes.Length;
            requestRow.OutputFileUrl = outputUrl;
            requestRow.ExecutionDurationMs = (long)sw.Elapsed.TotalMilliseconds;
            requestRow.CompletedAtUtc = DateTime.UtcNow;
            requestRow.ErrorDetails = null;
            requestRow.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);

            VortexMetrics.RecordMessageHandled("generate_report", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            if (requestRow != null)
            {
                requestRow.Status = "ERROR";
                requestRow.ErrorDetails = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;
                requestRow.ExecutionDurationMs = (long)sw.Elapsed.TotalMilliseconds;
                requestRow.UpdatedAtUtc = DateTime.UtcNow;
                await db.SaveChangesAsync(CancellationToken.None);
            }

            VortexMetrics.RecordMessageHandled("generate_report", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to generate report {ReportCode}.", message.ReportCode);
            throw;
        }
    }

    private static (byte[] Content, string ContentType, string Extension) BuildReportPayload(
        GenerateReportCommand message,
        IPdfDocumentService? pdfService)
    {
        string fmt = (message.Format ?? "CSV").Trim().ToUpperInvariant();
        var parameters = message.Parameters ?? new Dictionary<string, string>();
        var rows = parameters.Count > 0
            ? parameters.Select(kvp => (IReadOnlyList<string>)new[] { kvp.Key, kvp.Value }).ToList()
            : new List<IReadOnlyList<string>> { new[] { "ReportCode", message.ReportCode } };

        if (fmt == "PDF" && pdfService != null)
        {
            var pdfRes = pdfService.GenerateTabularReportPdf(new TabularReportPdfRequest(
                Title: $"Reporte {message.ReportCode}",
                Subtitle: $"Empresa #{message.CompanyId} | Usuario #{message.RequestedByUserId}",
                CompanyName: $"Empresa {message.CompanyId}",
                Headers: new[] { "Parámetro", "Valor" },
                Rows: rows,
                FooterNote: $"Generado UTC {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}"));

            if (pdfRes.IsSuccess && pdfRes.Value != null)
            {
                return (pdfRes.Value, "application/pdf", "pdf");
            }
        }

        if (fmt == "JSON")
        {
            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(new
            {
                message.ReportId,
                message.CompanyId,
                message.ReportCode,
                message.RequestedByUserId,
                GeneratedAtUtc = DateTime.UtcNow,
                Parameters = parameters
            });
            return (jsonBytes, "application/json", "json");
        }

        var sb = new StringBuilder();
        sb.AppendLine("Parametro,Valor");
        foreach (var row in rows)
        {
            sb.AppendLine($"\"{EscapeCsv(row[0])}\",\"{EscapeCsv(row[1])}\"");
        }
        return (Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "csv");
    }

    private static string EscapeCsv(string v) => v.Replace("\"", "\"\"");

    private static string SanitizeToken(string raw)
        => string.IsNullOrWhiteSpace(raw) ? "report" : new string(raw.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
}

/// <summary>
/// Persists operational/system notifications into ControlTowerAlerts for real-time retrieval.
/// </summary>
public sealed class DispatchNotificationHandler : IMessageHandler<DispatchNotificationCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DispatchNotificationHandler> _logger;

    public DispatchNotificationHandler(IServiceProvider serviceProvider, ILogger<DispatchNotificationHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(DispatchNotificationCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var alert = new ControlTowerAlert
            {
                CompanyId = message.CompanyId > 0 ? message.CompanyId : 1,
                AlertCode = $"NOTIF_{DateTime.UtcNow:yyyyMMddHHmmss}",
                Title = message.Title,
                Description = string.IsNullOrWhiteSpace(message.TargetUrl)
                    ? message.Message
                    : $"{message.Message} ({message.TargetUrl})",
                Category = "NOTIFICACION",
                Severity = string.IsNullOrWhiteSpace(message.Severity) ? "INFO" : message.Severity.ToUpperInvariant(),
                RelatedEntity = "User",
                RelatedEntityId = message.UserId.ToString(),
                TriggeredAtUtc = DateTime.UtcNow,
                IsResolved = false,
                ActionTaken = message.TargetUrl ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = message.UserId.ToString()
            };

            db.ControlTowerAlerts.Add(alert);
            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("notification", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("notification", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to dispatch notification to User {UserId}.", message.UserId);
            throw;
        }
    }
}

/// <summary>
/// Verifies uploaded file integrity (SHA-256 against storage) and persists DigitalEvidenceAttachment metadata.
/// </summary>
public sealed class ProcessUploadedFileHandler : IMessageHandler<ProcessUploadedFileCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProcessUploadedFileHandler> _logger;

    public ProcessUploadedFileHandler(IServiceProvider serviceProvider, ILogger<ProcessUploadedFileHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(ProcessUploadedFileCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var storage = scope.ServiceProvider.GetService<IFileStorageService>();

            long verifiedSize = message.SizeBytes;
            string verifiedHash = message.Sha256Hash;

            if (storage != null)
            {
                using var stream = await storage.DownloadAsync(message.Bucket, message.ObjectKey, ct);
                if (stream != null)
                {
                    using var sha = SHA256.Create();
                    var buffer = new byte[81920];
                    long total = 0;
                    int read;
                    while ((read = await stream.ReadAsync(buffer, ct)) > 0)
                    {
                        sha.TransformBlock(buffer, 0, read, null, 0);
                        total += read;
                    }
                    sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                    string actualHash = Convert.ToHexString(sha.Hash!).ToLowerInvariant();

                    if (!string.IsNullOrWhiteSpace(message.Sha256Hash) &&
                        !string.Equals(actualHash, message.Sha256Hash.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Integridad comprometida para {message.Bucket}/{message.ObjectKey}: SHA-256 esperado '{message.Sha256Hash}', real '{actualHash}'.");
                    }

                    verifiedSize = total;
                    verifiedHash = actualHash;
                }
            }

            int companyId = ResolveCompanyIdFromKey(message.ObjectKey);
            string fileName = Path.GetFileName(message.ObjectKey);
            string ext = Path.GetExtension(fileName);

            db.DigitalEvidenceAttachments.Add(new DigitalEvidenceAttachment
            {
                CompanyId = companyId,
                ModuleName = message.Bucket,
                AssociatedRecordFolio = message.ObjectKey,
                FileName = fileName,
                FileExtension = ext,
                FileSizeBytes = verifiedSize,
                MimeType = string.IsNullOrWhiteSpace(message.ContentType) ? "application/octet-stream" : message.ContentType,
                StorageRelativePath = $"{message.Bucket}/{message.ObjectKey}",
                Sha256Hash = verifiedHash,
                DocumentCategory = "ARCHIVO_CARGADO",
                UploadedByUserId = "SYSTEM",
                Status = "VERIFICADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });

            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("process_file", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("process_file", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to process uploaded file {Bucket}/{ObjectKey}.", message.Bucket, message.ObjectKey);
            throw;
        }
    }

    private static int ResolveCompanyIdFromKey(string objectKey)
    {
        if (string.IsNullOrWhiteSpace(objectKey)) return 1;
        int slash = objectKey.IndexOf('/');
        return slash > 0 && int.TryParse(objectKey[..slash], out int cid) && cid > 0 ? cid : 1;
    }
}

/// <summary>
/// Persists operational/application error incidents into OperationalIncidentReports.
/// </summary>
public sealed class RecordErrorIncidentHandler : IMessageHandler<RecordErrorIncidentCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RecordErrorIncidentHandler> _logger;

    public RecordErrorIncidentHandler(IServiceProvider serviceProvider, ILogger<RecordErrorIncidentHandler> logger)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(RecordErrorIncidentCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            string severity = (message.StatusCode ?? 500) >= 500 ? "CRITICA" : "ALTA";
            string description = $"{message.Title} | Ruta: {message.Route ?? "N/A"} | HTTP: {message.StatusCode?.ToString() ?? "N/A"}";
            string stack = message.StackTrace ?? string.Empty;

            db.OperationalIncidentReports.Add(new OperationalIncidentReport
            {
                CompanyId = message.CompanyId is > 0 ? message.CompanyId.Value : 1,
                IncidentFolio = message.IncidentKey,
                IncidentType = message.ErrorType,
                SeverityLevel = severity,
                Description = description.Length > 1000 ? description[..1000] : description,
                ImmediateActionTaken = stack.Length > 1000 ? stack[..1000] : stack,
                LocationCorridor = message.Route ?? string.Empty,
                ReportedByUserId = message.UserId?.ToString() ?? "SYSTEM",
                IncidentDateUtc = DateTime.UtcNow,
                Status = "REGISTRADA",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = message.UserId?.ToString() ?? "SYSTEM"
            });

            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("error_incident", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("error_incident", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to record error incident {IncidentKey}.", message.IncidentKey);
            throw;
        }
    }
}
