using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using Vortex.Application.Common.Fiscal;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Fiscal;

/// <summary>
/// Parser seguro para paquetes ZIP entregados por Descarga Masiva SAT (Metadata TXT y CFDI 3.3/4.0 XML).
/// </summary>
public sealed class SatMassivePackageParser
{
    private const int MaxEntries = 50_000;
    private const long MaxTotalUncompressedBytes = 100L * 1024L * 1024L;

    public Result<SatParsedPackageResult> ParseZipPackage(string packageId, byte[] zipBytes)
    {
        if (string.IsNullOrWhiteSpace(packageId))
            return Result<SatParsedPackageResult>.Failure("El identificador de paquete es obligatorio.", "SAT_INVALID_PACKAGE");

        if (zipBytes == null || zipBytes.Length == 0)
            return Result<SatParsedPackageResult>.Failure("El contenido ZIP del paquete SAT está vacío.", "SAT_EMPTY_PACKAGE");

        try
        {
            var metadataItems = new List<MetadataPackageItemDto>();
            var xmlItems = new List<SatDownloadedXmlItemDto>();
            int skipped = 0;
            long totalBytes = 0;

            using var stream = new MemoryStream(zipBytes, writable: false);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);

            if (archive.Entries.Count > MaxEntries)
                return Result<SatParsedPackageResult>.Failure("El paquete ZIP excede el límite seguro de entradas.", "SAT_PACKAGE_TOO_LARGE");

            foreach (var entry in archive.Entries)
            {
                if (entry.Length == 0 || string.IsNullOrWhiteSpace(entry.Name))
                    continue;

                totalBytes += entry.Length;
                if (totalBytes > MaxTotalUncompressedBytes)
                    return Result<SatParsedPackageResult>.Failure("El paquete ZIP excede el límite máximo descomprimido (100 MB).", "SAT_PACKAGE_TOO_LARGE");

                using var entryStream = entry.Open();
                using var reader = new StreamReader(entryStream);
                string content = reader.ReadToEnd();

                if (entry.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    skipped += ParseMetadataTextContent(content, metadataItems);
                }
                else if (entry.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    if (TryParseCfdiXml(entry.Name, content, out var xmlDto))
                        xmlItems.Add(xmlDto!);
                    else
                        skipped++;
                }
                else
                {
                    skipped++;
                }
            }

            string pkgType = xmlItems.Count > 0 && metadataItems.Count == 0 ? "CFDI" : "METADATA";
            return Result<SatParsedPackageResult>.Success(new SatParsedPackageResult(
                PackageId: packageId.Trim(),
                PackageType: pkgType,
                MetadataItems: metadataItems,
                XmlItems: xmlItems,
                SkippedEntries: skipped));
        }
        catch (InvalidDataException ex)
        {
            return Result<SatParsedPackageResult>.Failure($"El paquete '{packageId}' no es un archivo ZIP válido: {ex.Message}", "SAT_CORRUPT_ZIP");
        }
    }

    private static int ParseMetadataTextContent(string content, List<MetadataPackageItemDto> target)
    {
        int skipped = 0;
        using var sr = new StringReader(content);
        string? line;
        while ((line = sr.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var cols = line.Split('~');
            if (cols.Length < 11) continue;
            if (string.Equals(cols[0].Trim(), "Uuid", StringComparison.OrdinalIgnoreCase))
                continue;

            if (!Guid.TryParse(cols[0].Trim(), out var guid))
            {
                skipped++;
                continue;
            }

            DateTime issueDate = ParseSatDate(cols.ElementAtOrDefault(6));
            DateTime certDate = ParseSatDate(cols.ElementAtOrDefault(7), issueDate);
            decimal total = decimal.TryParse(cols.ElementAtOrDefault(8), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
            string rawStatus = (cols.ElementAtOrDefault(10) ?? "1").Trim();
            string satStatus = rawStatus is "0" or "CANCELADO" ? "CANCELADO" : "VIGENTE";
            DateTime? cancelDate = string.IsNullOrWhiteSpace(cols.ElementAtOrDefault(11)) ? null : ParseSatDate(cols[11]);

            target.Add(new MetadataPackageItemDto(
                Uuid: guid.ToString("D").ToUpperInvariant(),
                IssuerRfc: cols[1].Trim().ToUpperInvariant(),
                IssuerName: cols[2].Trim(),
                ReceiverRfc: cols[3].Trim().ToUpperInvariant(),
                ReceiverName: cols[4].Trim(),
                PacRfc: cols[5].Trim().ToUpperInvariant(),
                IssueDateUtc: issueDate,
                CertificationDateUtc: certDate,
                TotalAmount: total,
                VoucherType: string.IsNullOrWhiteSpace(cols[9]) ? "I" : cols[9].Trim().ToUpperInvariant(),
                SatStatus: satStatus,
                CancellationDateUtc: cancelDate,
                CancellationStatus: satStatus == "CANCELADO" ? "Cancelado" : null,
                Currency: "MXN",
                Series: null,
                Folio: null));
        }
        return skipped;
    }

    private static bool TryParseCfdiXml(string fileName, string xmlContent, out SatDownloadedXmlItemDto? item)
    {
        item = null;
        try
        {
            var doc = XDocument.Parse(xmlContent);
            var root = doc.Root;
            if (root == null || root.Name.LocalName != "Comprobante")
                return false;

            var emisor = root.Elements().FirstOrDefault(e => e.Name.LocalName == "Emisor");
            var receptor = root.Elements().FirstOrDefault(e => e.Name.LocalName == "Receptor");
            var tfd = root.Descendants().FirstOrDefault(e => e.Name.LocalName == "TimbreFiscalDigital");

            string rawUuid = tfd?.Attribute("UUID")?.Value ?? tfd?.Attribute("Uuid")?.Value ?? string.Empty;
            if (!Guid.TryParse(rawUuid.Trim(), out var guid))
                return false;

            string uuid = guid.ToString("D").ToUpperInvariant();
            DateTime issueDate = ParseSatDate(root.Attribute("Fecha")?.Value);
            DateTime certDate = ParseSatDate(tfd?.Attribute("FechaTimbrado")?.Value, issueDate);
            decimal total = decimal.TryParse(root.Attribute("Total")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var amt) ? amt : 0m;

            var meta = new MetadataPackageItemDto(
                Uuid: uuid,
                IssuerRfc: (emisor?.Attribute("Rfc")?.Value ?? string.Empty).Trim().ToUpperInvariant(),
                IssuerName: (emisor?.Attribute("Nombre")?.Value ?? string.Empty).Trim(),
                ReceiverRfc: (receptor?.Attribute("Rfc")?.Value ?? string.Empty).Trim().ToUpperInvariant(),
                ReceiverName: (receptor?.Attribute("Nombre")?.Value ?? string.Empty).Trim(),
                PacRfc: (tfd?.Attribute("RfcProvCertif")?.Value ?? string.Empty).Trim().ToUpperInvariant(),
                IssueDateUtc: issueDate,
                CertificationDateUtc: certDate,
                TotalAmount: total,
                VoucherType: (root.Attribute("TipoDeComprobante")?.Value ?? "I").Trim().ToUpperInvariant(),
                SatStatus: "VIGENTE",
                CancellationDateUtc: null,
                CancellationStatus: null,
                Currency: (root.Attribute("Moneda")?.Value ?? "MXN").Trim().ToUpperInvariant(),
                Series: root.Attribute("Serie")?.Value?.Trim(),
                Folio: root.Attribute("Folio")?.Value?.Trim());

            item = new SatDownloadedXmlItemDto(uuid, fileName, xmlContent, meta);
            return true;
        }
        catch (System.Xml.XmlException)
        {
            return false;
        }
    }

    private static DateTime ParseSatDate(string? raw, DateTime? fallback = null)
    {
        if (!string.IsNullOrWhiteSpace(raw) &&
            DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
        {
            return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        }
        return fallback ?? DateTime.UtcNow;
    }
}
