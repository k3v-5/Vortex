using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies
{
    public class OperatorTripSettlementDefaultPolicy : IOperatorTripSettlementPolicy
    {
        public string TenantCode => "STANDARD";

        public (decimal BaseSalary, decimal SafetyBonus, decimal CrossBorderBonus) CalculateDriverSalary(
            decimal loadedKm,
            decimal emptyKm,
            decimal baseFreightAmount,
            bool isB1CrossBorder)
        {
            var baseSalary = (loadedKm * 1.65m) + (emptyKm * 1.10m);
            var safetyBonus = loadedKm > 0 ? 500.00m : 0.00m;
            var crossBorderBonus = isB1CrossBorder ? 900.00m : 0.00m;

            return (Math.Round(baseSalary, 2), safetyBonus, crossBorderBonus);
        }

        public (decimal DeductionAmount, bool ExceededTolerance, decimal VariancePercentage) CalculateFuelExcessDeduction(
            decimal actualFuelLiters,
            decimal standardFuelLiters,
            decimal dieselPricePerLiter)
        {
            if (standardFuelLiters <= 0) return (0.00m, false, 0.00m);

            var diffLiters = actualFuelLiters - standardFuelLiters;
            var variancePct = (diffLiters / standardFuelLiters) * 100m;

            if (variancePct > 5.0m)
            {
                var excessLiters = actualFuelLiters - (standardFuelLiters * 1.05m);
                var deduction = excessLiters * dieselPricePerLiter;
                return (Math.Round(Math.Max(0m, deduction), 2), true, Math.Round(variancePct, 2));
            }

            return (0.00m, false, Math.Round(variancePct, 2));
        }

        public decimal CalculateDocumentHoldAmount(string documentType, decimal tripFreightAmount)
        {
            return 1500.00m;
        }

        public (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
            OperatorTripSettlement settlement,
            bool hasPendingPodHold,
            string? authorizationToken)
        {
            if (settlement.Status == "AUTORIZADO" || settlement.Status == "PAGADO")
            {
                return (false, "La liquidación ya se encuentra autorizada o pagada previamente.");
            }

            if (settlement.NetPayableAmount < 0)
            {
                if (string.IsNullOrWhiteSpace(authorizationToken))
                {
                    return (false, "La liquidación arroja saldo negativo al operador. Se requiere token de autorización de gerencia.");
                }
            }

            return (true, null);
        }

        public string GenerateSettlementDigitalStamp(OperatorTripSettlement settlement, string authorizingUser)
        {
            var rawData = $"{settlement.CompanyId}|{settlement.SettlementFolio}|{settlement.NetPayableAmount:F2}|{authorizingUser}|VORTEX-OPERATOR-SETTLEMENT";
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToHexString(bytes);
        }
    }

    public class OperatorTripSettlementStrictPolicy : IOperatorTripSettlementPolicy
    {
        public string TenantCode => "SPECIALIZED";

        public (decimal BaseSalary, decimal SafetyBonus, decimal CrossBorderBonus) CalculateDriverSalary(
            decimal loadedKm,
            decimal emptyKm,
            decimal baseFreightAmount,
            bool isB1CrossBorder)
        {
            var baseSalary = (loadedKm * 2.10m) + (emptyKm * 1.35m);
            var safetyBonus = loadedKm > 0 ? 1000.00m : 0.00m;
            var crossBorderBonus = isB1CrossBorder ? 1600.00m : 0.00m;

            return (Math.Round(baseSalary, 2), safetyBonus, crossBorderBonus);
        }

        public (decimal DeductionAmount, bool ExceededTolerance, decimal VariancePercentage) CalculateFuelExcessDeduction(
            decimal actualFuelLiters,
            decimal standardFuelLiters,
            decimal dieselPricePerLiter)
        {
            if (standardFuelLiters <= 0) return (0.00m, false, 0.00m);

            var diffLiters = actualFuelLiters - standardFuelLiters;
            var variancePct = (diffLiters / standardFuelLiters) * 100m;

            if (variancePct > 2.0m)
            {
                var excessLiters = actualFuelLiters - (standardFuelLiters * 1.02m);
                var deduction = excessLiters * dieselPricePerLiter;
                return (Math.Round(Math.Max(0m, deduction), 2), true, Math.Round(variancePct, 2));
            }

            return (0.00m, false, Math.Round(variancePct, 2));
        }

        public decimal CalculateDocumentHoldAmount(string documentType, decimal tripFreightAmount)
        {
            var pctAmount = tripFreightAmount * 0.15m;
            return Math.Max(3500.00m, Math.Round(pctAmount, 2));
        }

        public (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
            OperatorTripSettlement settlement,
            bool hasPendingPodHold,
            string? authorizationToken)
        {
            if (settlement.Status == "AUTORIZADO" || settlement.Status == "PAGADO")
            {
                return (false, "La liquidación ya se encuentra autorizada o pagada previamente.");
            }

            if (hasPendingPodHold || settlement.HasDocumentHold || settlement.PendingDocumentHoldCount > 0)
            {
                return (false, "Bloqueo por papelería pendiente: existen cartas porte o evidencias de entrega pendientes de recibir y validar documentalmente.");
            }

            if (settlement.NetPayableAmount < 0 && string.IsNullOrWhiteSpace(authorizationToken))
            {
                return (false, "Liquidación con saldo a favor de la empresa requiere token de autorización de gerencia.");
            }

            return (true, null);
        }

        public string GenerateSettlementDigitalStamp(OperatorTripSettlement settlement, string authorizingUser)
        {
            var rawData = $"{settlement.CompanyId}|{settlement.SettlementFolio}|{settlement.OperatorId}|{settlement.NetPayableAmount:F2}|{settlement.Currency}|{authorizingUser}|VORTEX-SPECIALIZED-SETTLEMENT";
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToHexString(bytes);
        }
    }
}
