using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class EquipmentChecklistCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken = default)
    {
        var hasTemplates = await dbContext.EquipmentChecklistTemplates
            .AnyAsync(t => t.CompanyId == companyId, cancellationToken);

        if (hasTemplates) return;

        var template = new EquipmentChecklistTemplate
        {
            CompanyId = companyId,
            Code = "CHK-TRAC-PRETRIP-01",
            Title = "Inspección Pre-Viaje Tractocamión y Motor",
            EquipmentType = "TRACTOR",
            Category = "PRE_TRIP",
            VersionNumber = 1,
            Description = "Revisión reglamentaria Físico-Mecánica-SCT y Seguridad antes de salida a ruta.",
            SectionsJson = "[{\"section\":\"Cabina\",\"items\":[\"Luces\",\"Frenos de aire\",\"Cinturón\"]},{\"section\":\"Motor\",\"items\":[\"Nivel aceite\",\"Bandas\",\"Refrigerante\"]}]",
            IsActive = true,
            RequiresSupervisorSign = true,
            EstimatedDurationMinutes = 20
        };
        dbContext.EquipmentChecklistTemplates.Add(template);

        var execution = new EquipmentChecklistExecution
        {
            CompanyId = companyId,
            Folio = "ECL-2026-0001",
            TemplateId = 0,
            EquipmentEconomicNumber = "TR-104",
            EquipmentType = "TRACTOR",
            InspectorName = "Carlos Mendoza",
            ExecutionDateUtc = DateTime.UtcNow.AddHours(-3),
            Status = "COMPLETED",
            ScorePercentage = 98.5m,
            TotalItemsChecked = 24,
            TotalDefectsFound = 0,
            LocationYardOrBase = "Patio Central Monterrey",
            AnswersJson = "{\"Cabina\":{\"Luces\":\"OK\",\"Frenos\":\"OK\"}}",
            InspectorDigitalSignature = "SIG-INSP-88349-SHA256",
            SupervisorDigitalSignature = "SIG-SUP-99120-SHA256",
            ApprovedAtUtc = DateTime.UtcNow.AddHours(-2),
            ApprovedBy = "Ing. Roberto Garza",
            GeneralNotes = "Unidad lista y autorizada para despacho nocturno."
        };
        dbContext.EquipmentChecklistExecutions.Add(execution);

        var plan = new EquipmentActionPlan
        {
            CompanyId = companyId,
            Folio = "ACT-2026-0001",
            ExecutionId = 0,
            EquipmentEconomicNumber = "TR-205",
            Severity = "MEDIUM",
            RootCause = "Desgaste normal de balatas traseras eje motriz",
            CorrectiveAction = "Reemplazo de juego de balatas y calibración de matracas",
            AssignedToTechnician = "Mecánico Juan Perales",
            TargetCompletionDateUtc = DateTime.UtcNow.AddDays(1),
            Status = "OPEN",
            ResolutionNotes = string.Empty
        };
        dbContext.EquipmentActionPlans.Add(plan);

        var taskClass = new TaskClassification
        {
            CompanyId = companyId,
            Code = "TC-BRAKES-01",
            Name = "Sistema Neumático de Frenos",
            VehicleSystem = "BRAKES",
            Description = "Inspección, ajuste y reemplazo de componentes de frenado neumático",
            IsActive = true
        };
        dbContext.TaskClassifications.Add(taskClass);

        var prevClass = new PreventativeClassification
        {
            CompanyId = companyId,
            Code = "PM-SERV-B",
            Name = "Servicio Preventivo B (Medio)",
            IntervalKilometers = 40000,
            IntervalDays = 90,
            SeverityLevel = "MEDIUM",
            ScopeDescription = "Cambio de aceites, filtros secundarios, engrase general y calibración de frenos",
            IsActive = true
        };
        dbContext.PreventativeClassifications.Add(prevClass);

        var taskMaster = new WorkshopTaskMaster
        {
            CompanyId = companyId,
            TaskCode = "TSK-CALIB-BRAKE-01",
            Name = "Calibración y Ajuste de Matracas de Frenos",
            TargetEquipmentType = "TRACTOR",
            TaskClassificationId = 0,
            PreventativeClassificationId = 0,
            StandardHours = 1.5m,
            EstimatedLaborCostMxn = 650.0m,
            RequiresCertification = true,
            BlocksVehicleDispatch = true,
            IsActive = true,
            StandardOperatingProcedure = "Verificar carrera de émbolo menor a 2 pulgadas y aplicar torque conforme a manual de fabricante."
        };
        dbContext.WorkshopTaskMasters.Add(taskMaster);

        var schedTask = new ScheduledTaskAssignment
        {
            CompanyId = companyId,
            AssignmentFolio = "SCH-2026-0001",
            TaskMasterId = 0,
            EquipmentEconomicNumber = "TR-104",
            WorkOrderId = null,
            AssignedTechnician = "Mecánico Juan Perales",
            ScheduledDateUtc = DateTime.UtcNow.AddHours(2),
            Status = "SCHEDULED",
            ActualLaborHours = 0m,
            TechnicianNotes = "Pendiente de ingreso a rampa 2 en cambio de turno."
        };
        dbContext.ScheduledTaskAssignments.Add(schedTask);

        var tool = new WorkshopToolItem
        {
            CompanyId = companyId,
            ToolCode = "TOOL-TORQ-34-01",
            Name = "Torquímetro de Trueno 3/4 pulg 100-600 ft-lb",
            SerialNumber = "SN-TRQ-88319",
            Brand = "Snap-on",
            Model = "QD4R600",
            ToolType = "CALIBRATED_TORQUE",
            AcquisitionCostMxn = 14500.0m,
            RequiresCalibration = true,
            LastCalibrationUtc = DateTime.UtcNow.AddDays(-60),
            NextCalibrationDueUtc = DateTime.UtcNow.AddDays(120),
            Status = "AVAILABLE",
            CurrentLocationOrBay = "Gaveta Especializada Herramientas Taller Central"
        };
        dbContext.WorkshopToolItems.Add(tool);

        var container = new YardContainerInventory
        {
            CompanyId = companyId,
            ContainerNumber = "MAEU-781902-3",
            ContainerType = "DRY_40HC",
            ShippingLineOwner = "Maersk Sealand",
            EntryDateUtc = DateTime.UtcNow.AddHours(-18),
            EntryCondition = "GOOD",
            HasStructuralDamage = false,
            DamageDescription = string.Empty,
            YardBayLocation = "BAHIA-D-14",
            Status = "AVAILABLE",
            InspectedBy = "Inspector Patio Mario Soto"
        };
        dbContext.YardContainerInventories.Add(container);

        var ticket = new ServiceRequestTicket
        {
            CompanyId = companyId,
            Folio = "SRV-2026-0001",
            EquipmentEconomicNumber = "TR-308",
            ServiceCategory = "AIR_LEAK",
            FailureDescription = "Fuga de aire en manguera de alimentación roja hacia remolque",
            ReportedBy = "Operador Pedro Morales",
            RequestDateUtc = DateTime.UtcNow.AddHours(-1),
            Priority = "HIGH",
            Status = "PENDING",
            CurrentLocationOrKm = "Km 58 Autopista Saltillo-Monterrey"
        };
        dbContext.ServiceRequestTickets.Add(ticket);

        var bundle = new AssemblyPreparationBundle
        {
            CompanyId = companyId,
            BundleCode = "ASM-DIFF-EATON-01",
            Name = "Kit Ensamble Diferencial Trasero Eaton DS404",
            ComponentType = "DIFFERENTIAL",
            TotalCostMxn = 34500.0m,
            PiecesCount = 14,
            Status = "READY_FOR_INSTALL",
            PreparedByTechnician = "Mecánico Especialista Sergio Ríos",
            PreparedDateUtc = DateTime.UtcNow.AddDays(-2),
            TechnicalSpecifications = "Ajuste de corona y piñón verificado a 0.008 pulg con comparador carátula."
        };
        dbContext.AssemblyPreparationBundles.Add(bundle);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
