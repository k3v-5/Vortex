using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class OccupationalHealthIncidentAgreementsParityTests
{
    private (VortexDbContext dbContext, OccupationalHealthAndQualityService service) CreateContextAndService(string dbName, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor.incidencias@vortextransportes.mx");

        var dbContext = new VortexDbContext(options, tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultOccupationalHealthAndQualityPolicy>();
        serviceCollection.AddTransient<StrictProfileOccupationalHealthAndQualityPolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);

        var service = new OccupationalHealthAndQualityService(
            dbContext,
            policyProvider,
            tenantContext: tenantContextMock.Object);

        return (dbContext, service);
    }

    [Fact]
    public async Task SaveIncidentAgreementCatalogItem_ShouldFail_WhenNameIsEmpty_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(SaveIncidentAgreementCatalogItem_ShouldFail_WhenNameIsEmpty_ParityTest));

        var request = new SaveIncidentAgreementCatalogRequest(
            Id: 0,
            CompanyId: 1,
            Name: "   ",
            Description: "Acuerdo de tolerancia por retardo en primer turno"
        );

        var result = await service.SaveIncidentAgreementCatalogItemAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Favor de capturar el Nombre");
    }

    [Fact]
    public async Task SaveIncidentAgreementCatalogItem_ShouldFail_WhenDescriptionIsEmpty_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(SaveIncidentAgreementCatalogItem_ShouldFail_WhenDescriptionIsEmpty_ParityTest));

        var request = new SaveIncidentAgreementCatalogRequest(
            Id: 0,
            CompanyId: 1,
            Name: "Tolerancia Retardo",
            Description: ""
        );

        var result = await service.SaveIncidentAgreementCatalogItemAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Favor de capturar la Descripción");
    }

    [Fact]
    public async Task SaveIncidentAgreementCatalogItem_ShouldCreateNewItem_WhenIdIsZero_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(SaveIncidentAgreementCatalogItem_ShouldCreateNewItem_WhenIdIsZero_ParityTest));

        var request = new SaveIncidentAgreementCatalogRequest(
            Id: 0,
            CompanyId: 1,
            Name: "Acuerdo Conciliatorio Falta Justificada",
            Description: "Acuerdo conciliatorio suscrito con representación sindical por causa médica"
        );

        var result = await service.SaveIncidentAgreementCatalogItemAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().BeGreaterThan(0);
        result.Value.Name.Should().Be("Acuerdo Conciliatorio Falta Justificada");
        result.Value.Status.Should().Be("ACTIVO");

        var stored = await dbContext.HealthAndQualityLookupItems.FirstOrDefaultAsync(l => l.Id == result.Value.Id);
        stored.Should().NotBeNull();
        stored!.CategoryGroup.Should().Be("ACUERDO_INCIDENCIA");
        stored.CreatedBy.Should().Be("auditor.incidencias@vortextransportes.mx");
        stored.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public async Task SaveIncidentAgreementCatalogItem_ShouldUpdateExistingItem_WhenIdIsPositive_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(SaveIncidentAgreementCatalogItem_ShouldUpdateExistingItem_WhenIdIsPositive_ParityTest));

        var initial = new HealthAndQualityLookupItem
        {
            CompanyId = 1,
            CategoryGroup = "ACUERDO_INCIDENCIA",
            Code = "ACU-001",
            Name = "Acta Administrativa Amonestacion",
            Description = "Amonestación verbal sin suspensión laboral",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "rh_admin"
        };
        dbContext.HealthAndQualityLookupItems.Add(initial);
        await dbContext.SaveChangesAsync();

        var updateRequest = new SaveIncidentAgreementCatalogRequest(
            Id: initial.Id,
            CompanyId: 1,
            Name: "Acta Administrativa Amonestación Escrita",
            Description: "Amonestación formal por escrito con copia a expediente"
        );

        var result = await service.SaveIncidentAgreementCatalogItemAsync(updateRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Acta Administrativa Amonestación Escrita");
        result.Value.Description.Should().Be("Amonestación formal por escrito con copia a expediente");
        result.Value.UpdatedBy.Should().Be("auditor.incidencias@vortextransportes.mx");

        var updated = await dbContext.HealthAndQualityLookupItems.FirstOrDefaultAsync(l => l.Id == initial.Id);
        updated!.Name.Should().Be("Acta Administrativa Amonestación Escrita");
        updated.UpdatedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task SaveIncidentAgreementCatalogItem_ShouldFail_WhenCrossTenantAttempt_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(SaveIncidentAgreementCatalogItem_ShouldFail_WhenCrossTenantAttempt_ParityTest), companyId: 1);

        var foreignItem = new HealthAndQualityLookupItem
        {
            CompanyId = 2,
            CategoryGroup = "ACUERDO_INCIDENCIA",
            Code = "ACU-TENANT2",
            Name = "Convenio Empresa Especializada",
            Description = "Convenio exclusivo de filial de logística especializada",
            Status = "ACTIVO"
        };
        dbContext.HealthAndQualityLookupItems.Add(foreignItem);
        await dbContext.SaveChangesAsync();

        var request = new SaveIncidentAgreementCatalogRequest(
            Id: foreignItem.Id,
            CompanyId: 1,
            Name: "Intento de Modificación Ilegal",
            Description: "Intento de modificar un registro de otra empresa"
        );

        var result = await service.SaveIncidentAgreementCatalogItemAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No tiene autorización para modificar acuerdos de otra empresa.");
    }

    [Fact]
    public async Task DeleteIncidentAgreementCatalogItem_ShouldBlock_WhenAlreadyUtilized_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(DeleteIncidentAgreementCatalogItem_ShouldBlock_WhenAlreadyUtilized_ParityTest));

        var item = new HealthAndQualityLookupItem
        {
            CompanyId = 1,
            CategoryGroup = "ACUERDO_INCIDENCIA",
            Code = "ACU-UTILIZADO",
            Name = "Acuerdo Sanción Conducción Segura",
            Description = "Acuerdo sobre velocidad y descanso",
            Status = "ACTIVO"
        };
        dbContext.HealthAndQualityLookupItems.Add(item);
        await dbContext.SaveChangesAsync();

        var activeAgreement = new WorkerIncidentAgreement
        {
            CompanyId = 1,
            AgreementFolio = "ACTA-202611-001",
            WorkerId = 101,
            WorkerEmployeeNumber = "OP-5501",
            WorkerFullName = "Juan Manuel Pérez",
            IncidentDate = DateTime.UtcNow.AddDays(-5),
            IncidentCategory = "Acuerdo Sanción Conducción Segura",
            DescriptionOfFacts = "Exceso de velocidad registrado por telemetría",
            SettlementTerms = "Compromiso de re-capacitación y monitoreo",
            HumanResourcesRepresentative = "Lic. Carmen Silva",
            UnionRepresentative = "Delegado Sindical Secc. 12",
            Status = "FIRMADO"
        };
        dbContext.WorkerIncidentAgreements.Add(activeAgreement);
        await dbContext.SaveChangesAsync();

        var result = await service.DeleteIncidentAgreementCatalogItemAsync(item.Id);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No es posible eliminar un acuerdo si ya fue utilizado anteriormente.");

        var stillActive = await dbContext.HealthAndQualityLookupItems.FirstOrDefaultAsync(l => l.Id == item.Id);
        stillActive!.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteIncidentAgreementCatalogItem_ShouldSoftDelete_WhenNotUtilized_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(DeleteIncidentAgreementCatalogItem_ShouldSoftDelete_WhenNotUtilized_ParityTest));

        var item = new HealthAndQualityLookupItem
        {
            CompanyId = 1,
            CategoryGroup = "ACUERDO_INCIDENCIA",
            Code = "ACU-DISPONIBLE",
            Name = "Acuerdo Desuso Temporal",
            Description = "Acuerdo no vinculado a incidentes",
            Status = "ACTIVO"
        };
        dbContext.HealthAndQualityLookupItems.Add(item);
        await dbContext.SaveChangesAsync();

        var result = await service.DeleteIncidentAgreementCatalogItemAsync(item.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var softDeleted = await dbContext.HealthAndQualityLookupItems.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == item.Id);
        softDeleted!.IsDeleted.Should().BeTrue();
        softDeleted.Status.Should().Be("BAJA");
        softDeleted.DeletedAtUtc.Should().NotBeNull();
        softDeleted.DeletedBy.Should().Be("auditor.incidencias@vortextransportes.mx");
    }

    [Fact]
    public async Task GetIncidentAgreementCatalogPaged_ShouldFilterByTenantAndName_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(GetIncidentAgreementCatalogPaged_ShouldFilterByTenantAndName_ParityTest), companyId: 1);

        dbContext.HealthAndQualityLookupItems.AddRange(
            new HealthAndQualityLookupItem { CompanyId = 1, CategoryGroup = "ACUERDO_INCIDENCIA", Code = "AC1", Name = "Tolerancia Turno Matutino", Description = "Desc A", Status = "ACTIVO" },
            new HealthAndQualityLookupItem { CompanyId = 1, CategoryGroup = "ACUERDO_INCIDENCIA", Code = "AC2", Name = "Tolerancia Turno Nocturno", Description = "Desc B", Status = "ACTIVO" },
            new HealthAndQualityLookupItem { CompanyId = 1, CategoryGroup = "ACUERDO_INCIDENCIA", Code = "AC3", Name = "Sanción Disciplinaria", Description = "Desc C", Status = "ACTIVO" },
            new HealthAndQualityLookupItem { CompanyId = 2, CategoryGroup = "ACUERDO_INCIDENCIA", Code = "AC4", Name = "Tolerancia Empresa 2", Description = "Desc D", Status = "ACTIVO" },
            new HealthAndQualityLookupItem { CompanyId = 1, CategoryGroup = "ACUERDO_INCIDENCIA", Code = "AC5", Name = "Tolerancia Baja", Description = "Desc E", Status = "BAJA", IsDeleted = true }
        );
        await dbContext.SaveChangesAsync();

        var result = await service.GetIncidentAgreementCatalogPagedAsync(companyId: 1, id: null, name: "Tolerancia", pageNumber: 1, pageSize: 10);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(2);
        result.Value.Items.Should().HaveCount(2);
        int expectedTenantId = 1;
        result.Value.Items.Should().OnlyContain(i => i.Name.Contains("Tolerancia") && i.CompanyId == expectedTenantId && i.Status == "ACTIVO");
    }
}
