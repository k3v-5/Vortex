using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
        public interface IServiceDeskPolicy
    {
        string TenantCode { get; }

                int CalculateSlaHours(string priority, string moduleCategory, bool isCriticalSystemHalt);

                bool RequiresCryptographicClosingSeal(string priority, bool isCriticalSystemHalt);

                (bool IsValid, string? ErrorMessage) ValidateTicketClosure(ServiceDeskTicket ticket, string? closingTokenHmac);

                string GenerateClosingSeal(ServiceDeskTicket ticket, string closingUser);
    }
}
