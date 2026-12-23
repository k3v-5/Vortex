using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class DirectDepositCompleteProfileConfiguration : IEntityTypeConfiguration<DirectDepositCompleteProfile>
{
    public void Configure(EntityTypeBuilder<DirectDepositCompleteProfile> entity)
    {
        entity.ToTable("DirectDepositCompleteProfiles", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.DirectDepositRequest).WithMany().HasForeignKey(e => e.DirectDepositRequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Currency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,6)");
        entity.Property(e => e.CheckFormatCode).HasMaxLength(60);
        entity.Property(e => e.DepositReference).HasMaxLength(60);
        entity.Property(e => e.CompensationAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CompensationNotes).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.DirectDepositRequestId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WithdrawalBankAccountId, e.CheckNumber });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorAgreementId });
    }
}

internal sealed class DirectDepositEvidenceFileConfiguration : IEntityTypeConfiguration<DirectDepositEvidenceFile>
{
    public void Configure(EntityTypeBuilder<DirectDepositEvidenceFile> entity)
    {
        entity.ToTable("DirectDepositEvidenceFiles", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.DirectDepositRequest).WithMany().HasForeignKey(e => e.DirectDepositRequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20);
        entity.Property(e => e.StoragePath).HasMaxLength(500);
        entity.Property(e => e.Description).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DirectDepositRequestId, e.Status });
    }
}

internal sealed class DirectDepositLabelPrintHistoryConfiguration : IEntityTypeConfiguration<DirectDepositLabelPrintHistory>
{
    public void Configure(EntityTypeBuilder<DirectDepositLabelPrintHistory> entity)
    {
        entity.ToTable("DirectDepositLabelPrintHistories", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.DirectDepositRequest).WithMany().HasForeignKey(e => e.DirectDepositRequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.LabelFormatName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.PrintedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.DirectDepositRequestId, e.PrintedAtUtc });
    }
}

internal sealed class DirectDepositReimbursementRequestConfiguration : IEntityTypeConfiguration<DirectDepositReimbursementRequest>
{
    public void Configure(EntityTypeBuilder<DirectDepositReimbursementRequest> entity)
    {
        entity.ToTable("DirectDepositReimbursementRequests", "Treasury");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CostCenterOrArea).HasMaxLength(150);
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.ReimbursementCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(60);
        entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Currency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.WorkflowStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.AuditDigestSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WorkflowStatus, e.EmployeeId });
    }
}

internal sealed class FleetUnitSubTypeCatalogItemConfiguration : IEntityTypeConfiguration<FleetUnitSubTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<FleetUnitSubTypeCatalogItem> entity)
    {
        entity.ToTable("FleetUnitSubTypeCatalogItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SubTypeClassName).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ShowInServiceRequest, e.Status });
    }
}

internal sealed class TrailerBoxLineCatalogItemConfiguration : IEntityTypeConfiguration<TrailerBoxLineCatalogItem>
{
    public void Configure(EntityTypeBuilder<TrailerBoxLineCatalogItem> entity)
    {
        entity.ToTable("TrailerBoxLineCatalogItems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class ServicePlacementRequestConfiguration : IEntityTypeConfiguration<ServicePlacementRequest>
{
    public void Configure(EntityTypeBuilder<ServicePlacementRequest> entity)
    {
        entity.ToTable("ServicePlacementRequests", "Workshop");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlacedBy).HasMaxLength(100);
        entity.Property(e => e.EquipmentRequired).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ContainerLine).HasMaxLength(50);
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.PlacementLocationName).HasMaxLength(150);
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.PlacementDateUtc });
        entity.HasIndex(e => new { e.CompanyId, e.TrailerId });
    }
}

internal sealed class TravelAllowanceRateScheduleItemConfiguration : IEntityTypeConfiguration<TravelAllowanceRateScheduleItem>
{
    public void Configure(EntityTypeBuilder<TravelAllowanceRateScheduleItem> entity)
    {
        entity.ToTable("TravelAllowanceRateScheduleItems", "DriverTravelExpenses");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ApplicationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RateType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DailyAmount).HasColumnType("decimal(18,2)");
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode, e.RateType, e.IsActive });
    }
}

internal sealed class DriverTravelAdvanceAllowanceLineConfiguration : IEntityTypeConfiguration<DriverTravelAdvanceAllowanceLine>
{
    public void Configure(EntityTypeBuilder<DriverTravelAdvanceAllowanceLine> entity)
    {
        entity.ToTable("DriverTravelAdvanceAllowanceLines", "DriverTravelExpenses");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.DriverTravelAdvance).WithMany().HasForeignKey(e => e.DriverTravelAdvanceId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ConceptName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ApplicationType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RateType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.UnitRateAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.LineAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DriverTravelAdvanceId, e.Status });
    }
}

internal sealed class DriverTravelConsolidationLinkConfiguration : IEntityTypeConfiguration<DriverTravelConsolidationLink>
{
    public void Configure(EntityTypeBuilder<DriverTravelConsolidationLink> entity)
    {
        entity.ToTable("DriverTravelConsolidationLinks", "DriverTravelExpenses");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.MasterAdvance).WithMany().HasForeignKey(e => e.MasterAdvanceId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.JoinedAdvance).WithMany().HasForeignKey(e => e.JoinedAdvanceId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.JoinedRequestedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.JoinedAuthorizedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.JoinedDisbursedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.JoinedVerifiedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.JoinedBalanceAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Notes).HasMaxLength(400);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MasterAdvanceId, e.JoinedAdvanceId }).IsUnique();
    }
}
