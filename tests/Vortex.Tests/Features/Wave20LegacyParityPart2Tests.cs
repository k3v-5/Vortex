using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave20LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave20Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L2579ToL2602_TransferGastosWorkboardOperatorPartsAndGeoCatalogs_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var adv = new TravelExpenseAdvance
        {
            CompanyId = CompanyOne,
            Folio = "ANT-20",
            EmployeeId = 1,
            EmployeeFullName = "Carlos",
            VehicleUnitCode = "ECO-20",
            RequestedAmount = 2000m,
            DisbursedAmount = 2000m,
            Status = TravelExpenseStatus.Dispersado,
            CreatedBy = "seed"
        };
        ctx.TravelExpenseAdvances.Add(adv);
        var ticket = new ServiceDeskTicket
        {
            CompanyId = CompanyOne,
            TicketFolio = "WB-20",
            Title = "Tablero TI",
            Description = "Revision tablero",
            Status = "Abierto",
            CreatedBy = "seed"
        };
        ctx.ServiceDeskTickets.Add(ticket);
        var wo = new WorkOrder(CompanyOne, "OS-20", "CORRECTIVO", 1, "ECO-20", 1, "TALLER", 800, "Refaccion", null, "seed");
        ctx.WorkOrders.Add(wo);
        ctx.StateProvinces.Add(new StateProvinceRecord
        {
            CompanyId = CompanyOne,
            CountryId = 1,
            CountryCode = "MEX",
            SatStateCode = "NLE",
            Name = "Nuevo Leon",
            CapitalCity = "Monterrey",
            IsActive = true,
            CreatedBy = "seed"
        });
        ctx.Municipalities.Add(new MunicipalityRecord
        {
            CompanyId = CompanyOne,
            StateProvinceId = 1,
            StateProvinceCode = "NLE",
            SatMunicipalityCode = "039",
            Name = "Monterrey",
            IsActive = true,
            CreatedBy = "seed"
        });
        ctx.GeographicLocalities.Add(new GeographicLocality
        {
            CompanyId = CompanyOne,
            LocalityCode = "64000",
            Name = "Centro Monterrey",
            State = "NLE",
            Municipality = "Monterrey",
            PostalCode = "64000",
            CreatedBy = "seed"
        });
        await ctx.SaveChangesAsync();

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
        (await drvSvc.TransferOrInspectDriverExpenseAdvanceWave20Async(new TransferDriverExpenseDepositWave20Request(CompanyOne, null, adv.Id, 2000m)))
            .Error.Should().Be("Favor de seleccionar una bitacora.");
        (await drvSvc.TransferOrInspectDriverExpenseAdvanceWave20Async(new TransferDriverExpenseDepositWave20Request(CompanyOne, 10, null, 2000m)))
            .Error.Should().Be("Favor de seleccionar una deposito por favor");
        (await drvSvc.TransferOrInspectDriverExpenseAdvanceWave20Async(new TransferDriverExpenseDepositWave20Request(CompanyOne, 10, adv.Id, 2000m)))
            .IsSuccess.Should().BeTrue();

        var sdSvc = new ServiceDeskService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await sdSvc.ProcessWorkboardPdfOrTicketActionWave20Async(new WorkboardInspectPdfTicketWave20Request(CompanyOne, "CLOSE_TICKET", ticket.Id)))
            .Value.Should().Contain("Cerrado");

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.DispatchWorkshopOperatorPartOrObservationWave20Async(new WorkshopOperatorPartsWave20Request(CompanyOne, wo.Id, 5, null, 10m, "Filtro")))
            .Error.Should().Be("La cantidad no debe estar vacia.");
        (await woSvc.DispatchWorkshopOperatorPartOrObservationWave20Async(new WorkshopOperatorPartsWave20Request(CompanyOne, wo.Id, 5, 12m, 10m, "Filtro")))
            .Error.Should().Be("La cantidad debe ser menor o igual a la existencia.");
        (await woSvc.DispatchWorkshopOperatorPartOrObservationWave20Async(new WorkshopOperatorPartsWave20Request(CompanyOne, wo.Id, 5, 3m, 10m, "Filtro aceite")))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.SearchGeographicCatalogWave20Async(CompanyOne, "STATES", "Nuevo")).Value.Should().ContainSingle(x => x.Code == "NLE");
        (await govSvc.SearchGeographicCatalogWave20Async(CompanyOne, "MUNICIPALITIES", "Monterrey")).Value.Should().ContainSingle(x => x.Code == "039");
        (await govSvc.SearchGeographicCatalogWave20Async(CompanyOne, "LOCALITIES", "64000")).Value.Should().ContainSingle(x => x.Code == "64000");

        new TransferDriverExpenseDepositWave20RequestValidator()
            .Validate(new TransferDriverExpenseDepositWave20Request(CompanyOne, null, 1, 100m)).IsValid.Should().BeFalse();
        new WorkshopOperatorPartsWave20RequestValidator()
            .Validate(new WorkshopOperatorPartsWave20Request(CompanyOne, wo.Id, 1, 5m, 2m, "Obs")).IsValid.Should().BeFalse();
    }
}
