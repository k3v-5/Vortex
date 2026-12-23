using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class CorporateSecurityAndUserCredentialsPhase176Tests : CorporateSecurityTestBase
{
    [Fact]
    public async Task GetSecurityKpiSummaryAsync_Calculates_Metrics_Accurately()
    {
        var result = await Service.GetSecurityKpiSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalActiveUsers.Should().BeGreaterThan(0);
        result.Value.TotalShareholdersCount.Should().BeGreaterThan(0);
        result.Value.ActiveBranchesCount.Should().BeGreaterThan(0);
        result.Value.TotalRepositoryFilesCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task ChangeUserPasswordAsync_Success_And_Complexity_Validation()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var weakReq = new ChangePasswordRequest(
            UserId: 1,
            CurrentPassword: "Vortex2026!Secure",
            NewPassword: "123",
            ConfirmPassword: "123",
            CompanyId: 1
        );
        var weakResult = await Service.ChangeUserPasswordAsync(weakReq);
        weakResult.IsSuccess.Should().BeFalse();

        var validReq = new ChangePasswordRequest(
            UserId: 1,
            CurrentPassword: "Vortex2026!Secure",
            NewPassword: "NewSecret2026$Pass",
            ConfirmPassword: "NewSecret2026$Pass",
            CompanyId: 1
        );
        var validResult = await Service.ChangeUserPasswordAsync(validReq);
        validResult.IsSuccess.Should().BeTrue();
        validResult.Value.UserId.Should().Be(1);
        validResult.Value.FailedLoginAttempts.Should().Be(0);
        validResult.Value.IsLockedOut.Should().BeFalse();
    }

    [Fact]
    public async Task AdminResetPasswordAsync_Sets_Temporary_Password_And_Expiry()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var resetReq = new AdminResetPasswordRequest(
            UserId: 2,
            TemporaryPassword: "Temp2026!ResetKey",
            RequireChangeOnNextLogin: true,
            CompanyId: 1
        );

        var result = await Service.AdminResetPasswordAsync(resetReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.UserId.Should().Be(2);
        result.Value.MustChangePasswordOnLogin.Should().BeTrue();
        result.Value.IsLockedOut.Should().BeFalse();
    }

    [Fact]
    public async Task GenerateSingleUseToken_And_ValidateSingleUseToken_Workflow()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var genReq = new GenerateSingleUseTokenRequest(
            UserId: 1,
            TokenType: "RESET_PASSWORD",
            Email: "a.mendoza@vortex-logistics.com",
            CompanyId: 1
        );
        var genResult = await Service.GenerateSingleUseTokenAsync(genReq);
        genResult.IsSuccess.Should().BeTrue();
        genResult.Value.Should().NotBeNullOrWhiteSpace();

        var valReq = new ValidateSingleUseTokenRequest(
            UserId: 1,
            Token: genResult.Value,
            TokenType: "RESET_PASSWORD",
            CompanyId: 1
        );
        var valResult = await Service.ValidateSingleUseTokenAsync(valReq);
        valResult.IsSuccess.Should().BeTrue();
        valResult.Value.IsValid.Should().BeTrue();
        valResult.Value.Username.Should().Be("admin.vortex");

        var badValReq = valReq with { Token = "TOKEN_INEXISTENTE" };
        var badValResult = await Service.ValidateSingleUseTokenAsync(badValReq);
        badValResult.IsSuccess.Should().BeTrue();
        badValResult.Value.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task ConfirmUserEmailAsync_Updates_Profile_And_Status()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var confirmReq = new ConfirmEmailRequest(
            UserId: 1,
            Email: "nuevo.correo@vortex-logistics.com",
            ConfirmationToken: "CONFIRM-TOKEN-123",
            CompanyId: 1
        );

        var result = await Service.ConfirmUserEmailAsync(confirmReq);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();

        var profileResult = await Service.GetUserProfileAsync(1, 1);
        profileResult.IsSuccess.Should().BeTrue();
        profileResult.Value.Email.Should().Be("nuevo.correo@vortex-logistics.com");
    }

    [Fact]
    public async Task UnlockUserAccountAsync_Restores_Account_Access()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var unlockReq = new UnlockAccountRequest(
            UserId: 3,
            CompanyId: 1,
            Reason: "Desbloqueo solicitado por mesa de ayuda de soporte"
        );

        var result = await Service.UnlockUserAccountAsync(unlockReq);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
    }

    [Fact]
    public async Task UserProfilePreference_Get_And_Update_Cycle()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var profileResult = await Service.GetUserProfileAsync(1, 1);
        profileResult.IsSuccess.Should().BeTrue();
        profileResult.Value.Username.Should().Be("admin.vortex");

        var updateReq = new UpdateUserProfilePreferenceRequest(
            UserId: 1,
            FullName: "Lic. Alejandro Mendoza Carrillo - Actualizado",
            Email: "a.mendoza.updated@vortex-logistics.com",
            PhoneNumber: "55-9999-8888",
            MobileNumber: "55-4444-3333",
            Extension: "105",
            BaseLocation: "TERMINAL_NORTE_MTY",
            JobTitle: "Director Ejecutivo de Seguridad Corporativa",
            AvatarUrl: "https://vortex.com/avatars/amendoza.png",
            ThemePalette: "VTX-SYS-06-GRAPHITE",
            StatusColorPreset: "SEMAFORO_OPERATIVO",
            TimeZoneId: "America/Monterrey",
            PreferredLanguage: "es-MX",
            NotifyEmail: true,
            NotifySms: true,
            MinPurchaseApprovalLimit: 25000m,
            MaxPurchaseApprovalLimit: 1000000m,
            Observations: "Perfil corporativo VIP auditado",
            CompanyId: 1
        );

        var updateResult = await Service.UpdateUserProfileAsync(updateReq);
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.FullName.Should().Contain("Actualizado");
        updateResult.Value.BaseLocation.Should().Be("TERMINAL_NORTE_MTY");
        updateResult.Value.MaxPurchaseApprovalLimit.Should().Be(1000000m);
    }

    [Fact]
    public async Task SendEmailNotification_And_Filter_Messages()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var sendReq = new SendEmailNotificationRequest(
            CompanyId: 1,
            SenderEmail: "alertas@vortex-logistics.com",
            RecipientEmails: "gerencia@vortex.com",
            CcEmails: "operaciones@vortex.com",
            BccEmails: "",
            Subject: "Alerta de Desvío de Geocerca en Unidad U-802",
            BodyHtml: "<p>Se detectó parada no autorizada en ruta troncal.</p>",
            HasAttachments: false,
            AttachmentFileNames: "",
            SourceScreen: "EnviaCorreo"
        );

        var sendResult = await Service.SendEmailNotificationAsync(sendReq);
        sendResult.IsSuccess.Should().BeTrue();
        sendResult.Value.Subject.Should().Be("Alerta de Desvío de Geocerca en Unidad U-802");
        sendResult.Value.DeliveryStatus.Should().Be("ENVIADO");

        var filterReq = new EmailNotificationFilterRequest(
            CompanyId: 1,
            SearchText: "Geocerca",
            DeliveryStatus: "ENVIADO",
            StartDateUtc: null,
            EndDateUtc: null
        );

        var listResult = await Service.GetEmailNotificationsAsync(filterReq);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().Contain(m => m.Subject.Contains("Geocerca"));
    }

    [Fact]
    public async Task CorporateFileRepository_Register_And_Filter()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var fileReq = new RegisterFileRepositoryItemRequest(
            CompanyId: 1,
            FileCode: "DOC-EVIDENCIA-POD-99",
            FileName: "RemisionFirmada_Folio8820.pdf",
            OriginalFileName: "Scan_001.pdf",
            ContentType: "application/pdf",
            FileSizeBytes: 1048576,
            StoragePathUri: "https://storage.vortex.com/evidencias/POD_8820.pdf",
            Sha256Checksum: "abcd1234ef567890",
            DestinationEntity: "Unidades",
            DestinationEntityId: 10,
            Category: "EVIDENCIA",
            IsCompanyLogo: false
        );

        var fileResult = await Service.CreateFileRepositoryItemAsync(fileReq);
        fileResult.IsSuccess.Should().BeTrue();
        fileResult.Value.FileName.Should().Be("RemisionFirmada_Folio8820.pdf");

        var filterReq = new FileRepositoryFilterRequest(
            CompanyId: 1,
            SearchText: "RemisionFirmada",
            Category: "EVIDENCIA",
            DestinationEntity: null,
            DestinationEntityId: null
        );

        var filterResult = await Service.GetFileRepositoryItemsAsync(filterReq);
        filterResult.IsSuccess.Should().BeTrue();
        filterResult.Value.Should().Contain(f => f.FileCode == "DOC-EVIDENCIA-POD-99");
    }

    [Fact]
    public async Task Shareholder_And_Branch_Location_Crud()
    {
        await Service.GetSecurityKpiSummaryAsync(1);

        var shReq = new CreateShareholderRecordRequest(
            CompanyId: 1,
            ShareholderName: "Dra. Sofía Garza Quintanilla",
            TaxIdRfc: "GAQS820410M78",
            PostalCode: "66220",
            Nationality: "MEXICANA",
            ParticipationPercentage: 15.00m,
            SharesCount: 15000,
            CapitalContribution: 7500000m,
            IsLegalRepresentative: true
        );

        var shResult = await Service.CreateShareholderRecordAsync(shReq);
        shResult.IsSuccess.Should().BeTrue();
        shResult.Value.ShareholderName.Should().Be("Dra. Sofía Garza Quintanilla");

        var shList = await Service.GetShareholdersAsync(1, "Garza");
        shList.IsSuccess.Should().BeTrue();
        shList.Value.Should().Contain(s => s.TaxIdRfc == "GAQS820410M78");

        var branchReq = new CreateCorporateBranchBaseLocationRequest(
            CompanyId: 1,
            BaseCode: "BASE-GDL-04",
            BaseName: "Terminal Hub Guadalajara",
            OperationalZone: "PACIFICO",
            StreetAddress: "Av. Periférico Sur 7000",
            City: "Tlaquepaque",
            State: "Jalisco",
            Country: "MEXICO",
            PostalCode: "45600",
            ContactPhone: "33-3000-4000",
            CoordinatorName: "Lic. Miguel Ángel Corona",
            DisplayOrder: 4
        );

        var branchResult = await Service.CreateBranchBaseLocationAsync(branchReq);
        branchResult.IsSuccess.Should().BeTrue();
        branchResult.Value.BaseCode.Should().Be("BASE-GDL-04");

        var branchList = await Service.GetBranchBaseLocationsAsync(1, "Guadalajara");
        branchList.IsSuccess.Should().BeTrue();
        branchList.Value.Should().Contain(b => b.BaseCode == "BASE-GDL-04");
    }
}
