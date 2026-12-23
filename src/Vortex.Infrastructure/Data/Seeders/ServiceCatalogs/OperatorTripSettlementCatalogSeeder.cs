using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;
    public static partial class OperatorTripSettlementCatalogSeeder
    {
        public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken = default)
        {
            if (await dbContext.OperatorTripSettlementPeriods.AnyAsync(p => p.CompanyId == companyId, cancellationToken))
            {
                return;
            }

            var period1 = new OperatorTripSettlementPeriod
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                Month = 10,
                PeriodNumber = 41,
                PeriodType = "SEMANAL",
                PeriodName = "Semana 41 - Octubre 2026",
                StartDateUtc = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 10, 11, 23, 59, 59, DateTimeKind.Utc),
                CutoffDateUtc = new DateTime(2026, 10, 11, 23, 59, 59, DateTimeKind.Utc),
                IsClosed = true,
                ClosedBy = "admin_finanzas",
                ClosedDateUtc = new DateTime(2026, 10, 12, 12, 0, 0, DateTimeKind.Utc),
                DigitalClosureStamp = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
                TotalSettlementsCount = 3,
                TotalDispersedAmount = 45800.00m,
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow
            };

            var period2 = new OperatorTripSettlementPeriod
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                Month = 10,
                PeriodNumber = 42,
                PeriodType = "SEMANAL",
                PeriodName = "Semana 42 - Octubre 2026 (Activo)",
                StartDateUtc = new DateTime(2026, 10, 12, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2026, 10, 18, 23, 59, 59, DateTimeKind.Utc),
                CutoffDateUtc = new DateTime(2026, 10, 18, 23, 59, 59, DateTimeKind.Utc),
                IsClosed = false,
                TotalSettlementsCount = 2,
                TotalDispersedAmount = 28400.00m,
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.OperatorTripSettlementPeriods.AddRange(period1, period2);
            await dbContext.SaveChangesAsync(cancellationToken);

            var settlement1 = new OperatorTripSettlement
            {
                CompanyId = companyId,
                SettlementFolio = "LIQ-202610-00101",
                SettlementPeriodId = period1.Id,
                OperatorId = 101,
                OperatorName = "Juan Carlos Hernández López",
                TractorId = 201,
                TractorEconomicNumber = "ECO-TR-201",
                SettlementType = "ORDINARIA",
                Status = "AUTORIZADO",
                SettlementDateUtc = DateTime.UtcNow.AddDays(-3),
                TotalFreightAmount = 42000.00m,
                TotalLoadedKm = 850m,
                TotalEmptyKm = 60m,
                GrossPayAmount = 1468.50m,
                TotalBonusesAmount = 500.00m,
                TotalAdvancesDeduction = 600.00m,
                TotalExpensesDeduction = 150.00m,
                TotalFuelExcessDeduction = 0.00m,
                TotalOtherDeductions = 0.00m,
                NetPayableAmount = 1218.50m,
                Currency = "MXN",
                ExchangeRate = 1.0000m,
                BankAccount = "1234567890",
                BankClabe = "012180012345678901",
                BankCode = "BBVA",
                HasDocumentHold = false,
                PendingDocumentHoldCount = 0,
                AuthorizedBy = "auditor_trafico",
                AuthorizedDateUtc = DateTime.UtcNow.AddDays(-2),
                DigitalStamp = "4F53C2D3A1B4E8F902C1E4F5D6A7B8C9D0E1F2A3B4C5D6E7F8A9B0C1D2E3F4A5",
                Observations = "Liquidación regular semanal sin incidencias.",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            };

            settlement1.Lines.Add(new OperatorTripSettlementLine
            {
                CompanyId = companyId,
                TripAssignmentOrderId = 9811,
                TripFolio = "OA-2026-09811",
                WaybillNumber = "CP-2026-07111",
                OriginLocation = "Monterrey Central",
                DestinationLocation = "San Luis Potosí Eje 140",
                ClientName = "Acero Prime de México",
                TripStartDateUtc = DateTime.UtcNow.AddDays(-6),
                TripEndDateUtc = DateTime.UtcNow.AddDays(-4),
                LoadedKm = 850m,
                EmptyKm = 60m,
                BaseFreightAmount = 42000.00m,
                DriverCommissionRate = 1.65m,
                DriverTripPayAmount = 1468.50m,
                SafetyBonusAmount = 500.00m,
                ManeuverBonusAmount = 0m,
                IsB1CrossBorder = false,
                TrailerPlate = "88-TR-12",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            });

            settlement1.Expenses.Add(new OperatorTripSettlementExpense
            {
                CompanyId = companyId,
                ConceptCode = "ANTICIPO",
                ConceptName = "Anticipo viaje Monterrey-SLP",
                ExpenseCategory = "ANTICIPO",
                Amount = 600.00m,
                Currency = "MXN",
                HasProofVoucher = true,
                VoucherNumberOrUuid = "ANT-2026-0041",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            });

            var settlement2 = new OperatorTripSettlement
            {
                CompanyId = companyId,
                SettlementFolio = "LIQ-202610-00102",
                SettlementPeriodId = period2.Id,
                OperatorId = 102,
                OperatorName = "Roberto Garza Villalobos",
                TractorId = 202,
                TractorEconomicNumber = "ECO-TR-202",
                SettlementType = "B1_TRANSFRONTERIZA",
                Status = "BORRADOR",
                SettlementDateUtc = DateTime.UtcNow.AddHours(-12),
                TotalFreightAmount = 18500.00m,
                TotalLoadedKm = 120m,
                TotalEmptyKm = 25m,
                GrossPayAmount = 285.50m,
                TotalBonusesAmount = 1600.00m,
                TotalAdvancesDeduction = 400.00m,
                TotalExpensesDeduction = 0.00m,
                TotalFuelExcessDeduction = 0.00m,
                TotalOtherDeductions = 1500.00m,
                NetPayableAmount = -14.50m,
                Currency = "MXN",
                ExchangeRate = 1.0000m,
                HasDocumentHold = true,
                PendingDocumentHoldCount = 1,
                Observations = "Cruce internacional con retención por Carta Porte de importación no entregada.",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12)
            };

            settlement2.Lines.Add(new OperatorTripSettlementLine
            {
                CompanyId = companyId,
                TripAssignmentOrderId = 9812,
                TripFolio = "OA-2026-09812",
                WaybillNumber = "CP-2026-07112",
                OriginLocation = "Nuevo Laredo Patio FAST",
                DestinationLocation = "Laredo TX Colombia Bridge",
                ClientName = "Texas CrossBorder Logistics",
                TripStartDateUtc = DateTime.UtcNow.AddDays(-2),
                TripEndDateUtc = DateTime.UtcNow.AddDays(-1),
                LoadedKm = 120m,
                EmptyKm = 25m,
                BaseFreightAmount = 18500.00m,
                DriverCommissionRate = 2.10m,
                DriverTripPayAmount = 285.50m,
                SafetyBonusAmount = 0m,
                ManeuverBonusAmount = 0m,
                IsB1CrossBorder = true,
                B1CrossBorderBonusUsd = 1600.00m,
                TrailerPlate = "TX-COL-881",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12)
            });

            settlement2.DocumentHolds.Add(new OperatorTripSettlementDocumentHold
            {
                CompanyId = companyId,
                TripAssignmentOrderId = 9812,
                TripFolio = "OA-2026-09812",
                DocumentType = "POD_FIRMADO",
                DocumentDescription = "POD y Remisión firmada por consignatario en Patio Laredo",
                RetentionAmount = 1500.00m,
                IsDelivered = false,
                IsReleased = false,
                ReasonOrNotes = "Pendiente sello de recibido en caseta de destino",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12)
            });

            settlement2.AuditComments.Add(new OperatorTripSettlementAuditComment
            {
                CompanyId = companyId,
                CommentType = "ALERTA_RETENCION",
                CommentText = "Retención preventiva de $1,500.00 aplicada por falta de POD firmado.",
                StatusBefore = null,
                StatusAfter = "BORRADOR",
                AuthorUserName = "sistema_auditor",
                AuthorRole = "Sistema",
                CreatedBy = "SEED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12)
            });

            dbContext.OperatorTripSettlements.AddRange(settlement1, settlement2);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
