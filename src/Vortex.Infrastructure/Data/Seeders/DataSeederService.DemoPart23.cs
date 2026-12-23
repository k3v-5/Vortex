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
    private async Task SeedDemoPart23Async(CancellationToken cancellationToken)
    {

        var tb1 = new TollBooth
        {
            Id = 1,
            CompanyId = 1,
            BoothCode = "CAS-MEX-057-PAL",
            BoothName = "Palmillas (Querétaro - México 57D)",
            HighwayRoute = "México 57D México - Querétaro",
            HighwaySegment = "Km 148",
            ConcessionaireName = "CAPUFE",
            ConcessionaireRfc = "CPU630629AB2",
            KilometerMarker = 148.0m,
            RateAxles2 = 102.00m,
            RateAxles3 = 180.00m,
            RateAxles5 = 314.00m,
            RateAxles6 = 360.00m,
            RateAxles8 = 480.00m,
            RateAxles9 = 540.00m,
            Latitude = 20.3204m,
            Longitude = -99.9321m,
            Status = "ACTIVO"
        };

        var tb2 = new TollBooth
        {
            Id = 2,
            CompanyId = 1,
            BoothCode = "CAS-NL-HUI",
            BoothName = "Huinalá (Anillo Periférico Monterrey)",
            HighwayRoute = "Autopista Periférico de Monterrey",
            HighwaySegment = "Km 42.5",
            ConcessionaireName = "Red Estatal de Autopistas de Nuevo León (REA)",
            ConcessionaireRfc = "REA890315NL1",
            KilometerMarker = 42.5m,
            RateAxles2 = 85.00m,
            RateAxles3 = 140.00m,
            RateAxles5 = 245.00m,
            RateAxles6 = 290.00m,
            RateAxles8 = 380.00m,
            RateAxles9 = 420.00m,
            Latitude = 25.7482m,
            Longitude = -100.1534m,
            Status = "ACTIVO"
        };

        var tb3 = new TollBooth
        {
            Id = 3,
            CompanyId = 2,
            BoothCode = "CAS-TAM-LAR",
            BoothName = "Puente Internacional Comercio Mundial III (Nuevo Laredo)",
            HighwayRoute = "Libramiento Mex II Laredo",
            HighwaySegment = "Km 18",
            ConcessionaireName = "Fideicomiso Puente III Nuevo Laredo",
            ConcessionaireRfc = "FPM960820TAM",
            KilometerMarker = 18.0m,
            RateAxles2 = 140.00m,
            RateAxles3 = 260.00m,
            RateAxles5 = 450.00m,
            RateAxles6 = 520.00m,
            RateAxles8 = 690.00m,
            RateAxles9 = 780.00m,
            Latitude = 27.5925m,
            Longitude = -99.5398m,
            Status = "ACTIVO"
        };

        _context.TollBooths.AddRange(tb1, tb2, tb3);


        var tag1 = new VehicleTollTag
        {
            Id = 1,
            CompanyId = 1,
            TagCardNumber = "IMX-0102030405",
            UnitId = 1,
            EconomicNumber = "TR-101",
            TagProvider = "IAVE",
            AccountNumber = "CTA-CORP-IAVE-8891",
            TagModality = "POSTPAGO",
            CurrentBalanceAmount = 15000.00m,
            CreditLimitAmount = 50000.00m,
            AssignedDateUtc = nowUtc.AddMonths(-6),
            Status = "ACTIVO"
        };

        var tag2 = new VehicleTollTag
        {
            Id = 2,
            CompanyId = 2,
            TagCardNumber = "PASE-9988776655",
            UnitId = 2,
            EconomicNumber = "TR-202",
            TagProvider = "PASE",
            AccountNumber = "CTA-CORP-PASE-4421",
            TagModality = "PREPAGO",
            CurrentBalanceAmount = 8450.00m,
            CreditLimitAmount = 0.00m,
            AssignedDateUtc = nowUtc.AddMonths(-3),
            Status = "ACTIVO"
        };

        _context.VehicleTollTags.AddRange(tag1, tag2);


        var crx1 = new TollCrossingTransaction
        {
            Id = 1,
            CompanyId = 1,
            TransactionFolio = "CRX-2026-00101",
            VehicleTollTagId = 1,
            TagCardNumber = "IMX-0102030405",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez González",
            TripAssignmentId = 1,
            TripAssignmentFolio = "ASG-2026-001",
            TollBoothId = 1,
            BoothCode = "CAS-MEX-057-PAL",
            BoothName = "Palmillas (Querétaro - México 57D)",
            LaneNumber = "CARRIL-02",
            BilledAxlesCount = 5,
            ExpectedAmount = 314.00m,
            ChargedAmount = 314.00m,
            CrossingTimestampUtc = nowUtc.AddDays(-2).AddHours(3),
            TagProvider = "IAVE",
            AuditStatus = "CONCILIADO_CONFORME"
        };

        var crx2 = new TollCrossingTransaction
        {
            Id = 2,
            CompanyId = 1,
            TransactionFolio = "CRX-2026-00102",
            VehicleTollTagId = 1,
            TagCardNumber = "IMX-0102030405",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez González",
            TripAssignmentId = 1,
            TripAssignmentFolio = "ASG-2026-001",
            TollBoothId = 2,
            BoothCode = "CAS-NL-HUI",
            BoothName = "Huinalá (Anillo Periférico Monterrey)",
            LaneNumber = "CARRIL-04",
            BilledAxlesCount = 5,
            ExpectedAmount = 245.00m,
            ChargedAmount = 245.00m,
            CrossingTimestampUtc = nowUtc.AddDays(-1).AddHours(5),
            TagProvider = "IAVE",
            AuditStatus = "CONCILIADO_CONFORME"
        };

        var crx3 = new TollCrossingTransaction
        {
            Id = 3,
            CompanyId = 2,
            TransactionFolio = "CRX-2026-00201",
            VehicleTollTagId = 2,
            TagCardNumber = "PASE-9988776655",
            UnitId = 2,
            EconomicNumber = "TR-202",
            OperatorId = 2,
            OperatorName = "Roberto Gómez",
            TripAssignmentId = 2,
            TripAssignmentFolio = "ASG-2026-002",
            TollBoothId = 3,
            BoothCode = "CAS-TAM-LAR",
            BoothName = "Puente Internacional Comercio Mundial III (Nuevo Laredo)",
            LaneNumber = "CARRIL-01",
            BilledAxlesCount = 5,
            ExpectedAmount = 450.00m,
            ChargedAmount = 450.00m,
            CrossingTimestampUtc = nowUtc.AddHours(-6),
            TagProvider = "PASE",
            AuditStatus = "CONCILIADO_CONFORME"
        };

        _context.TollCrossingTransactions.AddRange(crx1, crx2, crx3);


        var vchrMnv1 = new LoadingUnloadingManeuverVoucher
        {
            Id = 1,
            CompanyId = 1,
            VoucherFolio = "MNV-2026-0001",
            TripAssignmentFolio = "ASG-2026-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez González",
            ManeuverType = "DESCARGA_EN_BODEGA",
            LocationFacilityName = "CEDIS Almacén Central Querétaro",
            CityAndState = "Querétaro, Qro.",
            VendorId = 1,
            VendorRfc = "MAN980112XYZ",
            VendorName = "Maniobras y Logística del Centro S.A. de C.V.",
            SubtotalAmount = 2500.00m,
            VatAmount = 400.00m,
            VatWithholdingAmount = 100.00m,
            TotalAmount = 2800.00m,
            AuthorizedBy = "Gerente de Operaciones",
            Status = "AUTORIZADO"
        };

        var vchrMnv2 = new LoadingUnloadingManeuverVoucher
        {
            Id = 2,
            CompanyId = 2,
            VoucherFolio = "MNV-2026-0002",
            TripAssignmentFolio = "ASG-2026-002",
            UnitId = 2,
            EconomicNumber = "TR-202",
            OperatorId = 2,
            OperatorName = "Roberto Gómez",
            ManeuverType = "CRUCE_INTERMODAL_FERROVIARIO",
            LocationFacilityName = "Terminal Intermodal Ferroviaria Monterrey (Ferromex)",
            CityAndState = "Monterrey, N.L.",
            VendorId = 2,
            VendorRfc = "FXE9710151A0",
            VendorName = "Ferrocarril Mexicano S.A. de C.V. (Ferromex)",
            IntermodalContainerNumber = "FMXU-530914-8",
            SubtotalAmount = 4800.00m,
            VatAmount = 768.00m,
            VatWithholdingAmount = 192.00m,
            TotalAmount = 5376.00m,
            EvidencePhotoUrl = "https://storage.vortex.com/evidence/mnv-0002-intermodal.jpg",
            AuthorizedBy = "Director de Seguridad Seguridad",
            Status = "AUTORIZADO"
        };

        _context.LoadingUnloadingManeuverVouchers.AddRange(vchrMnv1, vchrMnv2);


        var recToll1 = new TollInvoiceReconciliation
        {
            Id = 1,
            CompanyId = 1,
            ReconciliationFolio = "CONC-TOLL-2026-03",
            TagProvider = "IAVE",
            SupplierInvoiceFolio = "CAPUFE-CFDI-8899",
            SupplierInvoiceUuid = "B8A3F412-C890-4A56-B123-998877665544",
            InvoiceDateUtc = nowUtc.AddDays(-1),
            PeriodStartDateUtc = nowUtc.AddDays(-30),
            PeriodEndDateUtc = nowUtc.AddDays(-1),
            TotalCrossingsCount = 2,
            TotalExpectedAmount = 559.00m,
            TotalInvoiceAmount = 559.00m,
            Status = "CONCILIADO_CONFORME",
            ResolutionNotes = "Conciliación de peajes CAPUFE exacta al 100%. Aprobada para pago a proveedor CxP."
        };

        _context.TollInvoiceReconciliations.Add(recToll1);
    }
}
