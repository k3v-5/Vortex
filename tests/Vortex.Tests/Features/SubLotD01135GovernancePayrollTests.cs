// —————————————————————————————————————————————————————————————————————————————
// <copyright file="SubLotD01135GovernancePayrollTests.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features
{
    public class SubLotD01135GovernancePayrollTests
    {
        private static (VortexDbContext db, CorporateGovernanceService govService, PayrollService payrollService) CreateHarness()
        {
            var options = new DbContextOptionsBuilder<VortexDbContext>()
                .UseInMemoryDatabase(databaseName: $"SubLotD01135GovPay_{Guid.NewGuid()}")
                .Options;

            var db = new VortexDbContext(options);
            var tenantCtxMock = new Mock<ITenantContext>();
            tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
            tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
            var tenantCtx = tenantCtxMock.Object;

            var govService = new CorporateGovernanceService(
                db,
                Mock.Of<ITenantPolicyProvider>(),
                tenantCtx,
                NullLogger<CorporateGovernanceService>.Instance
            );

            var payrollService = new PayrollService(
                db,
                Mock.Of<ITenantPolicyProvider>(),
                tenantCtx,
                Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
                Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
                Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
                Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
                Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
                Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>()
            );

            return (db, govService, payrollService);
        }

        [Fact]
        public async Task L692_StatutoryHolidayCalendar_SaveAndQuery_WorksCorrectly()
        {
            var (db, govService, _) = CreateHarness();

            var saveReq = new SaveHolidayCalendarDayRequest(
                CompanyId: 1,
                FiscalYear: 2026,
                FiscalMonth: 12,
                DayNumber: 25,
                HolidayDate: new DateTime(2026, 12, 25),
                HolidayName: "Navidad",
                IsStatutoryHoliday: true,
                IsHalfDay: false,
                IsMandatoryBankingRestDay: true,
                OvertimePremiumMultiplier: 3.0000m,
                OperationalImpactLevel: "ALTO",
                Notes: "Inhábil obligatorio según LFT Art. 74"
            );

            var saveRes = await govService.SaveStatutoryHolidayCalendarDayAsync(saveReq);
            saveRes.IsSuccess.Should().BeTrue();
            saveRes.Value!.HolidayName.Should().Be("Navidad");
            saveRes.Value.OvertimePremiumMultiplier.Should().Be(3.0000m);

            var queryReq = new HolidayCalendarFilterRequest(CompanyId: 1, FiscalYear: 2026, FiscalMonth: 12);
            var queryRes = await govService.GetStatutoryHolidayCalendarAsync(queryReq);

            queryRes.IsSuccess.Should().BeTrue();
            queryRes.Value.Should().HaveCount(1);
            queryRes.Value![0].DayNumber.Should().Be(25);
            queryRes.Value[0].IsStatutoryHoliday.Should().BeTrue();
        }

        [Fact]
        public async Task L693_OperatorTaxRateAdjustment_AuthorizeAndRemove_WorksCorrectly()
        {
            var (db, _, payrollService) = CreateHarness();

            var authReq = new AuthorizeOperatorTaxAdjustmentRequest(
                CompanyId: 1,
                OperatorId: 701,
                OperatorCode: "OP-701",
                OperatorFullName: "CARLOS RAMIREZ LOPEZ",
                InfonavitCreditNumber: "INF-998877",
                HasInfonavitCredit: true,
                InfonavitRetentionRateOrAmount: 2500.5000m,
                TaxRegimeCode: "612",
                CurrentIsrRetentionRate: 16.0000m,
                RequestedIsrRetentionRate: 12.5000m,
                AdjustmentReason: "Ajuste por recálculo anual de subsidio",
                EffectiveStartDateUtc: DateTime.UtcNow,
                AuthorizationNotes: "Aprobado por gerencia de nómina"
            );

            var authRes = await payrollService.AuthorizeOperatorTaxAdjustmentAsync(authReq);
            authRes.IsSuccess.Should().BeTrue();
            authRes.Value!.AuthorizationStatus.Should().Be("AUTORIZADO");
            authRes.Value.RequestedIsrRetentionRate.Should().Be(12.5000m);

            var listReq = new OperatorTaxAdjustmentFilterRequest(CompanyId: 1, OperatorNameOrCode: "CARLOS");
            var listRes = await payrollService.GetOperatorTaxRateAdjustmentsAsync(listReq);
            listRes.IsSuccess.Should().BeTrue();
            listRes.Value.Should().HaveCount(1);

            var removeReq = new RemoveOperatorTaxAdjustmentRequest(CompanyId: 1, RecordId: authRes.Value.Id, RemovalReason: "Baja temporal de operador");
            var removeRes = await payrollService.RemoveOperatorTaxAdjustmentAsync(removeReq);
            removeRes.IsSuccess.Should().BeTrue();

            var listAfter = await payrollService.GetOperatorTaxRateAdjustmentsAsync(new OperatorTaxAdjustmentFilterRequest(CompanyId: 1, AuthorizationStatus: "CANCELADO"));
            listAfter.IsSuccess.Should().BeTrue();
            listAfter.Value.Should().HaveCount(1);
        }
    }
}
