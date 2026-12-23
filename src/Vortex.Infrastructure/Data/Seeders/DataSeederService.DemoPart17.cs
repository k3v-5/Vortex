using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart17Async(CancellationToken cancellationToken)
    {

        var satReq1 = new SatDownloadRequest
        {
            Id = 1,
            CompanyId = 1,
            RequestSatId = "4B8E1D92-7E81-499D-B128-892404FA1011",
            RequestType = "METADATA",
            Direction = "RECIBIDOS",
            StartDateUtc = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc),
            IssuerRfc = string.Empty,
            ReceiverRfc = "VTX901201XX1",
            Status = "TERMINADA",
            SatStatusCode = 3,
            SatStatusMessage = "Paquete de metadatos generado y descargado exitosamente.",
            PackagesCount = 1,
            PackageIds = "PKG-SAT-202610-01",
            CreatedBy = "AUDITOR_FISCAL",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        var satReq2 = new SatDownloadRequest
        {
            Id = 2,
            CompanyId = 2,
            RequestSatId = "9C3A2B11-4F55-4D12-9A88-123456789ABC",
            RequestType = "METADATA",
            Direction = "RECIBIDOS",
            StartDateUtc = new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 10, 31, 23, 59, 59, DateTimeKind.Utc),
            IssuerRfc = string.Empty,
            ReceiverRfc = "RAI901201XX2",
            Status = "TERMINADA",
            SatStatusCode = 3,
            SatStatusMessage = "Descarga de metadatos Seguridad completada.",
            PackagesCount = 1,
            PackageIds = "PKG-SAT-202610-02",
            CreatedBy = "OFICIAL_CUMPLIMIENTO",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        _context.SatDownloadRequests.AddRange(satReq1, satReq2);


        var meta1 = new SatMetadataRecord
        {
            Id = 1,
            CompanyId = 1,
            DownloadRequestId = 1,
            Uuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            IssuerRfc = "CPE010515XX1",
            IssuerName = "COMBUTEC SA DE CV",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            PacRfc = "SAT970701NN3",
            IssueDateUtc = new DateTime(2026, 10, 5, 10, 30, 0, DateTimeKind.Utc),
            CertificationDateUtc = new DateTime(2026, 10, 5, 10, 32, 0, DateTimeKind.Utc),
            TotalAmount = 45240.00m,
            VoucherType = "I",
            SatStatus = "VIGENTE",
            Currency = "MXN",
            Series = "COMB",
            Folio = "8912",
            CreatedBy = "WS_SAT_SYNC"
        };

        var meta2 = new SatMetadataRecord
        {
            Id = 2,
            CompanyId = 1,
            DownloadRequestId = 1,
            Uuid = "B2C3D4E5-F6A7-8901-BCDE-F12345678901",
            IssuerRfc = "REF120405YY2",
            IssuerName = "REFACCIONES DIESEL MONTERREY SA DE CV",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            PacRfc = "SAT970701NN3",
            IssueDateUtc = new DateTime(2026, 10, 6, 14, 15, 0, DateTimeKind.Utc),
            CertificationDateUtc = new DateTime(2026, 10, 6, 14, 16, 0, DateTimeKind.Utc),
            TotalAmount = 18500.00m,
            VoucherType = "I",
            SatStatus = "CANCELADO",
            CancellationDateUtc = new DateTime(2026, 10, 8, 9, 0, 0, DateTimeKind.Utc),
            CancellationStatus = "Cancelable con aceptación",
            Currency = "MXN",
            Series = "FAC",
            Folio = "4401",
            CreatedBy = "WS_SAT_SYNC"
        };

        var meta3 = new SatMetadataRecord
        {
            Id = 3,
            CompanyId = 1,
            DownloadRequestId = 1,
            Uuid = "C3D4E5F6-A7B8-9012-CDEF-123456789012",
            IssuerRfc = "MCO1508209F2",
            IssuerName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            PacRfc = "PAC090214XX8",
            IssueDateUtc = new DateTime(2026, 10, 10, 11, 0, 0, DateTimeKind.Utc),
            CertificationDateUtc = new DateTime(2026, 10, 10, 11, 2, 0, DateTimeKind.Utc),
            TotalAmount = 35000.00m,
            VoucherType = "I",
            SatStatus = "VIGENTE",
            Currency = "MXN",
            Series = "MAT",
            Folio = "120",
            CreatedBy = "WS_SAT_SYNC"
        };

        var meta4 = new SatMetadataRecord
        {
            Id = 4,
            CompanyId = 1,
            DownloadRequestId = 1,
            Uuid = "D4E5F6A7-B8C9-0123-DEFA-234567890123",
            IssuerRfc = "LUB980211ZZ3",
            IssuerName = "LUBRICANTES SINTETICOS DE LA HUASTECA",
            ReceiverRfc = "VTX901201XX1",
            ReceiverName = "TRANSPORTES DEL NORTE SA DE CV",
            PacRfc = "SAT970701NN3",
            IssueDateUtc = new DateTime(2026, 10, 12, 16, 45, 0, DateTimeKind.Utc),
            CertificationDateUtc = new DateTime(2026, 10, 12, 16, 46, 0, DateTimeKind.Utc),
            TotalAmount = 8120.00m,
            VoucherType = "I",
            SatStatus = "VIGENTE",
            Currency = "MXN",
            Series = "LUB",
            Folio = "705",
            CreatedBy = "WS_SAT_SYNC"
        };

        var meta5 = new SatMetadataRecord
        {
            Id = 5,
            CompanyId = 2,
            DownloadRequestId = 2,
            Uuid = "E5F6A7B8-C9D0-1234-EFAB-345678901234",
            IssuerRfc = "SEG050918AA4",
            IssuerName = "SEGUROS Y FIANZAS DE CARGA INTERNACIONAL",
            ReceiverRfc = "RAI901201XX2",
            ReceiverName = "VORTEX LOGISTICS SAPI DE CV",
            PacRfc = "SAT970701NN3",
            IssueDateUtc = new DateTime(2026, 10, 8, 9, 30, 0, DateTimeKind.Utc),
            CertificationDateUtc = new DateTime(2026, 10, 8, 9, 31, 0, DateTimeKind.Utc),
            TotalAmount = 12450.50m,
            VoucherType = "I",
            SatStatus = "VIGENTE",
            Currency = "MXN",
            Series = "POL",
            Folio = "99401",
            CreatedBy = "WS_SAT_SYNC"
        };

        _context.SatMetadataRecords.AddRange(meta1, meta2, meta3, meta4, meta5);


        var bl1 = new SatBlacklistRecord
        {
            Id = 1,
            Rfc = "MCO1508209F2",
            LegalName = "MATERIALES Y CONSTRUCCIONES EFOS SA",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "DEFINITIVO",
            OfficialNoticeNumberPresumed = "500-05-2024-11892",
            NoticeDatePresumedUtc = new DateTime(2024, 11, 10, 0, 0, 0, DateTimeKind.Utc),
            OfficialNoticeNumberDefinitive = "500-05-2025-04510",
            NoticeDateDefinitiveUtc = new DateTime(2025, 5, 12, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationDateUtc = new DateTime(2025, 6, 15, 0, 0, 0, DateTimeKind.Utc),
            SatPortalPublicationDateUtc = new DateTime(2025, 6, 10, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationUrl = "https://dof.gob.mx/nota_detalle.php?codigo=5712890",
            IsActiveRisk = true,
            CreatedBy = "SAT_DOF_ROBOT"
        };

        var bl2 = new SatBlacklistRecord
        {
            Id = 2,
            Rfc = "CON1704128A3",
            LegalName = "CONSULTORIA Y LOGISTICA SIMULADA SC",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "PRESUNTO",
            OfficialNoticeNumberPresumed = "500-05-2026-08102",
            NoticeDatePresumedUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationDateUtc = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            SatPortalPublicationDateUtc = new DateTime(2026, 8, 28, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationUrl = "https://dof.gob.mx/nota_detalle.php?codigo=5810234",
            IsActiveRisk = true,
            CreatedBy = "SAT_DOF_ROBOT"
        };

        var bl3 = new SatBlacklistRecord
        {
            Id = 3,
            Rfc = "TRA1209117H4",
            LegalName = "TRANSPORTES DEL BAJIO REAL SA DE CV",
            ListType = "ART_69B_EFOS",
            TaxpayerSituation = "DESVIRTUADO",
            OfficialNoticeNumberPresumed = "500-05-2024-03110",
            NoticeDatePresumedUtc = new DateTime(2024, 3, 5, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationDateUtc = new DateTime(2025, 11, 20, 0, 0, 0, DateTimeKind.Utc),
            SatPortalPublicationDateUtc = new DateTime(2025, 11, 15, 0, 0, 0, DateTimeKind.Utc),
            LegalClearanceFileNumber = "SAT-JUR-2026-0911",
            DofPublicationUrl = "https://dof.gob.mx/nota_detalle.php?codigo=5760199",
            IsActiveRisk = false,
            CreatedBy = "SAT_DOF_ROBOT"
        };

        var bl4 = new SatBlacklistRecord
        {
            Id = 4,
            Rfc = "LOG080315PP9",
            LegalName = "LOGISTICA INEXISTENTE DEL PACIFICO SA",
            ListType = "ART_69_NO_LOCALIZADOS",
            TaxpayerSituation = "DEFINITIVO",
            OfficialNoticeNumberDefinitive = "500-04-2026-00122",
            NoticeDateDefinitiveUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            DofPublicationDateUtc = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc),
            SatPortalPublicationDateUtc = new DateTime(2026, 4, 5, 0, 0, 0, DateTimeKind.Utc),
            IsActiveRisk = true,
            CreatedBy = "SAT_DOF_ROBOT"
        };

        _context.SatBlacklistRecords.AddRange(bl1, bl2, bl3, bl4);
    }
}
