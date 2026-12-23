namespace Vortex.Application.Tenancy;

public interface ITenantContext
{
    int CurrentCompanyId { get; }
    string CurrentUser { get; }
    void SetTenant(int companyId, string user = "SYSTEM");
}
