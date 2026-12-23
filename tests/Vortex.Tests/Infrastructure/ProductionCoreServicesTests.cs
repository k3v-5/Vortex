using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Common.Communications;
using Vortex.Application.Common.Documents;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Communications;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Documents;
using Vortex.Infrastructure.Fiscal;
using Vortex.Infrastructure.Messaging;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class ProductionCoreServicesTests
{
    [Fact]
    public async Task OutboxProcessor_DispatchesPending_RetriesFailures_AndDeadLettersUnknownTypes()
    {
        string dbName = $"OutboxTest_{Guid.NewGuid()}";
        var failingHandler = new FailingAuditHandler();
        var envMock = new Mock<IHostEnvironment>();
        envMock.Setup(e => e.EnvironmentName).Returns("Testing");

        var services = new ServiceCollection();
        services.AddDbContext<VortexDbContext>(o => o.UseInMemoryDatabase(dbName));
        services.AddScoped<IMessageHandler<DispatchNotificationCommand>, RecordingNotificationHandler>();
        services.AddSingleton<IMessageHandler<RecordSecurityAuditLogCommand>>(failingHandler);
        using var provider = services.BuildServiceProvider();

        using (var seedScope = provider.CreateScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.OutboxMessages.AddRange(
                new OutboxMessage(
                    typeof(DispatchNotificationCommand).FullName!,
                    JsonSerializer.Serialize(new DispatchNotificationCommand(1, 1, "Alerta", "Unidad lista", "Info")),
                    "publish"),
                new OutboxMessage(
                    typeof(RecordSecurityAuditLogCommand).FullName!,
                    JsonSerializer.Serialize(new RecordSecurityAuditLogCommand(1, "u", 1, "TEST", 200, "GET", "/x", null, "d", DateTime.UtcNow)),
                    "publish")
                { RetryCount = OutboxProcessorBackgroundService.MaxRetries - 1 },
                new OutboxMessage("Evil.Unregistered.Command, EvilAssembly", "{}", "publish"));
            await db.SaveChangesAsync();
        }

        var worker = new OutboxProcessorBackgroundService(
            provider.GetRequiredService<IServiceScopeFactory>(),
            envMock.Object,
            NullLogger<OutboxProcessorBackgroundService>.Instance);

        int count = await worker.ProcessPendingBatchAsync();
        count.Should().Be(3);

        using var verifyScope = provider.CreateScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<VortexDbContext>();
        var rows = await verifyDb.OutboxMessages.IgnoreQueryFilters().ToListAsync();

        rows.Should().ContainSingle(r => r.MessageType.EndsWith("DispatchNotificationCommand") && r.Status == "Dispatched" && r.DispatchedAtUtc != null);
        rows.Should().ContainSingle(r => r.MessageType.EndsWith("RecordSecurityAuditLogCommand") && r.Status == "DeadLetter" && r.RetryCount == OutboxProcessorBackgroundService.MaxRetries);
        rows.Should().ContainSingle(r => r.MessageType.StartsWith("Evil.") && r.Status == "DeadLetter");
    }

    [Fact]
    public async Task SmtpEmailSender_ValidatesSecurityAndWritesRealEmlInPickupDirectory()
    {
        var unconfigured = new SmtpEmailSender(new ConfigurationBuilder().Build(), NullLogger<SmtpEmailSender>.Instance);
        var noConfigRes = await unconfigured.SendAsync(new EmailMessage("finanzas@vortex.mx", "CFDI Listo", "<p>Hola</p>"));
        noConfigRes.IsFailure.Should().BeTrue();
        noConfigRes.ErrorCode.Should().Be("EMAIL_SMTP_NOT_CONFIGURED");

        var crlfRes = await unconfigured.SendAsync(new EmailMessage("finanzas@vortex.mx", "Asunto\r\nBcc: atacante@evil.com", "<p>Hola</p>"));
        crlfRes.IsFailure.Should().BeTrue();
        crlfRes.ErrorCode.Should().Be("EMAIL_HEADER_INJECTION");

        string pickupDir = Path.Combine(Path.GetTempPath(), $"vortex-eml-test-{Guid.NewGuid():N}");
        try
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Email:PickupDirectory"] = pickupDir,
                    ["Email:FromAddress"] = "facturacion@vortex.mx"
                }).Build();

            var sender = new SmtpEmailSender(cfg, NullLogger<SmtpEmailSender>.Instance);
            var okRes = await sender.SendAsync(new EmailMessage(
                ToEmail: "cliente@empresa.mx",
                Subject: "Factura A-101 Timbrada",
                BodyHtml: "<h1>CFDI 4.0 Adjunto</h1>",
                Attachments: new[] { new EmailAttachment("CFDI-A101.pdf", Encoding.ASCII.GetBytes("%PDF-1.4\n"), "application/pdf") }));

            okRes.IsSuccess.Should().BeTrue(okRes.Error);
            okRes.Value!.ProviderMode.Should().Be("SpecifiedPickupDirectory");
            okRes.Value.PickupFilePath.Should().NotBeNullOrWhiteSpace();
            File.Exists(okRes.Value.PickupFilePath!).Should().BeTrue();
            string emlText = await File.ReadAllTextAsync(okRes.Value.PickupFilePath!);
            emlText.Should().Contain("Factura A-101 Timbrada").And.Contain("CFDI-A101.pdf");
        }
        finally
        {
            if (Directory.Exists(pickupDir)) Directory.Delete(pickupDir, true);
        }
    }

    [Fact]
    public async Task SatCfdiStatusSoapClient_FormatsSoapEnvelopeAndParsesVigenteWithEfosRisk()
    {
        string? capturedSoapAction = null;
        string? capturedBody = null;
        var handler = new StubHttpMessageHandler((req, body) =>
        {
            capturedSoapAction = req.Headers.TryGetValues("SOAPAction", out var vals) ? string.Join(",", vals) : null;
            capturedBody = body;
            const string soapResp = """
                <s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
                  <s:Body>
                    <ConsultaResponse xmlns="http://tempuri.org/">
                      <ConsultaResult xmlns:a="http://schemas.datacontract.org/2004/07/Sat.Cfdi.Negocio.ConsultaCfdi.Servicio">
                        <a:CodigoEstatus>S - Comprobante obtenido satisfactoriamente.</a:CodigoEstatus>
                        <a:EsCancelable>Cancelable con aceptación</a:EsCancelable>
                        <a:Estado>Vigente</a:Estado>
                        <a:EstatusCancelacion/>
                        <a:ValidacionEFOS>200</a:ValidacionEFOS>
                      </ConsultaResult>
                    </ConsultaResponse>
                  </s:Body>
                </s:Envelope>
                """;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(soapResp, Encoding.UTF8, "text/xml")
            };
        });

        var client = new SatCfdiStatusSoapClient(
            new HttpClient(handler),
            new ConfigurationBuilder().Build(),
            NullLogger<SatCfdiStatusSoapClient>.Instance);

        var invalidUuid = await client.QueryStatusAsync(new SatCfdiStatusRequest("VTX010101XYZ", "XAXX010101000", 100m, "NOT-A-UUID"));
        invalidUuid.IsFailure.Should().BeTrue();
        invalidUuid.ErrorCode.Should().Be("SAT_INVALID_UUID");

        string uuid = "A1B2C3D4-E5F6-4789-A012-1234567890AB";
        var res = await client.QueryStatusAsync(new SatCfdiStatusRequest("A&B010101XYZ", "CLI200202AA1", 15420.5m, uuid));

        res.IsSuccess.Should().BeTrue(res.Error);
        capturedSoapAction.Should().Contain("IConsultaCFDIService/Consulta");
        capturedBody.Should().Contain("?re=A&amp;B010101XYZ&amp;rr=CLI200202AA1&amp;tt=15420.500000&amp;id=" + uuid);
        res.Value!.IsVigente.Should().BeTrue();
        res.Value.IsEfosRisk.Should().BeTrue();
        res.Value.ValidacionEfos.Should().Be("200");
    }

    [Fact]
    public void VortexPdfDocumentService_GeneratesValidMultiPageCfdiAndPayrollPdfs()
    {
        var pdfService = new VortexPdfDocumentService();
        var items = new List<CfdiPdfLineItem>();
        for (int i = 1; i <= 50; i++)
        {
            items.Add(new CfdiPdfLineItem("78101802", 1m, "E48", $"Servicio de flete ruta {i} Monterrey-CDMX", 1000m, 1000m));
        }

        string uuid = Guid.NewGuid().ToString("D").ToUpperInvariant();
        var cfdiRes = pdfService.GenerateCfdiInvoicePdf(new CfdiPdfDocumentRequest(
            Folio: "1005", Serie: "A", IssueDateUtc: DateTime.UtcNow,
            EmitterRfc: "VTX010101XYZ", EmitterName: "Vortex Logística S.A. de C.V.", EmitterTaxRegime: "601", ExpeditionPlace: "64000",
            ReceiverRfc: "CLI200202AA1", ReceiverName: "Cliente Industrial S.A.", ReceiverTaxRegime: "601", CfdiUse: "G03",
            PaymentForm: "03", PaymentMethod: "PUE", Currency: "MXN",
            Subtotal: 50000m, TaxIvaAmount: 8000m, RetentionIvaAmount: 2000m, Total: 56000m,
            Items: items, Uuid: uuid, StampedAtUtc: DateTime.UtcNow,
            SatCertificateNumber: "00001000000504465028", CfdiDigitalStamp: "SELLO_CFD_OK", SatDigitalStamp: "SELLO_SAT_OK",
            SatOriginalString: $"||1.1|{uuid}||", QrVerificationUrl: "https://verificacfdi.facturaelectronica.sat.gob.mx/"));

        cfdiRes.IsSuccess.Should().BeTrue(cfdiRes.Error);
        string pdfText = Encoding.Latin1.GetString(cfdiRes.Value!);
        pdfText.Should().StartWith("%PDF-1.4").And.Contain("/Type /Catalog").And.Contain("xref").And.Contain("%%EOF");
        pdfText.Should().Contain("VTX010101XYZ").And.Contain(uuid).And.Contain("56,000.00 MXN");

        var payrollRes = pdfService.GeneratePayrollReceiptPdf(new PayrollReceiptPdfRequest(
            Folio: "NOM-0088", PeriodLabel: "2026-Q22", PaymentDateUtc: DateTime.UtcNow,
            EmployerRfc: "VTX010101XYZ", EmployerName: "Vortex Logística S.A. de C.V.",
            EmployeeNumber: "OP-102", EmployeeName: "Juan Pérez López", EmployeeRfc: "PELJ850101AA1",
            EmployeeCurp: "PELJ850101HNLPRR01", EmployeeNss: "12345678901",
            TotalPerceptions: 18500m, TotalDeductions: 2300m, NetPay: 16200m,
            Concepts: new[] { new PayrollConceptLine("P", "001", "Sueldo Operador", 18500m, 0m) },
            Uuid: uuid));

        payrollRes.IsSuccess.Should().BeTrue(payrollRes.Error);
        Encoding.Latin1.GetString(payrollRes.Value!).Should().StartWith("%PDF-1.4").And.Contain("16,200.00 MXN");
    }

    private sealed class RecordingNotificationHandler : IMessageHandler<DispatchNotificationCommand>
    {
        public Task HandleAsync(DispatchNotificationCommand message, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class FailingAuditHandler : IMessageHandler<RecordSecurityAuditLogCommand>
    {
        public Task HandleAsync(RecordSecurityAuditLogCommand message, CancellationToken ct = default)
            => throw new InvalidOperationException("Error simulado de persistencia");
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, string, HttpResponseMessage> _responder;
        public StubHttpMessageHandler(Func<HttpRequestMessage, string, HttpResponseMessage> responder) => _responder = responder;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string body = request.Content != null ? await request.Content.ReadAsStringAsync(cancellationToken) : string.Empty;
            return _responder(request, body);
        }
    }
}
