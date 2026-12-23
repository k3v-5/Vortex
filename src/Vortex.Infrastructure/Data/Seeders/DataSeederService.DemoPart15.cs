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
    private async Task SeedDemoPart15Async(CancellationToken cancellationToken)
    {

        var evid1 = new VendorEvidenceType
        {
            Id = 1,
            CompanyId = 1,
            Name = "POD_FIRMADO",
            Description = "Comprobante de Entrega Firmado y Sellado por Destinatario",
            IsMandatoryForPayment = true,
            AllowedExtensions = ".pdf,.jpg,.png",
            IsActive = true
        };

        var evid2 = new VendorEvidenceType
        {
            Id = 2,
            CompanyId = 1,
            Name = "SELLO_CASETA",
            Description = "Sello Físico o Digital de Caseta de Patio",
            IsMandatoryForPayment = true,
            AllowedExtensions = ".pdf,.jpg",
            IsActive = true
        };

        var evid3 = new VendorEvidenceType
        {
            Id = 3,
            CompanyId = 1,
            Name = "REPORTE_FOTOGRAFICO",
            Description = "Evidencia Fotográfica de Rampa y Sellos",
            IsMandatoryForPayment = false,
            AllowedExtensions = ".jpg,.jpeg,.png",
            IsActive = true
        };

        var acc1 = new VendorPortalAccount
        {
            Id = 1,
            CompanyId = 1,
            VendorId = 1,
            UserName = "prov_cumminsparts",
            PasswordHash = "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8", 
            ContactName = "Ing. Roberto Alarcón",
            ContactEmail = "ventas@cumminsparts.com",
            ContactPhone = "818-340-9922",
            IsActive = true,
            CanScheduleDocks = true,
            CanSubmitInvoices = true,
            LastLoginAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var acc2 = new VendorPortalAccount
        {
            Id = 2,
            CompanyId = 2,
            VendorId = 2,
            UserName = "prov_transferlogistics",
            PasswordHash = "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8",
            ContactName = "Lic. Andrea Treviño",
            ContactEmail = "contacto@transfersdelnorte.com",
            ContactPhone = "867-712-4455",
            IsActive = true,
            CanScheduleDocks = true,
            CanSubmitInvoices = true,
            LastLoginAtUtc = DateTime.UtcNow.AddHours(-2)
        };

        var cdoc1 = new VendorComplianceDocument
        {
            Id = 1,
            CompanyId = 1,
            VendorId = 1,
            DocumentType = "OPINION_32D",
            DocumentFolio = "SAT-32D-20261001",
            FileName = "opinion_32d_cummins.pdf",
            FileExtension = ".pdf",
            FileUrl = "https://storage.vortex.com/docs/cummins_32d.pdf",
            IssueDate = DateTime.UtcNow.AddDays(-10),
            ExpiryDate = DateTime.UtcNow.AddDays(20),
            VerificationStatus = "VALIDO",
            VerifiedBy = "Auditor Fiscal Interno",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-9)
        };

        var cdoc2 = new VendorComplianceDocument
        {
            Id = 2,
            CompanyId = 1,
            VendorId = 1,
            DocumentType = "CSF_SAT",
            DocumentFolio = "CSF-2026-9912",
            FileName = "csf_sat_cummins.pdf",
            FileExtension = ".pdf",
            FileUrl = "https://storage.vortex.com/docs/cummins_csf.pdf",
            IssueDate = DateTime.UtcNow.AddDays(-15),
            VerificationStatus = "VALIDO",
            VerifiedBy = "Auditor Fiscal Interno",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-14)
        };

        var cdoc3 = new VendorComplianceDocument
        {
            Id = 3,
            CompanyId = 2,
            VendorId = 2,
            DocumentType = "OPINION_32D",
            DocumentFolio = "SAT-32D-20261010",
            FileName = "opinion_32d_transfer.pdf",
            FileExtension = ".pdf",
            FileUrl = "https://storage.vortex.com/docs/transfer_32d.pdf",
            IssueDate = DateTime.UtcNow.AddDays(-3),
            ExpiryDate = DateTime.UtcNow.AddDays(12),
            VerificationStatus = "VALIDO",
            VerifiedBy = "Auditor Fiscal Seguridad",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        var cdoc4 = new VendorComplianceDocument
        {
            Id = 4,
            CompanyId = 2,
            VendorId = 2,
            DocumentType = "CSF_SAT",
            DocumentFolio = "CSF-2026-8841",
            FileName = "csf_transfer_oct2026.pdf",
            FileExtension = ".pdf",
            FileUrl = "https://storage.vortex.com/docs/transfer_csf.pdf",
            IssueDate = DateTime.UtcNow.AddDays(-5),
            VerificationStatus = "VALIDO",
            VerifiedBy = "Auditor Fiscal Seguridad",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-4)
        };

        var cdoc5 = new VendorComplianceDocument
        {
            Id = 5,
            CompanyId = 2,
            VendorId = 2,
            DocumentType = "CERTIFICADO_VTXSEC",
            DocumentFolio = "VTXSEC-SVI-998822",
            FileName = "ctpat_certificate_svi.pdf",
            FileExtension = ".pdf",
            FileUrl = "https://storage.vortex.com/docs/transfer_ctpat.pdf",
            IssueDate = DateTime.UtcNow.AddMonths(-3),
            ExpiryDate = DateTime.UtcNow.AddMonths(9),
            VerificationStatus = "VALIDO",
            VerifiedBy = "Oficial de Seguridad Binacional",
            VerifiedAtUtc = DateTime.UtcNow.AddMonths(-3)
        };

        var dock1 = new DockAppointment
        {
            Id = 1,
            CompanyId = 1,
            YardLocationId = 1,
            VendorId = 1,
            VendorPortalAccountId = 1,
            Folio = "DOCK-20261013-0001",
            AppointmentType = "ENTREGA_PROVEEDOR",
            ScheduledStartUtc = DateTime.UtcNow.Date.AddHours(9),
            ScheduledEndUtc = DateTime.UtcNow.Date.AddHours(10),
            ActualArrivalUtc = DateTime.UtcNow.Date.AddHours(9).AddMinutes(10),
            AssignedDockDoor = "RAMPA-01",
            VehiclePlates = "45-TY-88",
            DriverName = "Juan Carlos Valdés",
            DriverPhone = "811-555-0199",
            CargoDescription = "Refacciones de motor y filtros",
            PalletsOrPackagesCount = 12,
            Status = "EN_RAMPA",
            Remarks = "Arribo dentro de tolerancia estándar de 60 min.",
            CheckInBy = "Oficial Caseta Martinez"
        };

        var dock2 = new DockAppointment
        {
            Id = 2,
            CompanyId = 2,
            YardLocationId = 1,
            VendorId = 2,
            VendorPortalAccountId = 2,
            Folio = "DOCK-20261013-0002",
            AppointmentType = "DESCARGA_TRANSFER",
            ScheduledStartUtc = DateTime.UtcNow.Date.AddHours(14),
            ScheduledEndUtc = DateTime.UtcNow.Date.AddHours(14).AddMinutes(30),
            AssignedDockDoor = "RAMPA-03",
            VehiclePlates = "99-TR-77",
            DriverName = "Ramiro Cantú",
            DriverPhone = "867-990-1122",
            CargoDescription = "Caja seca consolidada con autopartes",
            PalletsOrPackagesCount = 26,
            Status = "PROGRAMADA",
            Remarks = "Time slot Seguridad reservado; requiere confirmación de inspección VVTT."
        };

        var preinv1 = new VendorPreInvoiceSubmission
        {
            Id = 1,
            CompanyId = 1,
            VendorId = 1,
            VendorPortalAccountId = 1,
            Folio = "PREINV-20261013-0001",
            Uuid = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
            Serie = "CUM",
            FolioFactura = "10492",
            InvoiceDateUtc = DateTime.UtcNow.AddDays(-2),
            Subtotal = 39000.00m,
            TaxAmount = 6240.00m,
            RetainedTaxAmount = 0m,
            Total = 45240.00m,
            Currency = "MXN",
            XmlContent = "<cfdi:Comprobante Total=\"45240.00\" />",
            PdfUrl = "https://storage.vortex.com/invoices/cum_10492.pdf",
            PodEvidenceUrl = "https://storage.vortex.com/pods/pod_10492.pdf",
            Status = "APROBADA_CXP",
            ValidationMessage = "Pre-validación SAT exitosa y Three-Way match conforme.",
            VerifiedBy = "SISTEMA_AUTO_SAT",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-2),
            AuthorizedBy = "Lic. Roberto Garza",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var preinv2 = new VendorPreInvoiceSubmission
        {
            Id = 2,
            CompanyId = 2,
            VendorId = 2,
            VendorPortalAccountId = 2,
            Folio = "PREINV-20261013-0002",
            Uuid = "b2c3d4e5-f6a7-8b9c-0d1e-2f3a4b5c6d7e",
            Serie = "TRA",
            FolioFactura = "8841",
            InvoiceDateUtc = DateTime.UtcNow.AddDays(-1),
            Subtotal = 28000.00m,
            TaxAmount = 4480.00m,
            RetainedTaxAmount = 0m,
            Total = 32480.00m,
            Currency = "MXN",
            XmlContent = "<cfdi:Comprobante Total=\"32480.00\" />",
            PdfUrl = "https://storage.vortex.com/invoices/tra_8841.pdf",
            PodEvidenceUrl = "https://storage.vortex.com/pods/pod_tra_8841.pdf",
            Status = "PRE_VALIDADA",
            ValidationMessage = "Coincidencia exacta con O.C., POD sellado verificado y Seguridad vigente.",
            VerifiedBy = "SISTEMA_AUTO_SAT",
            VerifiedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        _context.VendorEvidenceTypes.AddRange(evid1, evid2, evid3);
        _context.VendorPortalAccounts.AddRange(acc1, acc2);
        _context.VendorComplianceDocuments.AddRange(cdoc1, cdoc2, cdoc3, cdoc4, cdoc5);
        _context.DockAppointments.AddRange(dock1, dock2);
        _context.VendorPreInvoiceSubmissions.AddRange(preinv1, preinv2);
    }
}
