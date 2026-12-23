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
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave19LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave19Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2529ToL2556_YardVacationsMassLiquidationErrorTicketsAndBitacora_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var vac = new EmployeeVacationRequest
        {
            CompanyId = CompanyOne,
            EmployeeId = 3,
            EmployeeFullName = "Luis Mena",
            RequestFolio = "VAC-19",
            StartDateUtc = DateTime.UtcNow.Date,
            EndDateUtc = DateTime.UtcNow.Date.AddDays(3),
            ReturnToWorkDateUtc = DateTime.UtcNow.Date.AddDays(4),
            DaysRequested = 3,
            Status = VacationRequestStatus.Solicitada,
            CreatedBy = "seed"
        };
        ctx.EmployeeVacationRequests.Add(vac);
        ctx.DriverPayrollSettlements.Add(new DriverPayrollSettlement
        {
            CompanyId = CompanyOne,
            SettlementFolio = "LIQ-M19",
            DriverEmployeeId = 3,
            DriverFullName = "Luis Mena",
            TotalDistanceKm = 920m,
            CreatedBy = "seed"
        });
        ctx.ServiceDeskTickets.Add(new ServiceDeskTicket
        {
            CompanyId = CompanyOne,
            TicketFolio = "ERR-19",
            Title = "Error timbrado carta porte",
            Description = "Detalle error",
            Status = "Abierto",
            CreatedBy = "seed"
        });
        var trip = new TripLog
        {
            CompanyId = CompanyOne,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "BIT-19",
            Origin = "MTY",
            Destination = "QRO",
            ScheduledDepartureUtc = DateTime.UtcNow.Date,
            ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
            CurrentStatus = OperationalTripStatus.EN_TRANSITO
        };
        ctx.TripLogs.Add(trip);
        await ctx.SaveChangesAsync();

        var yardSvc = new YardManagementService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<YardManagementService>.Instance);
        (await yardSvc.ExportYardReportWave19Async(CompanyOne, null))
            .Error.Should().Be("Seleccione primero un patio para exportar.");
        (await yardSvc.SaveOrDeleteYardExitWave19Async(new YardExitWave19Request(CompanyOne, 1, "ECO-19", "Luis Mena", "SAVE")))
            .Value.Should().Be("El Registro ha sigo Guardado!.");
        var gateId = await ctx.YardGateAccesses.Select(a => a.Id).FirstAsync();
        (await yardSvc.SaveOrDeleteYardExitWave19Async(new YardExitWave19Request(CompanyOne, 1, "ECO-19", "Luis Mena", "DELETE", gateId)))
            .Value.Should().Be("El Registro ha sigo Eliminado!.");
        (await yardSvc.ExportYardReportWave19Async(CompanyOne, 1)).IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.AuthorizeVacationOrWorkerStampingWave19Async(new VacationOrWorkerStampingWave19Request(CompanyOne, 3, "VAC_AUTH".Replace("VAC_AUTH", "VACATION_AUTH"), vac.Id)))
            .Value.Should().Contain("autorizadas por RH");

        var drvSvc = new DriverSettlementPayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<AuthorizeDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<RevokeDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<CancelDriverPayrollSettlementDto>>(),
            Mock.Of<IValidator<AddSettlementBonusDto>>(),
            Mock.Of<IValidator<AddSettlementExpenseDto>>(),
            Mock.Of<IValidator<AuditSettlementDocumentDto>>(),
            Mock.Of<IValidator<GenerateBankBatchDto>>());
        (await drvSvc.GetMassLiquidationReportWave19Async(CompanyOne)).Value.Should().ContainSingle(x => x.Folio == "LIQ-M19");

        var sdSvc = new ServiceDeskService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await sdSvc.GetProjectErrorTicketsReportWave19Async(CompanyOne, "timbrado")).Value.Should().ContainSingle(t => t.TicketFolio == "ERR-19");

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        var bRes = await aoSvc.UpdateBitacoraLoadingOrUnloadingWave19Async(new BitacoraTrackingStatusWave19Request(CompanyOne, trip.Id, "CARGANDO", "Patio Norte"));
        bRes.IsSuccess.Should().BeTrue();
        bRes.Value.Should().Contain("CARGANDO");

        new ReviewPettyCashOrTravelVouchersWave19RequestValidator()
            .Validate(new ReviewPettyCashOrTravelVouchersWave19Request(CompanyOne, "VIATICOS", true, Array.Empty<int>())).IsValid.Should().BeFalse();
    }
}
