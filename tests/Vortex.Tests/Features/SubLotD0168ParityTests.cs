using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0168ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        var pp = new Mock<ITenantPolicyProvider>();

        return new CorporateGovernanceService(
            db,
            pp.Object,
            tenant.Object,
            NullLogger<CorporateGovernanceService>.Instance);
    }

    private static EmployeeSavingsAndCafeteriaService CreateCafeteriaService(VortexDbContext db, int companyId, string user = "ADMIN")
    {
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns(user);

        return new EmployeeSavingsAndCafeteriaService(
            db,
            tenant.Object,
            NullLogger<EmployeeSavingsAndCafeteriaService>.Instance,
            new CreateSavingsContributionRequestValidator(),
            new CreateSavingsPeriodCycleValidator(),
            new RequestSavingsLoanApplicationValidator(),
            new TripartiteApproveLoanValidator(),
            new CreateCafeteriaMenuItemValidator(),
            new IssueMealTicketValidator(),
            new CalculateOperatorAnnualDeductionValidator());
    }

    private static BillingAndSatPaymentService CreateBillingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new BillingAndSatPaymentService(
            db,
            pp.Object,
            NullLogger<BillingAndSatPaymentService>.Instance);
    }

    [Fact]
    public async Task SystemStartupMessages_Crud_EnforcesLegacyValidationAndAudit()
    {
        using var db = CreateDb(nameof(SystemStartupMessages_Crud_EnforcesLegacyValidationAndAudit));
        var svc = CreateGovernanceService(db, 10);

        var emptyFail = await svc.SaveSystemStartupMessageLegacyAsync(10, new SaveSystemStartupMessageRequest(0, "", null, null, null), "ADMIN");
        emptyFail.IsSuccess.Should().BeFalse();
        emptyFail.Error.Should().Be("El mensaje es requerido.");

        var saveResult = await svc.SaveSystemStartupMessageLegacyAsync(10, new SaveSystemStartupMessageRequest(0, "Bienvenidos al sistema", null, null, "MUY IMPORTANTE"), "ADMIN");
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.Message.Should().Be("Bienvenidos al sistema");
        saveResult.Value.Priority.Should().Be("MUY IMPORTANTE");
        saveResult.Value.Status.Should().Be("ACTIVO");

        int id = saveResult.Value.Id;

        var getResult = await svc.GetSystemStartupMessageLegacyByIdAsync(10, id);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.Id.Should().Be(id);

        var list = await svc.ListSystemStartupMessagesLegacyAsync(10);
        list.IsSuccess.Should().BeTrue();
        list.Value!.Should().ContainSingle(m => m.Id == id);

        var delResult = await svc.DeleteSystemStartupMessageLegacyAsync(10, id, "ADMIN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be("Registro eliminado.");

        var listAfterDel = await svc.ListSystemStartupMessagesLegacyAsync(10);
        listAfterDel.IsSuccess.Should().BeTrue();
        listAfterDel.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task SystemNavigationMenu_ValidationAndCrud_EnforcesReportRules()
    {
        using var db = CreateDb(nameof(SystemNavigationMenu_ValidationAndCrud_EnforcesReportRules));
        var svc = CreateGovernanceService(db, 15);

        var noTitle = await svc.SaveSystemNavigationMenuLegacyAsync(15, new SaveSystemNavigationMenuRequest(0, null, "", true, "MOD-1", null, null, 1, 1, null, null, null, null, null, false, null, null), "ADMIN");
        noTitle.IsSuccess.Should().BeFalse();
        noTitle.Error.Should().Be("El título del módulo es requerido.");

        var invalidReport = await svc.SaveSystemNavigationMenuLegacyAsync(15, new SaveSystemNavigationMenuRequest(0, null, "Reporte Ventas", true, "MOD-RPT", null, null, 1, 1, null, null, null, null, null, true, 0, null), "ADMIN");
        invalidReport.IsSuccess.Should().BeFalse();
        invalidReport.Error.Should().Be("Cuando  Es Reporte Genérico debes seleccionar el Reporte");

        var validReport = await svc.SaveSystemNavigationMenuLegacyAsync(15, new SaveSystemNavigationMenuRequest(0, null, "Reporte Ventas", true, "MOD-RPT", null, null, 1, 1, null, null, null, null, null, true, 55, "RPT_VENTAS_V1"), "ADMIN");
        validReport.IsSuccess.Should().BeTrue();
        validReport.Value!.Title.Should().Be("Reporte Ventas");
        validReport.Value.IsGenericReport.Should().BeTrue();

        int id = validReport.Value.Id;

        var list = await svc.ListSystemNavigationMenusLegacyAsync(15);
        list.IsSuccess.Should().BeTrue();
        list.Value!.Should().ContainSingle(m => m.Id == id);

        var delResult = await svc.DeleteSystemNavigationMenuLegacyAsync(15, id, "ADMIN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Contain("fue Eliminado!.");
    }

    [Fact]
    public async Task CafeteriaDiningMenu_CrudAndPhoto_EnforcesLegacyPhrasing()
    {
        using var db = CreateDb(nameof(CafeteriaDiningMenu_CrudAndPhoto_EnforcesLegacyPhrasing));
        var svc = CreateCafeteriaService(db, 20);

        var emptyName = await svc.SaveDiningMenuItemLegacyAsync(new SaveCafeteriaDiningMenuItemRequest(0, "", "Desc", 45m, null), "CHEF", 20);
        emptyName.IsSuccess.Should().BeFalse();
        emptyName.Error.Should().Be("El nombre del platillo es requerido.");

        var saveResult = await svc.SaveDiningMenuItemLegacyAsync(new SaveCafeteriaDiningMenuItemRequest(0, "CHILAQUILES VERDES", "Con pollo y queso", 65m, "/img/chilaquiles.jpg"), "CHEF", 20);
        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.Name.Should().Be("CHILAQUILES VERDES");
        saveResult.Value.Price.Should().Be(65m);
        saveResult.Value.HasPhoto.Should().BeTrue();

        int id = saveResult.Value.Id;

        var getResult = await svc.GetDiningMenuItemLegacyByIdAsync(id, 20);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.Id.Should().Be(id);

        var clearPhoto = await svc.ClearDiningMenuItemPhotoLegacyAsync(id, "CHEF", 20);
        clearPhoto.IsSuccess.Should().BeTrue();
        clearPhoto.Value.Should().Be("Foto eliminada correctamente.");

        var afterClear = await svc.GetDiningMenuItemLegacyByIdAsync(id, 20);
        afterClear.Value!.HasPhoto.Should().BeFalse();

        var delResult = await svc.DeleteDiningMenuItemLegacyAsync(id, "CHEF", 20);
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Be("¡Menú eliminado correctamente!");
    }

    [Fact]
    public async Task PaymentMethodLegacy_SaveAndGet_EnforcesSatVigency()
    {
        using var db = CreateDb(nameof(PaymentMethodLegacy_SaveAndGet_EnforcesSatVigency));
        var svc = CreateBillingService(db);

        var invalidDates = await svc.SavePaymentMethodLegacyAsync(new SavePaymentMethodLegacyRequest(
            0,
            25,
            "Transferencia electrónica de fondos",
            "03",
            DateTime.UtcNow.Date.AddDays(10),
            DateTime.UtcNow.Date,
            "ADMIN"));

        invalidDates.IsSuccess.Should().BeFalse();
        invalidDates.Error.Should().Be("La fecha fin de vigencia no puede ser menor a la fecha inicio de vigencia.");

        var validSave = await svc.SavePaymentMethodLegacyAsync(new SavePaymentMethodLegacyRequest(
            0,
            25,
            "Transferencia electrónica de fondos",
            "03",
            DateTime.UtcNow.Date.AddYears(-1),
            DateTime.UtcNow.Date.AddYears(5),
            "ADMIN"));

        validSave.IsSuccess.Should().BeTrue();
        validSave.Value!.Code.Should().Be("03");
        validSave.Value.Description.Should().Be("Transferencia electrónica de fondos");

        int id = validSave.Value.Id;

        var getResult = await svc.GetPaymentMethodLegacyByIdAsync(25, id);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value!.Id.Should().Be(id);
    }

    [Fact]
    public async Task PaymentModalities_ConsolidatedLegacyTerm_MatchesContract()
    {
        using var db = CreateDb(nameof(PaymentModalities_ConsolidatedLegacyTerm_MatchesContract));
        var svc = CreateBillingService(db);

        var notFound = await svc.GetPaymentMethodLegacyByIdAsync(30, 9999);
        notFound.IsSuccess.Should().BeFalse();
        notFound.Error.Should().Be("Forma de pago no encontrada.");

        var saveResult = await svc.SavePaymentMethodLegacyAsync(new SavePaymentMethodLegacyRequest(
            0,
            30,
            "Por definir",
            "99",
            null,
            null,
            "ADMIN"));

        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.Code.Should().Be("99");

        var delResult = await svc.DeletePaymentMethodLegacyAsync(30, saveResult.Value.Id, "ADMIN");
        delResult.IsSuccess.Should().BeTrue();
        delResult.Value.Should().Contain("fue Eliminado!.");
    }
}
