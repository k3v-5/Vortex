using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies
{
        public class ServiceDeskDefaultPolicy : IServiceDeskPolicy
    {
        public string TenantCode => "STD";

        public int CalculateSlaHours(string priority, string moduleCategory, bool isCriticalSystemHalt)
        {
            if (isCriticalSystemHalt) return 4;

            return priority switch
            {
                "CriticaSLA" => 8,
                "Alta" => 24,
                "Media" => 72,
                "Baja" => 120,
                _ => 48
            };
        }

        public bool RequiresCryptographicClosingSeal(string priority, bool isCriticalSystemHalt)
        {

            return isCriticalSystemHalt;
        }

        public (bool IsValid, string? ErrorMessage) ValidateTicketClosure(ServiceDeskTicket ticket, string? closingTokenHmac)
        {
            if (ticket.Status != "Resuelto" && ticket.Status != "EnPruebas" && ticket.Status != "EnProceso")
            {
                return (false, "El ticket debe estar en estado Resuelto, En Pruebas o En Proceso para poder cerrarse.");
            }

            if (RequiresCryptographicClosingSeal(ticket.Priority, ticket.IsCriticalSystemHalt) &&
                string.IsNullOrWhiteSpace(closingTokenHmac))
            {
                return (false, "El ticket de paro crítico requiere un token de autorización para cierre administrativo.");
            }

            return (true, null);
        }

        public string GenerateClosingSeal(ServiceDeskTicket ticket, string closingUser)
        {
            var rawData = $"{ticket.CompanyId}|{ticket.TicketFolio}|{ticket.ReportedAtUtc:O}|{closingUser}|VTX-HELPDESK-2026";
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToHexString(bytes);
        }
    }

        public class ServiceDeskStrictPolicy : IServiceDeskPolicy
    {
        public string TenantCode => "SPEC";
        private const string SecretKey = "VTX_HELPDESK_ITIL_KEY_2026";

        public int CalculateSlaHours(string priority, string moduleCategory, bool isCriticalSystemHalt)
        {

            if (isCriticalSystemHalt || moduleCategory.Equals("Trafico", StringComparison.OrdinalIgnoreCase) ||
                moduleCategory.Equals("Facturacion", StringComparison.OrdinalIgnoreCase))
            {
                if (priority == "CriticaSLA" || isCriticalSystemHalt) return 2; 
                return 8;
            }

            return priority switch
            {
                "CriticaSLA" => 4,
                "Alta" => 12,
                "Media" => 24,
                "Baja" => 48,
                _ => 24
            };
        }

        public bool RequiresCryptographicClosingSeal(string priority, bool isCriticalSystemHalt)
        {

            return isCriticalSystemHalt || priority == "CriticaSLA" || priority == "Alta";
        }

        public (bool IsValid, string? ErrorMessage) ValidateTicketClosure(ServiceDeskTicket ticket, string? closingTokenHmac)
        {
            if (ticket.Status != "Resuelto")
            {
                return (false, "En política especializada, el ticket debe ser validado y marcado como Resuelto antes de emitir el cierre formal.");
            }

            if (string.IsNullOrWhiteSpace(ticket.ResolutionNotes) || ticket.ResolutionNotes.Length < 15)
            {
                return (false, "La justificación de resolución técnica (RCA/Bitácora) es obligatoria y debe contener al menos 15 caracteres.");
            }

            if (RequiresCryptographicClosingSeal(ticket.Priority, ticket.IsCriticalSystemHalt))
            {
                if (string.IsNullOrWhiteSpace(closingTokenHmac))
                {
                    return (false, "Falta el token de conformidad del usuario o auditor.");
                }
            }

            return (true, null);
        }

        public string GenerateClosingSeal(ServiceDeskTicket ticket, string closingUser)
        {
            var rawData = $"{ticket.CompanyId}|{ticket.TicketFolio}|{ticket.ResolutionNotes}|{closingUser}|{DateTime.UtcNow:yyyyMMddHH}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var bytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToHexString(bytes);
        }
    }
}
