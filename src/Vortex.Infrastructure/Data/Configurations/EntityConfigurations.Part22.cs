using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class IndustrialDiningFacilityConfiguration : IEntityTypeConfiguration<IndustrialDiningFacility>
{
    public void Configure(EntityTypeBuilder<IndustrialDiningFacility> entity)
    {
        entity.ToTable("IndustrialDiningFacilities", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FacilityCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FacilityName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OperatingYardLocation).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CateringVendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CateringVendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.FacilityCode }).IsUnique();
    }
}

internal sealed class MealServiceShiftConfiguration : IEntityTypeConfiguration<MealServiceShift>
{
    public void Configure(EntityTypeBuilder<MealServiceShift> entity)
    {
        entity.ToTable("MealServiceShifts", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ShiftName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullMealPriceToCompany).HasPrecision(18, 2);
        entity.Property(e => e.StandardEmployeeCostShare).HasPrecision(18, 2);
        entity.Property(e => e.StandardCompanySubsidyAmount).HasPrecision(18, 2);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.HasOne(e => e.DiningFacility)
        .WithMany(f => f.Shifts)
        .HasForeignKey(e => e.DiningFacilityId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.DiningFacilityId });
    }
}

internal sealed class EmployeeMealVoucherConfiguration : IEntityTypeConfiguration<EmployeeMealVoucher>
{
    public void Configure(EntityTypeBuilder<EmployeeMealVoucher> entity)
    {
        entity.ToTable("EmployeeMealVouchers", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100).IsRequired();
        entity.Property(e => e.QrSecurityToken).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RfidBadgeTag).HasMaxLength(100);
        entity.Property(e => e.RedeemedAtFacilityName).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.AgreedMealPrice).HasPrecision(18, 2);
        entity.Property(e => e.CompanySubsidyAmount).HasPrecision(18, 2);
        entity.Property(e => e.EmployeePayrollDeductionAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.QrSecurityToken });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class MealConsumptionRecordConfiguration : IEntityTypeConfiguration<MealConsumptionRecord>
{
    public void Configure(EntityTypeBuilder<MealConsumptionRecord> entity)
    {
        entity.ToTable("MealConsumptionRecords", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConsumptionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MenuDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.PayrollPeriodReference).HasMaxLength(100);
        entity.Property(e => e.FraudAlertReason).HasMaxLength(300);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.TotalMealCost).HasPrecision(18, 2);
        entity.Property(e => e.SubsidizedAmountByCompany).HasPrecision(18, 2);
        entity.Property(e => e.ChargedAmountToEmployee).HasPrecision(18, 2);

        entity.HasOne(e => e.DiningFacility)
        .WithMany(f => f.Consumptions)
        .HasForeignKey(e => e.DiningFacilityId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.ConsumptionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DiningFacilityId });
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.ConsumptionDateUtc });
    }
}

internal sealed class CateringVendorSettlementConfiguration : IEntityTypeConfiguration<CateringVendorSettlement>
{
    public void Configure(EntityTypeBuilder<CateringVendorSettlement> entity)
    {
        entity.ToTable("CateringVendorSettlements", "EmployeeDining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CateringVendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorInvoiceUuid).HasMaxLength(100);
        entity.Property(e => e.BankDisbursementReference).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.FacilityTotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VendorInvoicedAmount).HasPrecision(18, 2);
        entity.Property(e => e.DiscrepancyAmount).HasPrecision(18, 2);
        entity.Property(e => e.FinalApprovedPaymentAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.SettlementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DiningFacilityId, e.FiscalYear, e.FiscalMonth });
    }
}

internal sealed class UniformPpeItemCatalogConfiguration : IEntityTypeConfiguration<UniformPpeItemCatalog>
{
    public void Configure(EntityTypeBuilder<UniformPpeItemCatalog> entity)
    {
        entity.ToTable("UniformPpeItems", "EmployeeUniform");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StandardNorm).HasMaxLength(100).IsRequired();
        entity.Property(e => e.YardLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ItemCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Category });
    }
}

internal sealed class EmployeeUniformProfileConfiguration : IEntityTypeConfiguration<EmployeeUniformProfile>
{
    public void Configure(EntityTypeBuilder<EmployeeUniformProfile> entity)
    {
        entity.ToTable("EmployeeUniformProfiles", "EmployeeUniform");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ShirtSize).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PantsSize).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ShoeSize).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ReflectiveVestSize).HasMaxLength(20).IsRequired();
        entity.Property(e => e.JacketSize).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);

        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId }).IsUnique();
    }
}

internal sealed class UniformIssuanceOrderConfiguration : IEntityTypeConfiguration<UniformIssuanceOrder>
{
    public void Configure(EntityTypeBuilder<UniformIssuanceOrder> entity)
    {
        entity.ToTable("UniformIssuanceOrders", "EmployeeUniform");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DeliveryYard).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EmployeeSignatureAcuse).HasMaxLength(250);
        entity.Property(e => e.DeliveredByUserId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.TotalValue).HasPrecision(18, 2);

        entity.HasMany(e => e.Items)
        .WithOne(i => i.IssuanceOrder)
        .HasForeignKey(i => i.IssuanceOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class UniformIssuanceItemConfiguration : IEntityTypeConfiguration<UniformIssuanceItem>
{
    public void Configure(EntityTypeBuilder<UniformIssuanceItem> entity)
    {
        entity.ToTable("UniformIssuanceItems", "EmployeeUniform");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StandardNorm).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Size).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SerialOrLotNumber).HasMaxLength(100);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.IssuanceOrderId });
    }
}

internal sealed class UniformReturnRecordConfiguration : IEntityTypeConfiguration<UniformReturnRecord>
{
    public void Configure(EntityTypeBuilder<UniformReturnRecord> entity)
    {
        entity.ToTable("UniformReturnRecords", "EmployeeUniform");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InspectorUserId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.PenaltyDeductionAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}

internal sealed class TrainingCourseConfiguration : IEntityTypeConfiguration<TrainingCourse>
{
    public void Configure(EntityTypeBuilder<TrainingCourse> entity)
    {
        entity.ToTable("TrainingCourses", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CourseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CourseName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.StandardTopicNorm).HasMaxLength(100).IsRequired();
        entity.Property(e => e.InstructorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InstructorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InstructorStpsRegistrationKey).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrainingInstitutionName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VenueLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TotalDurationHours).HasPrecision(18, 2);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.CourseCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class TrainingModuleSessionConfiguration : IEntityTypeConfiguration<TrainingModuleSession>
{
    public void Configure(EntityTypeBuilder<TrainingModuleSession> entity)
    {
        entity.ToTable("TrainingModuleSessions", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TopicTitle).HasMaxLength(250).IsRequired();
        entity.Property(e => e.SessionInstructorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VenueRoom).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DurationHours).HasPrecision(18, 2);

        entity.HasOne(e => e.TrainingCourse)
        .WithMany(c => c.Sessions)
        .HasForeignKey(e => e.TrainingCourseId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId });
    }
}

internal sealed class CourseEnrollmentConfiguration : IEntityTypeConfiguration<CourseEnrollment>
{
    public void Configure(EntityTypeBuilder<CourseEnrollment> entity)
    {
        entity.ToTable("CourseEnrollments", "EmployeeTraining");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Department).HasMaxLength(100).IsRequired();
        entity.Property(e => e.JobPosition).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AttendancePercentage).HasPrecision(18, 2);
        entity.Property(e => e.EvaluationScore).HasPrecision(18, 2);
        entity.Property(e => e.EvaluationRemarks).HasMaxLength(500);

        entity.HasOne(e => e.TrainingCourse)
        .WithMany(c => c.Enrollments)
        .HasForeignKey(e => e.TrainingCourseId)
        .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId, e.EmployeeId }).IsUnique();
    }
}
