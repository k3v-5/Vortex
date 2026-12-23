using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    private async Task EnsureSeededDemoDataAsync(int companyId, CancellationToken ct)
    {
        if (!IsDemoDataEnabled)
        {
            return;
        }

        bool hasCredentials = await _dbContext.UserSecurityCredentials.AnyAsync(c => c.CompanyId == companyId, ct);
        if (!hasCredentials)
        {
            string adminSalt = "a1b2c3d4e5f6g7h8";
            _dbContext.UserSecurityCredentials.AddRange(
                new UserSecurityCredential
                {
                    CompanyId = companyId,
                    UserId = 1,
                    Username = "admin.vortex",
                    PasswordSalt = adminSalt,
                    PasswordHash = HashPassword("Vortex2026!Secure", adminSalt),
                    LastPasswordChangedUtc = DateTime.UtcNow.AddDays(-15),
                    PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(75),
                    FailedLoginAttempts = 0,
                    IsLockedOut = false,
                    IsEmailConfirmed = true,
                    Status = "ACTIVO"
                },
                new UserSecurityCredential
                {
                    CompanyId = companyId,
                    UserId = 2,
                    Username = "operador.trafico",
                    PasswordSalt = adminSalt,
                    PasswordHash = HashPassword("Trafico2026*Route", adminSalt),
                    LastPasswordChangedUtc = DateTime.UtcNow.AddDays(-85),
                    PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(5),
                    FailedLoginAttempts = 0,
                    IsLockedOut = false,
                    IsEmailConfirmed = true,
                    Status = "ACTIVO"
                },
                new UserSecurityCredential
                {
                    CompanyId = companyId,
                    UserId = 3,
                    Username = "auditor.seguridad",
                    PasswordSalt = adminSalt,
                    PasswordHash = HashPassword("Audit2026#Lock", adminSalt),
                    LastPasswordChangedUtc = DateTime.UtcNow.AddDays(-10),
                    PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(80),
                    FailedLoginAttempts = 3,
                    IsLockedOut = true,
                    LockoutEndUtc = DateTime.UtcNow.AddMinutes(20),
                    IsEmailConfirmed = true,
                    Status = "BLOQUEADO"
                }
            );

            _dbContext.UserProfilePreferences.AddRange(
                new UserProfilePreference
                {
                    CompanyId = companyId,
                    UserId = 1,
                    Username = "admin.vortex",
                    FullName = "Lic. Alejandro Mendoza Carrillo",
                    Email = "a.mendoza@vortex-logistics.com",
                    PhoneNumber = "55-5555-1001",
                    MobileNumber = "55-1234-5678",
                    Extension = "101",
                    BaseLocation = "TERMINAL_MATRIZ_CDMX",
                    JobTitle = "Director de Seguridad Informática y Gobierno",
                    AvatarUrl = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=150",
                    ThemePalette = "VTX-SYS-06-GRAPHITE",
                    StatusColorPreset = "ESTANDAR",
                    TimeZoneId = "America/Mexico_City",
                    PreferredLanguage = "es-MX",
                    NotifyEmail = true,
                    MinPurchaseApprovalLimit = 10000m,
                    MaxPurchaseApprovalLimit = 500000m,
                    CanModifyProfiles = true,
                    CanModifyOrderAmounts = true,
                    WorkshopWarehouseAccess = true,
                    Status = "ACTIVO"
                },
                new UserProfilePreference
                {
                    CompanyId = companyId,
                    UserId = 2,
                    Username = "operador.trafico",
                    FullName = "Ing. Roberto Valdez Salinas",
                    Email = "r.valdez@vortex-logistics.com",
                    PhoneNumber = "81-8000-2002",
                    MobileNumber = "81-9876-5432",
                    Extension = "204",
                    BaseLocation = "BASE_NORTE_MONTERREY",
                    JobTitle = "Coordinador de Tráfico y Telemetría",
                    AvatarUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150",
                    ThemePalette = "VTX-SYS-06-GLACIER",
                    StatusColorPreset = "SEMAFORO_OPERATIVO",
                    TimeZoneId = "America/Monterrey",
                    PreferredLanguage = "es-MX",
                    NotifyEmail = true,
                    MinPurchaseApprovalLimit = 5000m,
                    MaxPurchaseApprovalLimit = 50000m,
                    CanModifyProfiles = false,
                    CanModifyOrderAmounts = false,
                    WorkshopWarehouseAccess = true,
                    Status = "ACTIVO"
                }
            );

            _dbContext.SystemEmailNotificationMessages.AddRange(
                new SystemEmailNotificationMessage
                {
                    CompanyId = companyId,
                    MessageTrackingId = "EML-2026101701",
                    SenderEmail = "notificaciones@vortex-logistics.com",
                    RecipientEmails = "operaciones@cliente-automotriz.com; trafico@vortex-logistics.com",
                    Subject = "Confirmación de Despacho y Carta Porte CFDI - Folio VTX-TRP-8820",
                    BodyHtml = "<p>Estimado cliente: Se ha generado satisfactoriamente el timbrado del CFDI Carta Porte con folio VTX-TRP-8820.</p>",
                    HasAttachments = true,
                    AttachmentFileNames = "VTX-TRP-8820.pdf; VTX-TRP-8820.xml",
                    DeliveryStatus = "ENVIADO",
                    SentAtUtc = DateTime.UtcNow.AddHours(-2),
                    SmtpResponseCode = "250 2.0.0 OK",
                    SourceScreen = "EnviaCorreo"
                },
                new SystemEmailNotificationMessage
                {
                    CompanyId = companyId,
                    MessageTrackingId = "EML-2026101702",
                    SenderEmail = "seguridad@vortex-logistics.com",
                    RecipientEmails = "r.valdez@vortex-logistics.com",
                    Subject = "Aviso de Seguridad: Próxima expiración de contraseña de acceso",
                    BodyHtml = "<p>Su contraseña de acceso al sistema Vortex ERP expirará en 5 días naturales. Por favor renuévela en Mi Perfil.</p>",
                    HasAttachments = false,
                    AttachmentFileNames = string.Empty,
                    DeliveryStatus = "ENVIADO",
                    SentAtUtc = DateTime.UtcNow.AddMinutes(-40),
                    SmtpResponseCode = "250 2.0.0 OK",
                    SourceScreen = "ActualizarContrasena"
                }
            );

            _dbContext.CorporateFileRepositoryItems.AddRange(
                new CorporateFileRepositoryItem
                {
                    CompanyId = companyId,
                    FileCode = "DOC-LOGO-CORP",
                    FileName = "Logo_Vortex_Executive.png",
                    OriginalFileName = "LogoCliente.png",
                    ContentType = "image/png",
                    FileSizeBytes = 184500,
                    StoragePathUri = "https://cdn.vortex.com/corporate/branding/LogoCliente.png",
                    Sha256Checksum = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                    DestinationEntity = "Empresas",
                    DestinationEntityId = companyId,
                    Category = "LOGO",
                    IsCompanyLogo = true,
                    Status = "ACTIVO"
                },
                new CorporateFileRepositoryItem
                {
                    CompanyId = companyId,
                    FileCode = "DOC-FTP-MANUAL",
                    FileName = "Manual_Seguridad_Flota_2026.pdf",
                    OriginalFileName = "Manual_Seguridad_Flota_2026.pdf",
                    ContentType = "application/pdf",
                    FileSizeBytes = 4520000,
                    StoragePathUri = "ftp://ftp.vortex-internal.com/docs/Manual_Seguridad_Flota_2026.pdf",
                    Sha256Checksum = "b5a2c94298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b78521122",
                    DestinationEntity = "DocumentoFTP",
                    DestinationEntityId = 1,
                    Category = "DOCUMENTO_FTP",
                    IsCompanyLogo = false,
                    Status = "ACTIVO"
                }
            );

            _dbContext.CompanyShareholderRecords.AddRange(
                new CompanyShareholderRecord
                {
                    CompanyId = companyId,
                    ShareholderName = "Consorcio Empresarial Vortex Holdings S.A.P.I. de C.V.",
                    TaxIdRfc = "CVH180315AB1",
                    PostalCode = "06600",
                    Nationality = "MEXICANA",
                    ParticipationPercentage = 51.00m,
                    SharesCount = 51000,
                    CapitalContribution = 25500000m,
                    IsLegalRepresentative = true,
                    Status = "ACTIVO"
                },
                new CompanyShareholderRecord
                {
                    CompanyId = companyId,
                    ShareholderName = "Ing. Fernando Morales De la Garza",
                    TaxIdRfc = "MODF680512KL3",
                    PostalCode = "64000",
                    Nationality = "MEXICANA",
                    ParticipationPercentage = 29.00m,
                    SharesCount = 29000,
                    CapitalContribution = 14500000m,
                    IsLegalRepresentative = false,
                    Status = "ACTIVO"
                },
                new CompanyShareholderRecord
                {
                    CompanyId = companyId,
                    ShareholderName = "Global Logistics Partners International LLC",
                    TaxIdRfc = "GLP190820USA",
                    PostalCode = "78040",
                    Nationality = "ESTADOUNIDENSE",
                    ParticipationPercentage = 20.00m,
                    SharesCount = 20000,
                    CapitalContribution = 10000000m,
                    IsLegalRepresentative = false,
                    Status = "ACTIVO"
                }
            );

            _dbContext.CorporateBranchBaseLocations.AddRange(
                new CorporateBranchBaseLocation
                {
                    CompanyId = companyId,
                    BaseCode = "BASE-CDMX-01",
                    BaseName = "Terminal Matriz Ciudad de México",
                    OperationalZone = "CENTRO",
                    StreetAddress = "Av. Valle de las Alamedas 45, Tlalnepantla",
                    City = "Tlalnepantla de Baz",
                    State = "Estado de México",
                    Country = "MEXICO",
                    PostalCode = "54000",
                    ContactPhone = "55-5555-1000",
                    CoordinatorName = "Ing. Jorge Villalobos Cruz",
                    DisplayOrder = 1,
                    Status = "ACTIVA"
                },
                new CorporateBranchBaseLocation
                {
                    CompanyId = companyId,
                    BaseCode = "BASE-MTY-02",
                    BaseName = "Base Operativa y Taller Monterrey",
                    OperationalZone = "NORTE",
                    StreetAddress = "Carretera a Laredo Km 18.5, Apodaca",
                    City = "Apodaca",
                    State = "Nuevo León",
                    Country = "MEXICO",
                    PostalCode = "66600",
                    ContactPhone = "81-8000-2000",
                    CoordinatorName = "Lic. Esteban Treviño Garza",
                    DisplayOrder = 2,
                    Status = "ACTIVA"
                },
                new CorporateBranchBaseLocation
                {
                    CompanyId = companyId,
                    BaseCode = "BASE-LAR-03",
                    BaseName = "Terminal Fronteriza Nuevo Laredo",
                    OperationalZone = "FRONTERA",
                    StreetAddress = "Blvd. Luis Donaldo Colosio Km 4.2",
                    City = "Nuevo Laredo",
                    State = "Tamaulipas",
                    Country = "MEXICO",
                    PostalCode = "88000",
                    ContactPhone = "867-710-3000",
                    CoordinatorName = "Ing. David Cantú Santos",
                    DisplayOrder = 3,
                    Status = "ACTIVA"
                }
            );

            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
