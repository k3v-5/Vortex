using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Common.Fiscal;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Fiscal;
using Vortex.Infrastructure.Storage;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class SatMassiveDownloadTests
{
    [Fact]
    public void FielXmlSigner_SignsEnvelopesWithValidXmlDsig_AndRejectsInvalidKeyPassword()
    {
        var signer = new SatFielXmlSigner();
        string secretPin = Guid.NewGuid().ToString("N");
        var (creds, cert) = CreateEphemeralFielCredentials("VTX900101AAA", secretPin);

        using (cert)
        {
            var badPassCreds = creds with { Password = "wrong-" + Guid.NewGuid().ToString("N") };
            var failedLoad = signer.LoadFiel(badPassCreds);
            failedLoad.IsFailure.Should().BeTrue();
            failedLoad.ErrorCode.Should().Be("FIEL_INVALID_KEY_PASSWORD");

            var loaded = signer.LoadFiel(creds);
            loaded.IsSuccess.Should().BeTrue();
            using (loaded.Value.Certificate)
            using (loaded.Value.PrivateKey)
            {
                string authXml = signer.BuildSignedAuthEnvelope(loaded.Value.Certificate, loaded.Value.PrivateKey, DateTime.UtcNow);
                signer.VerifyXmlSignature(authXml, cert).Should().BeTrue();

                var submitReq = new SatMassiveDownloadSubmitRequest(
                    creds,
                    DateTime.UtcNow.AddDays(-10),
                    DateTime.UtcNow,
                    "METADATA",
                    "RECIBIDOS");
                string solXml = signer.BuildSignedSolicitudEnvelope(loaded.Value.Certificate, loaded.Value.PrivateKey, submitReq, "VTX900101AAA");
                signer.VerifyXmlSignature(solXml, cert).Should().BeTrue();

                string verXml = signer.BuildSignedVerificaEnvelope(loaded.Value.Certificate, loaded.Value.PrivateKey, "REQ-SAT-001", "VTX900101AAA");
                signer.VerifyXmlSignature(verXml, cert).Should().BeTrue();

                string descXml = signer.BuildSignedDescargaEnvelope(loaded.Value.Certificate, loaded.Value.PrivateKey, "PKG-SAT-001", "VTX900101AAA");
                signer.VerifyXmlSignature(descXml, cert).Should().BeTrue();
                signer.VerifyXmlSignature(descXml.Replace("PKG-SAT-001", "PKG-TAMPERED"), cert).Should().BeFalse();
            }
        }
    }

    [Fact]
    public async Task Orchestrator_ExecutesCompleteSatFlow_StoresZipAndXml_UpsertsMetadataIdempotently_AndEnforcesTenantIsolation()
    {
        string dbName = $"SatMassive_{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        await using var db = new VortexDbContext(options);

        string secretPin = Guid.NewGuid().ToString("N");
        var (creds, cert) = CreateEphemeralFielCredentials("VTX900101AAA", secretPin);
        using var _ = cert;

        string satReqId = Guid.NewGuid().ToString("D").ToUpperInvariant();
        string pkgId = $"{satReqId}_01";
        string uuid1 = Guid.NewGuid().ToString("D").ToUpperInvariant();
        string uuid2 = Guid.NewGuid().ToString("D").ToUpperInvariant();
        string wrapToken = "WRAP_TOKEN_" + Guid.NewGuid().ToString("N");

        byte[] zipBytes = BuildMixedSatZip(uuid1, uuid2);
        string zipBase64 = Convert.ToBase64String(zipBytes);

        var observedSoapActions = new List<string>();
        var httpClient = new HttpClient(new StubSoapHandler(req =>
        {
            string action = req.Headers.TryGetValues("SOAPAction", out var vals) ? string.Join("", vals).Trim('"') : string.Empty;
            observedSoapActions.Add(action);

            if (action.EndsWith("Autentica", StringComparison.Ordinal))
            {
                return SoapOk($"<AutenticaResponse xmlns=\"http://DescargaMasivaTerceros.gob.mx\"><AutenticaResult>{wrapToken}</AutenticaResult></AutenticaResponse>");
            }
            if (action.Contains("SolicitaDescarga", StringComparison.Ordinal))
            {
                req.Headers.Authorization.Should().NotBeNull();
                return SoapOk($"<SolicitaDescargaRecibidosResponse xmlns=\"http://DescargaMasivaTerceros.gob.mx\"><SolicitaDescargaRecibidosResult IdSolicitud=\"{satReqId}\" CodEstatus=\"5000\" Mensaje=\"Solicitud Aceptada\" /></SolicitaDescargaRecibidosResponse>");
            }
            if (action.EndsWith("VerificaSolicitudDescarga", StringComparison.Ordinal))
            {
                return SoapOk($"<VerificaSolicitudDescargaResponse xmlns=\"http://DescargaMasivaTerceros.gob.mx\"><VerificaSolicitudDescargaResult CodEstatus=\"5000\" EstadoSolicitud=\"3\" NumeroCFDIs=\"2\" Mensaje=\"Solicitud Aceptada\"><IdsPaquetes>{pkgId}</IdsPaquetes></VerificaSolicitudDescargaResult></VerificaSolicitudDescargaResponse>");
            }
            return SoapOk($"<RespuestaDescargaMasivaTercerosSalida xmlns=\"http://DescargaMasivaTerceros.gob.mx\" CodEstatus=\"5000\" Mensaje=\"Solicitud Aceptada\"><Paquete>{zipBase64}</Paquete></RespuestaDescargaMasivaTercerosSalida>");
        }));

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();
        var signer = new SatFielXmlSigner();
        var soapClient = new SatMassiveDownloadSoapClient(httpClient, signer, config, NullLogger<SatMassiveDownloadSoapClient>.Instance);
        var fileStorage = new InMemoryFileStorageService(NullLogger<InMemoryFileStorageService>.Instance);
        var orchestrator = new SatMassiveDownloadOrchestrator(
            db,
            soapClient,
            new SatMassivePackageParser(),
            fileStorage,
            NullLogger<SatMassiveDownloadOrchestrator>.Instance);

        var submitRes = await orchestrator.SubmitAndTrackAsync(
            companyId: 10,
            new SatMassiveDownloadSubmitRequest(creds, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow, "METADATA", "RECIBIDOS"),
            executedBy: "auditor.fiscal");

        submitRes.IsSuccess.Should().BeTrue();
        submitRes.Value!.RequestSatId.Should().Be(satReqId);
        submitRes.Value.Status.Should().Be("ACEPTADA");

        var verifyRes = await orchestrator.VerifyAndSyncAsync(10, submitRes.Value.Id, creds, "auditor.fiscal");
        verifyRes.IsSuccess.Should().BeTrue();
        verifyRes.Value!.Status.Should().Be("TERMINADA");
        verifyRes.Value.PackagesCount.Should().Be(1);
        verifyRes.Value.PackageIds.Should().Be(pkgId);

        // Otro tenant no debe poder ver ni descargar la solicitud de Empresa 10
        var crossTenant = await orchestrator.VerifyAndSyncAsync(20, submitRes.Value.Id, creds, "attacker");
        crossTenant.IsFailure.Should().BeTrue();
        crossTenant.ErrorCode.Should().Be("SAT_REQUEST_NOT_FOUND");

        var importRes = await orchestrator.DownloadAndImportPackagesAsync(10, submitRes.Value.Id, creds, "auditor.fiscal");
        importRes.IsSuccess.Should().BeTrue();
        importRes.Value!.PackagesDownloaded.Should().Be(1);
        importRes.Value.MetadataRecordsUpserted.Should().Be(2);
        importRes.Value.XmlFilesStored.Should().Be(1);
        importRes.Value.FinalStatus.Should().Be("DESCARGADA");
        importRes.Value.StorageKeys.Should().Contain($"{10}/{satReqId}/{pkgId}.zip");
        importRes.Value.StorageKeys.Should().Contain($"{10}/{satReqId}/xml/{uuid2}.xml");

        // Re-importación idempotente no duplica SatMetadataRecords
        var reimportRes = await orchestrator.DownloadAndImportPackagesAsync(10, submitRes.Value.Id, creds, "auditor.fiscal");
        reimportRes.IsSuccess.Should().BeTrue();
        var storedCount = await db.SatMetadataRecords.CountAsync(m => m.CompanyId == 10);
        storedCount.Should().Be(2);

        observedSoapActions.Should().Contain(a => a.EndsWith("SolicitaDescargaRecibidos", StringComparison.Ordinal));
        observedSoapActions.Should().Contain(a => a.EndsWith("VerificaSolicitudDescarga", StringComparison.Ordinal));
        observedSoapActions.Should().Contain(a => a.EndsWith("Descargar", StringComparison.Ordinal));
    }

    private static (SatFielCredentials Credentials, X509Certificate2 Cert) CreateEphemeralFielCredentials(string rfc, string password)
    {
        using var rsa = RSA.Create(2048);
        var req = new CertificateRequest($"CN={rfc}, OID.2.5.4.45={rfc}", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var cert = req.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));
        byte[] encKey = rsa.ExportEncryptedPkcs8PrivateKey(
            password.AsSpan(),
            new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 1000));

        var creds = new SatFielCredentials(
            Rfc: rfc,
            CerBase64: Convert.ToBase64String(cert.RawData),
            KeyBase64: Convert.ToBase64String(encKey),
            Password: password);
        return (creds, cert);
    }

    private static byte[] BuildMixedSatZip(string uuidMeta, string uuidXml)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            var metaEntry = zip.CreateEntry("metadata.txt");
            using (var sw = new StreamWriter(metaEntry.Open(), Encoding.UTF8))
            {
                sw.WriteLine("Uuid~RfcEmisor~NombreEmisor~RfcReceptor~NombreReceptor~RfcPac~FechaEmision~FechaCertificacionSat~Monto~EfectoComprobante~Estatus~FechaCancelacion");
                sw.WriteLine($"{uuidMeta}~AAA010101AAA~PROVEEDOR UNO~VTX900101AAA~VORTEX LOGISTICS~SWP120101ABC~2026-12-01T10:00:00~2026-12-01T10:01:00~15200.50~I~1~");
            }

            var xmlEntry = zip.CreateEntry($"{uuidXml}.xml");
            using (var sw = new StreamWriter(xmlEntry.Open(), Encoding.UTF8))
            {
                sw.Write(
                    $"<cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" xmlns:tfd=\"http://www.sat.gob.mx/TimbreFiscalDigital\" Serie=\"F\" Folio=\"99\" Fecha=\"2026-12-02T12:00:00\" Moneda=\"MXN\" Total=\"2320.00\" TipoDeComprobante=\"I\">" +
                    "<cfdi:Emisor Rfc=\"BBB020202BBB\" Nombre=\"PROVEEDOR DOS\" RegimenFiscal=\"601\" />" +
                    "<cfdi:Receptor Rfc=\"VTX900101AAA\" Nombre=\"VORTEX LOGISTICS\" />" +
                    "<cfdi:Complemento>" +
                    $"<tfd:TimbreFiscalDigital UUID=\"{uuidXml}\" FechaTimbrado=\"2026-12-02T12:01:00\" RfcProvCertif=\"DIG110101ABC\" />" +
                    "</cfdi:Complemento></cfdi:Comprobante>");
            }
        }
        return ms.ToArray();
    }

    private static HttpResponseMessage SoapOk(string innerBodyXml) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(
            $"<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\"><s:Body>{innerBodyXml}</s:Body></s:Envelope>",
            Encoding.UTF8,
            "text/xml")
    };

    private sealed class StubSoapHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
