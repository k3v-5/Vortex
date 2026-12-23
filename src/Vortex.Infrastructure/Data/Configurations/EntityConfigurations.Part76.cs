using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripReShipmentConfigurationConfiguration : IEntityTypeConfiguration<TripReShipmentConfiguration>
{
    public void Configure(EntityTypeBuilder<TripReShipmentConfiguration> entity)
    {
        entity.ToTable("TripReShipmentConfigurations", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OriginalTripFolio).HasMaxLength(50);
        entity.Property(e => e.NewTripFolio).HasMaxLength(50);
        entity.Property(e => e.OriginUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetUnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TransferTerminal).HasMaxLength(150);
        entity.Property(e => e.TransferReason).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.TransferredWeightTons).HasPrecision(10, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.OriginalAssignmentOrderId });
    }
}

internal sealed class TripOperationalAlertConfiguration : IEntityTypeConfiguration<TripOperationalAlert>
{
    public void Configure(EntityTypeBuilder<TripOperationalAlert> entity)
    {
        entity.ToTable("TripOperationalAlerts", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AlertCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AlertCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AlertSeverity).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.Property(e => e.Location).HasMaxLength(250);
        entity.Property(e => e.AcknowledgedBy).HasMaxLength(100);
        entity.Property(e => e.ResolvedBy).HasMaxLength(100);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.AlertCode });
        entity.HasIndex(e => new { e.CompanyId, e.IsResolved, e.AlertSeverity });
    }
}

internal sealed class FleetEquipmentPlacementConfiguration : IEntityTypeConfiguration<FleetEquipmentPlacement>
{
    public void Configure(EntityTypeBuilder<FleetEquipmentPlacement> entity)
    {
        entity.ToTable("FleetEquipmentPlacements", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlacementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(150);
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150);
        entity.Property(e => e.UnitCode).HasMaxLength(50);
        entity.Property(e => e.TrailerCode).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TariffAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.PlacementFolio });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId, e.PlacementDateUtc });
    }
}

internal sealed class TripProofOfDeliveryDocumentConfiguration : IEntityTypeConfiguration<TripProofOfDeliveryDocument>
{
    public void Configure(EntityTypeBuilder<TripProofOfDeliveryDocument> entity)
    {
        entity.ToTable("TripProofOfDeliveryDocuments", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WaybillFolio).HasMaxLength(50);
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReceivedByName).HasMaxLength(150);
        entity.Property(e => e.FileStorageUri).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ValidationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuditedBy).HasMaxLength(100);
        entity.Property(e => e.AuditNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio });
        entity.HasIndex(e => new { e.CompanyId, e.ValidationStatus });
    }
}

internal sealed class UserSecurityCredentialConfiguration : IEntityTypeConfiguration<UserSecurityCredential>
{
    public void Configure(EntityTypeBuilder<UserSecurityCredential> entity)
    {
        entity.ToTable("UserSecurityCredentials", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
        entity.Property(e => e.PasswordSalt).HasMaxLength(100);
        entity.Property(e => e.PasswordHashAlgorithm).HasMaxLength(50);
        entity.Property(e => e.SingleUseToken).HasMaxLength(500);
        entity.Property(e => e.SingleUseTokenType).HasMaxLength(50);
        entity.Property(e => e.EmailConfirmationToken).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId });
        entity.HasIndex(e => new { e.CompanyId, e.Username });
        entity.HasIndex(e => new { e.CompanyId, e.SingleUseToken });
    }
}

internal sealed class UserProfilePreferenceConfiguration : IEntityTypeConfiguration<UserProfilePreference>
{
    public void Configure(EntityTypeBuilder<UserProfilePreference> entity)
    {
        entity.ToTable("UserProfilePreferences", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PhoneNumber).HasMaxLength(30);
        entity.Property(e => e.MobileNumber).HasMaxLength(30);
        entity.Property(e => e.Extension).HasMaxLength(20);
        entity.Property(e => e.BaseLocation).HasMaxLength(100);
        entity.Property(e => e.JobTitle).HasMaxLength(100);
        entity.Property(e => e.AvatarUrl).HasMaxLength(500);
        entity.Property(e => e.ThemePalette).HasMaxLength(50);
        entity.Property(e => e.StatusColorPreset).HasMaxLength(50);
        entity.Property(e => e.TimeZoneId).HasMaxLength(50);
        entity.Property(e => e.PreferredLanguage).HasMaxLength(10);
        entity.Property(e => e.MinPurchaseApprovalLimit).HasPrecision(18, 2);
        entity.Property(e => e.MaxPurchaseApprovalLimit).HasPrecision(18, 2);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId });
        entity.HasIndex(e => new { e.CompanyId, e.Email });
    }
}

internal sealed class SystemEmailNotificationMessageConfiguration : IEntityTypeConfiguration<SystemEmailNotificationMessage>
{
    public void Configure(EntityTypeBuilder<SystemEmailNotificationMessage> entity)
    {
        entity.ToTable("SystemEmailNotificationMessages", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MessageTrackingId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SenderEmail).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RecipientEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CcEmails).HasMaxLength(500);
        entity.Property(e => e.BccEmails).HasMaxLength(500);
        entity.Property(e => e.Subject).HasMaxLength(250).IsRequired();
        entity.Property(e => e.AttachmentFileNames).HasMaxLength(1000);
        entity.Property(e => e.DeliveryStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SmtpResponseCode).HasMaxLength(100);
        entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
        entity.Property(e => e.SourceScreen).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MessageTrackingId });
        entity.HasIndex(e => new { e.CompanyId, e.DeliveryStatus });
        entity.HasIndex(e => new { e.CompanyId, e.SentAtUtc });
    }
}

internal sealed class CorporateFileRepositoryItemConfiguration : IEntityTypeConfiguration<CorporateFileRepositoryItem>
{
    public void Configure(EntityTypeBuilder<CorporateFileRepositoryItem> entity)
    {
        entity.ToTable("CorporateFileRepositoryItems", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FileCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.OriginalFileName).HasMaxLength(250);
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StoragePathUri).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Sha256Checksum).HasMaxLength(100);
        entity.Property(e => e.DestinationEntity).HasMaxLength(100);
        entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FileCode });
        entity.HasIndex(e => new { e.CompanyId, e.Category });
        entity.HasIndex(e => new { e.CompanyId, e.DestinationEntity, e.DestinationEntityId });
            entity.Property(e => e.ThumbnailBase64).HasMaxLength(4000);
    }
}

internal sealed class CompanyShareholderRecordConfiguration : IEntityTypeConfiguration<CompanyShareholderRecord>
{
    public void Configure(EntityTypeBuilder<CompanyShareholderRecord> entity)
    {
        entity.ToTable("CompanyShareholderRecords", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ShareholderName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TaxIdRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.Nationality).HasMaxLength(50);
        entity.Property(e => e.ParticipationPercentage).HasPrecision(5, 2);
        entity.Property(e => e.CapitalContribution).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TaxIdRfc });
        entity.HasIndex(e => new { e.CompanyId, e.ShareholderName });
    }
}

internal sealed class CorporateBranchBaseLocationConfiguration : IEntityTypeConfiguration<CorporateBranchBaseLocation>
{
    public void Configure(EntityTypeBuilder<CorporateBranchBaseLocation> entity)
    {
        entity.ToTable("CorporateBranchBaseLocations", "CorporateSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BaseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BaseName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OperationalZone).HasMaxLength(100);
        entity.Property(e => e.StreetAddress).HasMaxLength(200);
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Country).HasMaxLength(50);
        entity.Property(e => e.PostalCode).HasMaxLength(10);
        entity.Property(e => e.ContactPhone).HasMaxLength(30);
        entity.Property(e => e.CoordinatorName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BaseCode });
        entity.HasIndex(e => new { e.CompanyId, e.BaseName });
    }
}

internal sealed class ForeignTradeCustomsDeclarationConfiguration : IEntityTypeConfiguration<ForeignTradeCustomsDeclaration>
{
    public void Configure(EntityTypeBuilder<ForeignTradeCustomsDeclaration> entity)
    {
        entity.ToTable("ForeignTradeCustomsDeclarations", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeclarationNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomsOfficeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CustomsBrokerPatent).HasMaxLength(10).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomsRegimeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.TotalCustomsValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalUsdValue).HasPrecision(18, 2);
        entity.Property(e => e.TotalDutiableValueMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalVatMxn).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RectificationDeclarationNumber).HasMaxLength(50);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.DeclarationNumber });
        entity.HasIndex(e => new { e.CompanyId, e.CustomsOfficeCode, e.CustomsBrokerPatent });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class CrossBorderTariffClassificationItemConfiguration : IEntityTypeConfiguration<CrossBorderTariffClassificationItem>
{
    public void Configure(EntityTypeBuilder<CrossBorderTariffClassificationItem> entity)
    {
        entity.ToTable("CrossBorderTariffClassificationItems", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TariffFractionCode).HasMaxLength(15).IsRequired();
        entity.Property(e => e.NicoCode).HasMaxLength(5);
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CommercialDescription).HasMaxLength(300).IsRequired();
        entity.Property(e => e.ImportDutyPercent).HasPrecision(8, 4);
        entity.Property(e => e.ExportDutyPercent).HasPrecision(8, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TariffFractionCode });
        entity.HasIndex(e => new { e.CompanyId, e.SatProductServiceCode });
    }
}

internal sealed class ForeignTradeCommercialInvoiceConfiguration : IEntityTypeConfiguration<ForeignTradeCommercialInvoice>
{
    public void Configure(EntityTypeBuilder<ForeignTradeCommercialInvoice> entity)
    {
        entity.ToTable("ForeignTradeCommercialInvoices", "CrossBorderAndForeignTrade");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.CustomerTaxId).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IncotermCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CertificateOfOriginNumber).HasMaxLength(50);
        entity.Property(e => e.ReliableExporterNumber).HasMaxLength(50);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmountUsd).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.SatStampStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.XmlSatPath).HasMaxLength(500);
        entity.Property(e => e.PdfInvoicePath).HasMaxLength(500);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid });
        entity.HasIndex(e => new { e.CompanyId, e.CustomerTaxId });
    }
}
