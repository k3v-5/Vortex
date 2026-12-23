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
    private async Task SeedDemoPart05Async(CancellationToken cancellationToken)
    {

        var account1 = new BankAccount(1, 1, "BBVA México", "0123456789", "012180001234567890", "Concentradora BBVA Monterrey", "CONCENTRADORA", "MXN", 500000m)
        {
            CurrentBalance = 512500m,
            Accounting = new BankAccountAccounting
            {
                Id = 1,
                BankAccountId = 1,
                AccountingAccountCode = "1120-001-001",
                FormatCheckNumber = "CHQ-BBVA-STD",
                AllowDirectPayments = true,
                AllowDriverAdvances = true,
                AllowSettlementPayments = true
            }
        };

        var account2 = new BankAccount(2, 2, "Banorte", "9876543210", "072180009876543219", "Operativa Banorte Querétaro", "CHEQUES", "MXN", 350000m)
        {
            CurrentBalance = 345000m,
            Accounting = new BankAccountAccounting
            {
                Id = 2,
                BankAccountId = 2,
                AccountingAccountCode = "1120-002-001",
                FormatCheckNumber = "CHQ-BANORTE-STD",
                AllowDirectPayments = true,
                AllowDriverAdvances = true,
                AllowSettlementPayments = true
            }
        };

        var mov1 = new BankMovement(1, 1, 1, "MOV-2026-0001", "INGRESO", "COBRO_CLIENTE", 45000m, "Pago de Factura A-101 por servicio de flete", "SPEI-771239841", "Fletes Monterrey Express S.A. de C.V.", "FME910712ABC")
        {
            MovementDateUtc = DateTime.UtcNow.AddDays(-2),
            Status = "CONCILIADO",
            Reconciliation = new BankMovementReconciliation
            {
                Id = 1,
                BankMovementId = 1,
                IsReconciled = true,
                ReconciledAtUtc = DateTime.UtcNow.AddDays(-1),
                ReconciledBy = "AUDITOR_TESORERIA",
                BankStatementDateUtc = DateTime.UtcNow.AddDays(-2),
                BankStatementFolio = "EDO-BBVA-202602",
                ReconciliationNotes = "Conciliado con depósito bancario en firme."
            }
        };

        var mov2 = new BankMovement(2, 1, 1, "MOV-2026-0002", "EGRESO", "PAGO_LIQUIDACION", 32500m, "Liquidación de Viaje Folio LIQ-2026-0001 operador Juan Pérez", "SPEI-882310492", "Juan Carlos Pérez Morales", "PEMJ850412XYZ")
        {
            MovementDateUtc = DateTime.UtcNow.AddDays(-1),
            Status = "CONCILIADO",
            RelatedTripSettlementId = 1,
            Reconciliation = new BankMovementReconciliation
            {
                Id = 2,
                BankMovementId = 2,
                IsReconciled = true,
                ReconciledAtUtc = DateTime.UtcNow.AddDays(-1),
                ReconciledBy = "AUDITOR_TESORERIA",
                BankStatementDateUtc = DateTime.UtcNow.AddDays(-1),
                BankStatementFolio = "EDO-BBVA-202602",
                ReconciliationNotes = "Dispersión de nómina de viaje confirmada."
            }
        };

        var mov3 = new BankMovement(3, 2, 2, "MOV-2026-0003", "INGRESO", "COBRO_CLIENTE", 60000m, "Depósito anticipado flete industrial", "SPEI-992144510", "Logística Comercial del Bajío S.A. de C.V.", "LCB150320KL9")
        {
            MovementDateUtc = DateTime.UtcNow,
            Status = "REGISTRADO",
            Reconciliation = new BankMovementReconciliation
            {
                Id = 3,
                BankMovementId = 3,
                IsReconciled = false
            }
        };

        var compPago1 = new PaymentComplement(1, 1, "REP-2026-0001", "REP", 1, "FME910712ABC", "Fletes Monterrey Express S.A. de C.V.", 45000m, "03", "MXN")
        {
            BankMovementId = 1,
            PaymentDateUtc = DateTime.UtcNow.AddDays(-2),
            Status = "TIMBRADO",
            ClientTaxRegime = "601",
            ClientPostalCode = "64000",
            Stamp = new PaymentComplementStamp
            {
                Id = 1,
                PaymentComplementId = 1,
                SatUuid = "550e8400-e29b-41d4-a716-446655440099",
                StampedAtUtc = DateTime.UtcNow.AddDays(-2),
                SatCertificateNumber = "30001000000400002434",
                CfdiStamp = "SELLO_CFDI_DUMMY_REP_2_0_BASE64",
                SatStamp = "SELLO_SAT_DUMMY_REP_2_0_BASE64",
                OriginalString = "||4.0|REP|1|2026-02-10|550e8400-e29b-41d4-a716-446655440099||",
                QrCode = "https://verificacfdi.facturaelectronica.sat.gob.mx?id=550e8400-e29b-41d4-a716-446655440099",
                XmlPayload = "<cfdi:Comprobante Version=\"4.0\" TipoDeComprobante=\"P\"><cfdi:Complemento><pago20:Pagos Version=\"2.0\"/></cfdi:Complemento></cfdi:Comprobante>",
                PacProvider = "PAC_EMULATOR_SAT_OFFLINE"
            },
            RelatedDocuments = new List<PaymentComplementItem>
            {
                new PaymentComplementItem
                {
                    Id = 1,
                    PaymentComplementId = 1,
                    RelatedInvoiceId = 1,
                    RelatedInvoiceUuid = "11111111-2222-3333-4444-555555555555",
                    RelatedInvoiceFolio = "A-101",
                    Currency = "MXN",
                    PaymentMethod = "PPD",
                    InstallmentNumber = 1,
                    PreviousBalanceAmount = 45000m,
                    PaidAmount = 45000m
                }
            }
        };

        _context.BankAccounts.AddRange(account1, account2);
        _context.BankMovements.AddRange(mov1, mov2, mov3);
        _context.PaymentComplements.Add(compPago1);


        var cust1 = new Customer(1, 1, "CLI-001", "Fletes Monterrey Express S.A. de C.V.", "Monterrey Express", "contacto@mtyexpress.com", "8183009988")
        {
            CreditProfile = new CustomerCreditProfile(1, 1, 500000m, 30, 45000m, 5, true),
            TaxProfile = new CustomerTaxProfile(1, 1, "FME910712ABC", "601", "64000", "G03", "Av. Constitución 1000", "Monterrey", "Nuevo León")
        };

        var cust2 = new Customer(2, 1, "CLI-002", "Cervecería Cuauhtémoc Moctezuma S.A. de C.V.", "Heineken México", "cxp@heineken.mx", "8183285000")
        {
            CreditProfile = new CustomerCreditProfile(2, 2, 1500000m, 45, 32480m, 10, true),
            TaxProfile = new CustomerTaxProfile(2, 2, "CCM851120DEF", "601", "64440", "G03", "Alfonso Reyes 2202", "Monterrey", "Nuevo León")
        };

        var cust3 = new Customer(3, 1, "CLI-003", "Distribuidora Industrial del Golfo S.A. de C.V.", "Digsa", "compras@digsa.com.mx", "8332159000")
        {
            CreditProfile = new CustomerCreditProfile(3, 3, 150000m, 15, 165000m, 0, true)
            {
                IsCreditBlocked = true,
                CreditBlockReason = "Exceso de línea de crédito y mora acumulada > 30 días."
            },
            TaxProfile = new CustomerTaxProfile(3, 3, "DIG020415G77", "601", "89000", "G03", "Av. Hidalgo 304", "Tampico", "Tamaulipas")
        };

        var cust4 = new Customer(4, 2, "CLI-RL-001", "Logística Automotriz Nissan S.A. de C.V.", "Nissan Logistics", "payments@nissanlogistics.mx", "4499102030")
        {
            CreditProfile = new CustomerCreditProfile(4, 4, 2000000m, 30, 95200m, 0, true),
            TaxProfile = new CustomerTaxProfile(4, 4, "LAN100520ABC", "601", "20000", "G03", "Carretera Panamericana Km 4", "Aguascalientes", "Aguascalientes")
        };

        var app1 = new CustomerPaymentApplication(
            id: 1,
            companyId: 1,
            customerId: 1,
            invoiceId: 1,
            invoiceFolio: "A-101",
            applicationFolio: "REC-20260210-0001",
            paymentDateUtc: DateTime.UtcNow.AddDays(-2),
            previousBalance: 45000m,
            amountApplied: 45000m,
            installmentNumber: 1,
            paymentMethodSat: "03",
            referenceOrTrackingKey: "SPEI-BBVA-8821004",
            bankMovementId: 1,
            notes: "Liquidación total de flete mediante SPEI BBVA.");

        _context.Customers.AddRange(cust1, cust2, cust3, cust4);
        _context.CustomerPaymentApplications.Add(app1);


        var geo1 = new Geofence(1, 1, "GEO-MTY-01", "Patio Central Monterrey", 25.6866, -100.3161, 600.0, "PATIO_PROPIO", 20.0);
        var geo2 = new Geofence(2, 1, "GEO-TER-02", "Planta Ternium San Nicolás", 25.7500, -100.2800, 800.0, "PLANTA_CLIENTE", 15.0);
        var geo3 = new Geofence(3, 1, "GEO-CAS-03", "Caseta Palmillas México-QRO", 20.3540, -99.9320, 400.0, "CASETA_PEAJE", 30.0);
        var geo4 = new Geofence(4, 2, "GEO-SIL-01", "Patio Vortex Bajío Silao", 20.9430, -101.4270, 500.0, "PATIO_PROPIO", 15.0);
        var geo5 = new Geofence(5, 2, "GEO-CEL-02", "Zona de Riesgo Libramiento Celaya", 20.5280, -100.8140, 1500.0, "ZONA_RIESGO", 80.0);

        var fix1 = new VehiclePositionFix(1, 1, 1, "TR-101", "IMEI-8670001", 25.6866, -100.3161, 0.0, 0, "SAMSARA", "En patio Monterrey - Bahía 4", false);
        fix1.EngineMetrics = new VehicleEngineTelemetry(1, 1, 125430.0, 82.5, 0, 35.0, 12.8);

        var fix2 = new VehiclePositionFix(2, 1, 2, "TR-102", "IMEI-8670002", 25.4200, -100.9900, 88.5, 180, "SAMSARA", "Autopista MTY - Saltillo Km 45", true);
        fix2.EngineMetrics = new VehicleEngineTelemetry(2, 2, 210850.0, 64.0, 1420, 88.0, 12.7);

        var fix3 = new VehiclePositionFix(3, 1, 3, "TR-103", "IMEI-8670003", 20.3540, -99.9320, 102.0, 135, "SAMSARA", "Autopista México - Querétaro Km 148", true);
        fix3.EngineMetrics = new VehicleEngineTelemetry(3, 3, 340120.0, 41.0, 1750, 92.0, 11.2);

        var fix4 = new VehiclePositionFix(4, 2, 4, "TR-201", "IMEI-8670004", 20.5280, -100.8140, 88.0, 90, "GEOTAB", "Libramiento Sur Celaya Km 12", true);
        fix4.EngineMetrics = new VehicleEngineTelemetry(4, 4, 98500.0, 55.0, 1480, 89.0, 12.5);

        var alert1 = new TelemetryAlertEvent(1, 1, 3, "TR-103", "EXCESO_VELOCIDAD", "ADVERTENCIA", "Exceso de velocidad en carretera: 102.0 km/h (Límite: 95.0 km/h).", 20.3540, -99.9320, 102.0, 3);
        var alert2 = new TelemetryAlertEvent(2, 1, 3, "TR-103", "BATERIA_BAJA", "ADVERTENCIA", "Voltaje de batería bajo en unidad TR-103: 11.2V (Mínimo requerido: 11.5V).", 20.3540, -99.9320, 102.0, 3);
        var alert3 = new TelemetryAlertEvent(3, 2, 4, "TR-201", "ZONA_RIESGO_DETECTADA", "CRITICA", "¡ALERTA PREVENTIVA! Unidad TR-201 ingresó a zona de riesgo delictivo 'Zona de Riesgo Libramiento Celaya'.", 20.5280, -100.8140, 88.0, 4, 5, "Zona de Riesgo Libramiento Celaya");
        var alert4 = new TelemetryAlertEvent(4, 2, 4, "TR-201", "EXCESO_VELOCIDAD", "ADVERTENCIA", "Infracción a Política Vortex: 88.0 km/h (Máximo autorizado: 85.0 km/h).", 20.5280, -100.8140, 88.0, 4);

        _context.Geofences.AddRange(geo1, geo2, geo3, geo4, geo5);
        _context.VehiclePositionFixes.AddRange(fix1, fix2, fix3, fix4);
        _context.TelemetryAlertEvents.AddRange(alert1, alert2, alert3, alert4);


        var trf1 = new BorderCrossingTransfer(1, 1, "TRF-20260210-001", "EXPORTACION", "Patio Laredo MX", "Bodega Transplace Laredo TX", "PUENTE_COMERCIO_MUNDIAL_LAREDO", 180.0m, "USD", 18.50m, "TR-101", "REM-01", "Juan Pérez", true)
        {
            AssignmentOrderId = 1,
            OrderFolio = "OA-20260210-001",
            CustomsBrokerName = "Agencia Aduanal González & Asociados",
            EntryNumberOrPedimento = "26-47-3901-6001234",
            Status = "COMPLETADO",
            CompletedAtUtc = DateTime.UtcNow.AddHours(-3)
        };
        trf1.Segments.Add(new BorderCrossingSegment(1, 1, 1, "Salida Patio MX a Caseta Puente", 12.0) { Status = "COMPLETADO" });
        trf1.Segments.Add(new BorderCrossingSegment(2, 1, 2, "Cruce Puente Comercio Mundial y Módulo Fiscal", 8.0) { Status = "COMPLETADO" });
        trf1.Segments.Add(new BorderCrossingSegment(3, 1, 3, "Arribo e Inspección en Bodega TX", 15.0) { Status = "COMPLETADO" });

        var trf2 = new BorderCrossingTransfer(2, 1, "TRF-20260210-002", "IMPORTACION", "Patio Forwarder Laredo TX", "Patio Colombia NL", "PUENTE_COLOMBIA_NL", 210.0m, "USD", 18.50m, "TR-102", "REM-02", "Carlos Rodríguez", true)
        {
            AssignmentOrderId = 2,
            OrderFolio = "OA-20260210-002",
            CustomsBrokerName = "Logística Aduanal del Norte",
            EntryNumberOrPedimento = "26-24-1102-7009876",
            Status = "EN_TRANSITO"
        };
        trf2.Segments.Add(new BorderCrossingSegment(4, 2, 1, "Recolección en Patio TX", 10.0) { Status = "COMPLETADO" });
        trf2.Segments.Add(new BorderCrossingSegment(5, 2, 2, "Tránsito y Fila Fiscal Puente Colombia", 8.0) { Status = "EN_CURSO" });

        var trf3 = new BorderCrossingTransfer(3, 2, "TRF-20260210-003", "EXPORTACION", "Patio Vortex Silao", "Patio Laredo Forwarding", "PUENTE_COMERCIO_MUNDIAL_LAREDO", 250.0m, "USD", 18.50m, "TR-201", "REM-03", "Ricardo Ramos", true)
        {
            AssignmentOrderId = 3,
            OrderFolio = "OA-20260210-003",
            CustomsBrokerName = "Aduanas Panamericanas FAST",
            EntryNumberOrPedimento = "26-47-8899-1002345",
            Status = "COMPLETADO",
            CompletedAtUtc = DateTime.UtcNow.AddHours(-1)
        };
        trf3.Segments.Add(new BorderCrossingSegment(6, 3, 1, "Inspección Seguridad 17 Puntos", 2.0) { Status = "COMPLETADO" });
        trf3.Segments.Add(new BorderCrossingSegment(7, 3, 2, "Cruce Carril FAST Laredo", 8.0) { Status = "COMPLETADO" });

        var trf4 = new BorderCrossingTransfer(4, 1, "TRF-20260210-004", "EXPORTACION", "Patio Laredo MX", "Puente Comercio Mundial", "PUENTE_COMERCIO_MUNDIAL_LAREDO", 180.0m, "USD", 18.50m, "TR-103", "REM-04", "José García", true)
        {
            Status = "MOVIMIENTO_EN_FALSO",
            IsDryRun = true,
            DryRunReason = "Carga no liberada por agente aduanal en horario fiscal",
            DryRunChargeAmount = 1665.0m 
        };

        var prof1 = new TripProfitabilityRecord(1, 1, 1, "OA-20260210-001", "Aceros Monterrey S.A. de C.V.", "Monterrey - Laredo TX", 450.0, 35000.0m, 11200.0m, 3100.0m, 4500.0m, 3330.0m);
        var prof2 = new TripProfitabilityRecord(2, 1, 2, "OA-20260210-002", "Cervecería Cuauhtémoc Moctezuma", "Monterrey - México DF", 920.0, 48000.0m, 21500.0m, 7200.0m, 7000.0m, 0.0m);
        var prof3 = new TripProfitabilityRecord(3, 2, 3, "OA-20260210-003", "Logística Automotriz Nissan", "Aguascalientes - Laredo TX", 820.0, 55000.0m, 22000.0m, 6500.0m, 8200.0m, 4625.0m);
        var prof4 = new TripProfitabilityRecord(4, 1, 4, "OA-20260210-004", "Distribuidora Industrial del Golfo", "Tampico - Querétaro", 580.0, 26000.0m, 13500.0m, 4800.0m, 5200.0m, 0.0m);

        _context.BorderCrossingTransfers.AddRange(trf1, trf2, trf3, trf4);
        _context.TripProfitabilityRecords.AddRange(prof1, prof2, prof3, prof4);
    }
}
