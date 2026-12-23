using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetAccessoryParityTests
{
    private (VortexDbContext dbContext, FleetAccessoryAndEquipmentService service) CreateContextAndService(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor.accesorios@vortextransportes.mx");

        var dbContext = new VortexDbContext(options, tenantContextMock.Object);

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IFleetAccessoryAndEquipmentPolicy>(1))
            .Returns(new DefaultFleetAccessoryPolicy());
        policyMock.Setup(p => p.GetPolicy<IFleetAccessoryAndEquipmentPolicy>(2))
            .Returns(new StrictProfileFleetAccessoryPolicy());

        var service = new FleetAccessoryAndEquipmentService(
            dbContext,
            policyMock.Object,
            new CreateFleetAccessoryValidator(),
            new UpdateFleetAccessoryValidator(),
            new AssignAccessoryValidator(),
            new TransferAccessoryValidator(),
            new ReturnAccessoryValidator(),
            new RecordInspectionComplianceValidator()
        );

        return (dbContext, service);
    }

    [Fact]
    public async Task CreateAccessory_CategorizesAsTractor_WhenTractorAccessory_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateAccessory_CategorizesAsTractor_WhenTractorAccessory_ParityTest));

        var request = new CreateFleetAccessoryRequest(
            Code: "FARO-NIEBLA-TR",
            Name: "Faros de Niebla LED Frontales",
            Category: FleetAccessoryCategory.Tractor,
            FamilyClassification: "Iluminación",
            SubClassification: "Faros Auxiliares",
            IsLightOrElectrical: true,
            DefaultLocation: "Defensa Delantera",
            RequiredQuantityInspection: 2,
            InspectionOrder: 1,
            IsMandatoryNom068: false,
            IsMandatoryCtpat: false,
            EstimatedValueMxn: 4500.00m,
            Observations: "Faros auxiliares de alta penetración"
        );

        var result = await service.CreateAccessoryAsync(1, request, "auditor.accesorios@vortextransportes.mx");

        result.IsSuccess.Should().BeTrue();
        result.Value.Category.Should().Be(FleetAccessoryCategory.Tractor);
        result.Value.IsLightOrElectrical.Should().BeTrue();
        result.Value.DefaultLocation.Should().Be("Defensa Delantera");

        var stored = await dbContext.FleetAccessories.FirstOrDefaultAsync(a => a.Id == result.Value.Id);
        stored.Should().NotBeNull();
        stored!.IsDeleted.Should().BeFalse();
        stored.CreatedBy.Should().Be("auditor.accesorios@vortextransportes.mx");
    }

    [Fact]
    public async Task CreateAccessory_CategorizesAsTrailerBox_WhenTrailerBoxAccessory_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateAccessory_CategorizesAsTrailerBox_WhenTrailerBoxAccessory_ParityTest));

        var request = new CreateFleetAccessoryRequest(
            Code: "LUZ-LATERAL-CJ",
            Name: "Lámpara Gálibo Lateral Ámbar",
            Category: FleetAccessoryCategory.TrailerBox,
            FamilyClassification: "Iluminación",
            SubClassification: "Gálibo y Perímetro",
            IsLightOrElectrical: true,
            DefaultLocation: "Costado Izquierdo",
            RequiredQuantityInspection: 5,
            InspectionOrder: 3,
            IsMandatoryNom068: true,
            IsMandatoryCtpat: false,
            EstimatedValueMxn: 650.00m,
            Observations: "Luz de advertencia lateral para semirremolque"
        );

        var result = await service.CreateAccessoryAsync(1, request, "auditor.accesorios@vortextransportes.mx");

        result.IsSuccess.Should().BeTrue();
        result.Value.Category.Should().Be(FleetAccessoryCategory.TrailerBox);
        result.Value.IsLightOrElectrical.Should().BeTrue();
        result.Value.DefaultLocation.Should().Be("Costado Izquierdo");
    }

    [Fact]
    public async Task CreateAccessory_ShouldFail_WhenDuplicateCodeInSameCompany_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateAccessory_ShouldFail_WhenDuplicateCodeInSameCompany_ParityTest));

        var req1 = new CreateFleetAccessoryRequest("ACC-UNIC-01", "Accesorio A", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 500m, "");
        var req2 = new CreateFleetAccessoryRequest("ACC-UNIC-01", "Accesorio B", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 700m, "");

        var res1 = await service.CreateAccessoryAsync(1, req1, "admin");
        var res2 = await service.CreateAccessoryAsync(1, req2, "admin");

        res1.IsSuccess.Should().BeTrue();
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Be("Ya existe un accesorio con la clave 'ACC-UNIC-01' en esta empresa.");
    }

    [Fact]
    public async Task CreateAccessory_AllowsSameCodeInDifferentCompany_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(CreateAccessory_AllowsSameCodeInDifferentCompany_ParityTest));

        var req1 = new CreateFleetAccessoryRequest("ACC-MULTI-01", "Accesorio Empresa 1", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 500m, "");
        var req2 = new CreateFleetAccessoryRequest("ACC-MULTI-01", "Accesorio Empresa 2", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 500m, "");

        var res1 = await service.CreateAccessoryAsync(1, req1, "admin");
        var res2 = await service.CreateAccessoryAsync(2, req2, "admin");

        res1.IsSuccess.Should().BeTrue();
        res2.IsSuccess.Should().BeTrue();
        res1.Value.CompanyId.Should().Be(1);
        res2.Value.CompanyId.Should().Be(2);
    }

    [Fact]
    public async Task UpdateAccessory_ShouldFail_WhenCrossTenantAttempt_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(UpdateAccessory_ShouldFail_WhenCrossTenantAttempt_ParityTest));

        var initial = await service.CreateAccessoryAsync(2, new CreateFleetAccessoryRequest("ACC-FILIAL-2", "Accesorio Filial", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 800m, ""), "admin");

        var updateReq = new UpdateFleetAccessoryRequest("Modificación Ilegal", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, false, false, 900m, "", FleetAccessoryStatus.Active);
        var result = await service.UpdateAccessoryAsync(1, initial.Value.Id, updateReq, "admin");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Accesorio no encontrado o no pertenece a la empresa solicitante.");
    }

    [Fact]
    public async Task DeleteAccessory_ShouldBlock_WhenActiveAssignmentExists_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(DeleteAccessory_ShouldBlock_WhenActiveAssignmentExists_ParityTest));

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("CAND-TRAIL", "Candado Satelital", FleetAccessoryCategory.TrailerBox, "", "", true, "", 1, 1, false, true, 8000m, ""), "admin");

        var assignment = new VehicleAccessoryAssignment
        {
            CompanyId = 1,
            Folio = "ASG-202611-001",
            AccessoryId = acc.Value.Id,
            AccessoryCode = acc.Value.Code,
            AccessoryName = acc.Value.Name,
            TargetType = AccessoryAssignmentTargetType.TrailerBox,
            VehicleEcoNumber = "BOX-550",
            PhysicalCondition = AccessoryPhysicalCondition.Good,
            AssignedQuantity = 1,
            Status = AccessoryAssignmentStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };
        dbContext.VehicleAccessoryAssignments.Add(assignment);
        await dbContext.SaveChangesAsync();

        var deleteResult = await service.DeleteAccessoryAsync(1, acc.Value.Id, "admin");

        deleteResult.IsSuccess.Should().BeFalse();
        deleteResult.Error.Should().Be("No se puede eliminar el accesorio porque tiene asignaciones activas en unidades u operadores.");
    }

    [Fact]
    public async Task DeleteAccessory_ShouldSoftDelete_WhenNoActiveAssignments_ParityTest()
    {
        var (dbContext, service) = CreateContextAndService(nameof(DeleteAccessory_ShouldSoftDelete_WhenNoActiveAssignments_ParityTest));

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("EXT-DISPONIBLE", "Extintor 10kg Libre", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, true, false, 1200m, ""), "admin");

        var deleteResult = await service.DeleteAccessoryAsync(1, acc.Value.Id, "auditor.accesorios@vortextransportes.mx");

        deleteResult.IsSuccess.Should().BeTrue();
        deleteResult.Value.Should().BeTrue();

        var softDeleted = await dbContext.FleetAccessories.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.Id == acc.Value.Id);
        softDeleted!.IsDeleted.Should().BeTrue();
        softDeleted.DeletedAtUtc.Should().NotBeNull();
        softDeleted.DeletedBy.Should().Be("auditor.accesorios@vortextransportes.mx");
    }
}
