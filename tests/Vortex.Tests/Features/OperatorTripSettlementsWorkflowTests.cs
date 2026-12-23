using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features
{
    public class OperatorTripSettlementsWorkflowTests
    {
        private static (OperatorTripSettlementService service, VortexDbContext dbContext) CreateService(int activeCompanyId = 1)
        {
            var tenantMock = new Mock<ITenantContext>();
            tenantMock.Setup(t => t.CurrentCompanyId).Returns(activeCompanyId);
            tenantMock.Setup(t => t.CurrentUser).Returns("AUDITOR_LIQUIDACIONES");

            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase($"Phase126_SettlementWorkflows_{Guid.NewGuid()}")
                .Options;

            var dbContext = new VortexDbContext(options, tenantMock.Object);

            var policyProviderMock = new Mock<ITenantPolicyProvider>();
            policyProviderMock
                .Setup(p => p.GetPolicy<IOperatorTripSettlementPolicy>(1))
                .Returns(new OperatorTripSettlementDefaultPolicy());
            policyProviderMock
                .Setup(p => p.GetPolicy<IOperatorTripSettlementPolicy>(2))
                .Returns(new OperatorTripSettlementStrictPolicy());

            var loggerMock = new Mock<ILogger<OperatorTripSettlementService>>();

            var service = new OperatorTripSettlementService(dbContext, policyProviderMock.Object, tenantMock.Object, loggerMock.Object);
            return (service, dbContext);
        }

        [Fact]
        public async Task Service_CalculateSettlementPreview_ComputesAccurateBalances()
        {
            var (service, _) = CreateService(1);

            var previewReq = new CalculateSettlementPreviewRequest
            {
                CompanyId = 1,
                OperatorId = 10,
                TractorId = 5,
                IsB1CrossBorder = true,
                LoadedKm = 240m,
                EmptyKm = 20m,
                BaseFreightAmount = 18000m,
                ActualFuelLiters = 110m,
                StandardFuelLiters = 100m,
                DieselPricePerLiter = 24.50m,
                Expenses = new List<CreateSettlementExpenseItem>
                {
                    new CreateSettlementExpenseItem
                    {
                        ConceptCode = "ANT-01",
                        ConceptName = "Anticipo de Viaje Transfer",
                        ExpenseCategory = "ANTICIPO",
                        Amount = 1000m
                    },
                    new CreateSettlementExpenseItem
                    {
                        ConceptCode = "CAS-01",
                        ConceptName = "Casetas no IAVE",
                        ExpenseCategory = "COMPROBADO",
                        Amount = 450m
                    }
                },
                DocumentHolds = new List<CreateSettlementDocumentHoldItem>
                {
                    new CreateSettlementDocumentHoldItem
                    {
                        DocumentType = "POD_ORIGINAL",
                        DocumentDescription = "POD pendiente de firma del cliente",
                        RetentionAmount = 1500.00m,
                        TripAssignmentOrderId = 101,
                        TripFolio = "VIA-001"
                    }
                }
            };

            var preview = await service.CalculateSettlementPreviewAsync(previewReq);

            preview.Should().NotBeNull();
            preview.GrossPayAmount.Should().BeGreaterThan(0m);
            preview.SafetyBonusAmount.Should().Be(500.00m);
            preview.CrossBorderBonusAmount.Should().Be(900.00m);
            preview.TotalAdvancesDeduction.Should().Be(1000.00m);
            preview.TotalRetainedDocumentAmount.Should().Be(1500.00m);
            preview.HasPendingPodHold.Should().BeTrue();
            preview.NetPayableAmount.Should().Be(
                preview.GrossPayAmount -
                (preview.TotalAdvancesDeduction + preview.TotalExpensesDeduction + preview.FuelDeductionAmount + preview.TotalRetainedDocumentAmount));
        }

        [Fact]
        public async Task Service_CreateSettlement_And_AuthorizeSettlement_FullLifecycle()
        {
            var (service, _) = CreateService(1);

            var periodReq = new CreateSettlementPeriodRequest
            {
                CompanyId = 1,
                FiscalYear = 2026,
                Month = 10,
                PeriodNumber = 42,
                PeriodType = "SEMANAL",
                PeriodName = "Semana 42 - Octubre 2026",
                StartDateUtc = DateTime.UtcNow.AddDays(-7),
                EndDateUtc = DateTime.UtcNow,
                CutoffDateUtc = DateTime.UtcNow
            };

            var periodRes = await service.CreateSettlementPeriodAsync(periodReq);
            periodRes.IsSuccess.Should().BeTrue();
            var periodId = periodRes.Value.Id;

            var createReq = new CreateOperatorTripSettlementRequest
            {
                CompanyId = 1,
                SettlementPeriodId = periodId,
                OperatorId = 15,
                OperatorName = "Juan Pérez González",
                TractorId = 32,
                TractorEconomicNumber = "ECO-4401",
                SettlementType = "REGULAR",
                Currency = "MXN",
                ExchangeRate = 1.0000m,
                BankAccount = "1234567890",
                BankClabe = "012180001234567890",
                BankCode = "BBVA",
                Observations = "Liquidación regular semanal",
                Lines = new List<CreateSettlementLineItem>
                {
                    new CreateSettlementLineItem
                    {
                        TripAssignmentOrderId = 201,
                        TripFolio = "TRIP-2026-201",
                        WaybillNumber = "CP-4401",
                        OriginLocation = "Saltillo, Coah",
                        DestinationLocation = "Laredo, TX",
                        LoadedKm = 320m,
                        EmptyKm = 30m,
                        BaseFreightAmount = 24000m,
                        IsB1CrossBorder = true,
                        ActualFuelLiters = 140m,
                        StandardFuelLiters = 138m,
                        TrailerPlate = "REM-1102"
                    }
                },
                Expenses = new List<CreateSettlementExpenseItem>
                {
                    new CreateSettlementExpenseItem
                    {
                        ConceptCode = "ANT-VIAJE",
                        ConceptName = "Anticipo viaje frontera",
                        ExpenseCategory = "ANTICIPO",
                        Amount = 800m
                    }
                }
            };

            var createRes = await service.CreateSettlementAsync(createReq);
            createRes.IsSuccess.Should().BeTrue();
            var settlement = createRes.Value;

            settlement.SettlementFolio.Should().StartWith("LIQ-");
            settlement.Status.Should().Be("BORRADOR");
            settlement.Lines.Count.Should().Be(1);
            settlement.NetPayableAmount.Should().BeGreaterThan(0m);

            var authReq = new AuthorizeOperatorTripSettlementRequest
            {
                SettlementId = settlement.Id,
                AuthorizingUser = "AUDITOR_GERENCIA",
                Notes = "Aprobado conforme a bitácora y comprobantes de ruta"
            };

            var authRes = await service.AuthorizeSettlementAsync(authReq);
            authRes.IsSuccess.Should().BeTrue();
            var authorized = authRes.Value;

            authorized.Status.Should().Be("AUTORIZADO");
            authorized.AuthorizedBy.Should().Be("AUDITOR_GERENCIA");
            authorized.AuthorizedDateUtc.Should().NotBeNull();
            authorized.DigitalStamp.Should().NotBeNullOrWhiteSpace();

            var comments = await service.GetSettlementCommentsAsync(settlement.Id);
            comments.Should().Contain(c => c.CommentType == "AUTORIZACION" && c.AuthorUserName == "AUDITOR_GERENCIA");
        }

        [Fact]
        public async Task Service_ReleaseDocumentHold_UpdatesStatusAndAuditsUser()
        {
            var (service, dbContext) = CreateService(1);

            var hold = new OperatorTripSettlementDocumentHold
            {
                CompanyId = 1,
                OperatorTripSettlementId = 10,
                TripAssignmentOrderId = 101,
                TripFolio = "TRIP-TEST-99",
                DocumentType = "POD_ORIGINAL",
                DocumentDescription = "Evidencia de entrega sellada en destino",
                RetentionAmount = 1500.00m,
                IsReleased = false,
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            dbContext.OperatorTripSettlementDocumentHolds.Add(hold);
            await dbContext.SaveChangesAsync();

            var releaseReq = new ReleaseDocumentHoldRequest
            {
                DocumentHoldId = hold.Id,
                ReleasedBy = "MESA_CONTROL_DOCS",
                ReceivedBy = "OPERACIONES",
                Notes = "POD recibido con sello y firma física satisfactoria"
            };

            var releaseRes = await service.ReleaseDocumentHoldAsync(releaseReq);
            releaseRes.IsSuccess.Should().BeTrue();

            var updatedHold = await dbContext.OperatorTripSettlementDocumentHolds.FindAsync(hold.Id);
            updatedHold.Should().NotBeNull();
            updatedHold!.IsReleased.Should().BeTrue();
            updatedHold.ReleasedBy.Should().Be("MESA_CONTROL_DOCS");
            updatedHold.ReleaseDateUtc.Should().NotBeNull();
            updatedHold.ReasonOrNotes.Should().Contain("POD recibido con sello");
        }

        [Fact]
        public async Task Service_GenerateNonFiscalLayout_BuildsTxtContentAndDisperses()
        {
            var (service, dbContext) = CreateService(1);

            var period = new OperatorTripSettlementPeriod
            {
                CompanyId = 1,
                FiscalYear = 2026,
                Month = 10,
                PeriodNumber = 43,
                PeriodType = "SEMANAL",
                PeriodName = "Periodo de Dispersión BANCARIA NF",
                StartDateUtc = DateTime.UtcNow.AddDays(-7),
                EndDateUtc = DateTime.UtcNow,
                CutoffDateUtc = DateTime.UtcNow,
                IsClosed = false,
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };
            dbContext.OperatorTripSettlementPeriods.Add(period);

            var settlement = new OperatorTripSettlement
            {
                CompanyId = 1,
                SettlementFolio = "LIQ-DISP-001",
                SettlementPeriodId = period.Id,
                OperatorId = 77,
                OperatorName = "Carlos Mario Morales",
                TractorId = 12,
                TractorEconomicNumber = "ECO-505",
                SettlementType = "REGULAR",
                Status = "AUTORIZADO",
                SettlementDateUtc = DateTime.UtcNow,
                Currency = "MXN",
                NetPayableAmount = 6420.50m,
                BankAccount = "0123456789",
                BankClabe = "012180001234567890",
                BankCode = "BBVA",
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };
            dbContext.OperatorTripSettlements.Add(settlement);
            await dbContext.SaveChangesAsync();

            var layoutReq = new GenerateNonFiscalLayoutRequest
            {
                CompanyId = 1,
                SettlementPeriodId = period.Id,
                BankName = "BBVA",
                LayoutFormat = "BBVA_MULTICASH",
                GeneratedBy = "TESORERIA_VORTEX"
            };

            var layoutRes = await service.GenerateNonFiscalLayoutAsync(layoutReq);
            layoutRes.IsSuccess.Should().BeTrue();
            var layout = layoutRes.Value;

            layout.BatchFolio.Should().StartWith("LAY-");
            layout.Status.Should().Be("GENERADO");
            layout.LayoutFormat.Should().Be("BBVA_MULTICASH");
            layout.TotalDispersedAmount.Should().Be(6420.50m);
            layout.TotalRecords.Should().Be(1);
            layout.FileChecksumSha256.Should().NotBeNullOrWhiteSpace();
        }
    }
}
