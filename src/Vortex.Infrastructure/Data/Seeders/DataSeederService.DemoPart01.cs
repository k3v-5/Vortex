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
    private async Task SeedDemoPart01Async(CancellationToken cancellationToken)
    {
var comp1 = new Company(1, "Vortex Transportes S.A. de C.V.", "VTX", "VTX010101XYZ", "EMP-01")
        {
            IsDemo = true,
            EnvironmentType = "Demo",
            TaxProfile = new CompanyTaxProfile
            {
                TaxRegime = "601",
                FiscalStreet = "Av. Fidel Velázquez",
                ExteriorNumber = "1500",
                Colony = "Industrial",
                Municipality = "Monterrey",
                State = "Nuevo León",
                PostalCode = "64000",
                SctGeneralPermitNumber = "SCT-FED-00101"
            },
            DigitalCertificate = new CompanyDigitalCertificate
            {
                CertificateNumber = "30001000000000001",
                CertificateExpirationDateUtc = DateTime.UtcNow.AddYears(2),
                HasCsdInstalled = true
            },
            BillingConfig = new CompanyBillingConfig
            {
                InvoiceSeries = "A",
                CartaPorteSeries = "CP",
                NextInvoiceFolio = 101,
                NextCartaPorteFolio = 201,
                PrimaryContactEmail = "facturacion@vortextransportes.mx",
                PrimaryContactPhone = "8183001122"
            }
        };

        var comp2 = new Company(2, "Vortex Logística Especializada S.A. de C.V.", "VLE", "VLE150220AA1", "RL-02")
        {
            IsDemo = true,
            EnvironmentType = "Demo",
            TaxProfile = new CompanyTaxProfile
            {
                TaxRegime = "624",
                FiscalStreet = "Blvd. Aeropuerto",
                ExteriorNumber = "450",
                Colony = "Parque Industrial Regio",
                Municipality = "Apodaca",
                State = "Nuevo León",
                PostalCode = "66600",
                SctGeneralPermitNumber = "SCT-FED-00202"
            },
            DigitalCertificate = new CompanyDigitalCertificate
            {
                CertificateNumber = "30001000000000002",
                CertificateExpirationDateUtc = DateTime.UtcNow.AddYears(1),
                HasCsdInstalled = true
            },
            BillingConfig = new CompanyBillingConfig
            {
                InvoiceSeries = "B",
                CartaPorteSeries = "CP",
                NextInvoiceFolio = 50,
                NextCartaPorteFolio = 120,
                PrimaryContactEmail = "facturacion@vortex.mx",
                PrimaryContactPhone = "8189004455"
            }
        };

        var comp3 = new Company(3, "Vortex División Norte S.A. de C.V.", "VTX-NOR", "VNO180612AB4", "EMP-03")
        {
            IsDemo = true,
            EnvironmentType = "Demo",
            TaxProfile = new CompanyTaxProfile
            {
                TaxRegime = "601",
                FiscalStreet = "Carretera Monterrey - Nuevo Laredo Km 14.5",
                ExteriorNumber = "2400",
                Colony = "Parque Industrial Logística del Norte",
                Municipality = "Apodaca",
                State = "Nuevo León",
                PostalCode = "66600",
                SctGeneralPermitNumber = "SCT-VNO-201804"
            },
            DigitalCertificate = new CompanyDigitalCertificate
            {
                CertificateNumber = "30001000000000003",
                CertificateExpirationDateUtc = DateTime.UtcNow.AddYears(3),
                HasCsdInstalled = true
            },
            BillingConfig = new CompanyBillingConfig
            {
                InvoiceSeries = "VN",
                CartaPorteSeries = "CPN",
                NextInvoiceFolio = 101,
                NextCartaPorteFolio = 205,
                PrimaryContactEmail = "facturacion.norte@vortexlogistics.mx",
                PrimaryContactPhone = "8181234567"
            }
        };
        
        _context.Companies.AddRange(comp1, comp2, comp3);

        await _context.SaveChangesAsync(cancellationToken);


        await SeedDemoUsersAsync(cancellationToken);


        var area1 = new AreaTrabajo(1, "Taller Mecánico y Mantenimiento", "Área de servicio preventivo y correctivo", 1, "ACTIVO", false, 1, "ADMIN");
        var area2 = new AreaTrabajo(2, "Despacho y Tráfico", "Coordinación de salidas y asignación de viajes", 2, "ACTIVO", true, 1, "ADMIN");
        var area3 = new AreaTrabajo(3, "Facturación y Liquidaciones", "Recepción de evidencias y facturación CFDI", 3, "ACTIVO", true, 1, "ADMIN");
        _context.WorkAreas.AddRange(area1, area2, area3);
    }
}
