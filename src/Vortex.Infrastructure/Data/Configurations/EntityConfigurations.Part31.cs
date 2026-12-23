using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class YardDemurrageTariffConfiguration : IEntityTypeConfiguration<YardDemurrageTariff>
{
    public void Configure(EntityTypeBuilder<YardDemurrageTariff> entity)
    {
        entity.ToTable("YardDemurrageTariffs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.RatePerHourAfterFreeTime).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Currency).HasMaxLength(10);
    }
}

internal sealed class PhysicalInspectionFormatConfiguration : IEntityTypeConfiguration<PhysicalInspectionFormat>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionFormat> entity)
    {
        entity.ToTable("PhysicalInspectionFormats", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FormatCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FormatName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TargetVehicleType).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(500);
    }
}

internal sealed class Nom068PhysicalMechanicalInspectionConfiguration : IEntityTypeConfiguration<Nom068PhysicalMechanicalInspection>
{
    public void Configure(EntityTypeBuilder<Nom068PhysicalMechanicalInspection> entity)
    {
        entity.ToTable("PhysicalMechanicalInspections", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InspectionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LicensePlate).HasMaxLength(50);
        entity.Property(e => e.Trailer1Number).HasMaxLength(50);
        entity.Property(e => e.Trailer2Number).HasMaxLength(50);
        entity.Property(e => e.DollyNumber).HasMaxLength(50);
        entity.Property(e => e.InspectorName).HasMaxLength(150);
        entity.Property(e => e.SctVerificationCenterNumber).HasMaxLength(50);
        entity.Property(e => e.CertificateNumber).HasMaxLength(50);
        entity.Property(e => e.SctStickerNumber).HasMaxLength(50);
        entity.Property(e => e.InspectionSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Observations).HasMaxLength(1000);
    }
}

internal sealed class PhysicalInspectionChecklistItemConfiguration : IEntityTypeConfiguration<PhysicalInspectionChecklistItem>
{
    public void Configure(EntityTypeBuilder<PhysicalInspectionChecklistItem> entity)
    {
        entity.ToTable("PhysicalInspectionChecklistItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.StandardSpecification).HasMaxLength(250);
        entity.Property(e => e.DefectDescription).HasMaxLength(500);
        entity.Property(e => e.CorrectiveActionTaken).HasMaxLength(500);
    }
}

internal sealed class PreTripInspectionRecordConfiguration : IEntityTypeConfiguration<PreTripInspectionRecord>
{
    public void Configure(EntityTypeBuilder<PreTripInspectionRecord> entity)
    {
        entity.ToTable("PreTripInspectionRecords", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PreTripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.SupervisorName).HasMaxLength(150);
        entity.Property(e => e.TrafficLightStatus).HasMaxLength(30);
        entity.Property(e => e.PreTripSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Comments).HasMaxLength(1000);
    }
}

internal sealed class PreTripChecklistItemConfiguration : IEntityTypeConfiguration<PreTripChecklistItem>
{
    public void Configure(EntityTypeBuilder<PreTripChecklistItem> entity)
    {
        entity.ToTable("PreTripInspectionItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ActivityName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
    }
}

internal sealed class InspectionDamageEvidenceConfiguration : IEntityTypeConfiguration<InspectionDamageEvidence>
{
    public void Configure(EntityTypeBuilder<InspectionDamageEvidence> entity)
    {
        entity.ToTable("InspectionDamageEvidences", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ComponentReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DamageType).HasMaxLength(100);
        entity.Property(e => e.PhotoEvidenceUrl).HasMaxLength(500);
        entity.Property(e => e.Observations).HasMaxLength(500);
    }
}

internal sealed class PayrollEnginePeriodConfiguration : IEntityTypeConfiguration<PayrollEnginePeriod>
{
    public void Configure(EntityTypeBuilder<PayrollEnginePeriod> entity)
    {
        entity.ToTable("PayrollEnginePeriods", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PeriodCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedByUser).HasMaxLength(150);
        entity.Property(e => e.SecondAuthorizedByUser).HasMaxLength(150);
        entity.Property(e => e.DigitalAuthorizationSealSha256).HasMaxLength(128);
        entity.Property(e => e.Notes).HasMaxLength(500);
    }
}

internal sealed class PayrollEngineReceiptConfiguration : IEntityTypeConfiguration<PayrollEngineReceipt>
{
    public void Configure(EntityTypeBuilder<PayrollEngineReceipt> entity)
    {
        entity.ToTable("PayrollEngineReceipts", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceiptFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EmployeeRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployeeCurp).HasMaxLength(25);
        entity.Property(e => e.EmployeeNss).HasMaxLength(20);
        entity.Property(e => e.JobPosition).HasMaxLength(100);
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.BankName).HasMaxLength(50);
        entity.Property(e => e.BankClabe).HasMaxLength(25);
        entity.Property(e => e.DispersionReference).HasMaxLength(50);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.PacProviderName).HasMaxLength(50);
        entity.Property(e => e.DigitalSealCfd).HasMaxLength(500);
        entity.Property(e => e.DigitalSealSat).HasMaxLength(500);
        entity.Property(e => e.OriginalChainSha256).HasMaxLength(128);

        entity.HasOne(e => e.PayrollPeriod)
        .WithMany(p => p.Receipts)
        .HasForeignKey(e => e.PayrollPeriodId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PayrollEngineReceiptPerceptionItemConfiguration : IEntityTypeConfiguration<PayrollEngineReceiptPerceptionItem>
{
    public void Configure(EntityTypeBuilder<PayrollEngineReceiptPerceptionItem> entity)
    {
        entity.ToTable("PayrollEngineReceiptPerceptionItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PerceptionCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatPerceptionKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);

        entity.HasOne(e => e.PayrollReceipt)
        .WithMany(r => r.Perceptions)
        .HasForeignKey(e => e.PayrollReceiptId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PayrollEngineReceiptDeductionItemConfiguration : IEntityTypeConfiguration<PayrollEngineReceiptDeductionItem>
{
    public void Configure(EntityTypeBuilder<PayrollEngineReceiptDeductionItem> entity)
    {
        entity.ToTable("PayrollEngineReceiptDeductionItems", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeductionCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatDeductionKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AccountingAccountCode).HasMaxLength(50);

        entity.HasOne(e => e.PayrollReceipt)
        .WithMany(r => r.Deductions)
        .HasForeignKey(e => e.PayrollReceiptId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class PayrollEnginePerceptionCatalogConfiguration : IEntityTypeConfiguration<PayrollEnginePerceptionCatalog>
{
    public void Configure(EntityTypeBuilder<PayrollEnginePerceptionCatalog> entity)
    {
        entity.ToTable("PayrollEnginePerceptionCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultAccountingAccount).HasMaxLength(50);
    }
}

internal sealed class PayrollEngineDeductionCatalogConfiguration : IEntityTypeConfiguration<PayrollEngineDeductionCatalog>
{
    public void Configure(EntityTypeBuilder<PayrollEngineDeductionCatalog> entity)
    {
        entity.ToTable("PayrollEngineDeductionCatalogs", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatKey).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultAccountingAccount).HasMaxLength(50);
    }
}

internal sealed class MaintenanceRoutinePlanConfiguration : IEntityTypeConfiguration<MaintenanceRoutinePlan>
{
    public void Configure(EntityTypeBuilder<MaintenanceRoutinePlan> entity)
    {
        entity.ToTable("MaintenanceRoutinePlans", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RoutineCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RoutineName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleTargetType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EstimatedStandardCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(500);
    }
}

internal sealed class WorkshopStandardTaskConfiguration : IEntityTypeConfiguration<WorkshopStandardTask>
{
    public void Configure(EntityTypeBuilder<WorkshopStandardTask> entity)
    {
        entity.ToTable("WorkshopStandardTasks", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaskCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TaskName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SpecialtyCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.Property(e => e.StandardLaborRatePerHour).HasColumnType("decimal(18,2)");

        entity.HasOne(e => e.MaintenanceRoutinePlan)
        .WithMany(r => r.Tasks)
        .HasForeignKey(e => e.MaintenanceRoutinePlanId)
        .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class WorkshopTaskSparePartRequirementConfiguration : IEntityTypeConfiguration<WorkshopTaskSparePartRequirement>
{
    public void Configure(EntityTypeBuilder<WorkshopTaskSparePartRequirement> entity)
    {
        entity.ToTable("WorkshopTaskSparePartRequirements", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.QuantityRequired).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EstimatedUnitCost).HasColumnType("decimal(18,2)");

        entity.HasOne(e => e.WorkshopStandardTask)
        .WithMany(t => t.RequiredParts)
        .HasForeignKey(e => e.WorkshopStandardTaskId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class WorkshopAppointmentConfiguration : IEntityTypeConfiguration<WorkshopAppointment>
{
    public void Configure(EntityTypeBuilder<WorkshopAppointment> entity)
    {
        entity.ToTable("WorkshopAppointments", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AppointmentFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VehicleType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.BayAssigned).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.ReasonForVisit).HasMaxLength(300);
        entity.Property(e => e.Notes).HasMaxLength(500);
    }
}
