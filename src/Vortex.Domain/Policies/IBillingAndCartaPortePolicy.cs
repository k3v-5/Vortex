using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
    public interface IBillingAndCartaPortePolicy
    {
        string PolicyName { get; }
        bool RequirePreDispatchCartaPorteTimbrado { get; }
        bool RequireRealTimeGpsGeoreferenceValidation { get; }
        bool RequireHazMatEnvironmentalInsuranceValidation { get; }
        bool AllowCancellationWithoutSubstituteForMotivo01 { get; }
        int MaximumGpsDeviationToleranceMeters { get; }
        string ComputeDocumentHash(string documentData);
    }

    public class DefaultBillingAndCartaPortePolicy : IBillingAndCartaPortePolicy
    {
        public string PolicyName => "Default_BillingAndCartaPorte_Policy";
        public bool RequirePreDispatchCartaPorteTimbrado => false;
        public bool RequireRealTimeGpsGeoreferenceValidation => false;
        public bool RequireHazMatEnvironmentalInsuranceValidation => true;
        public bool AllowCancellationWithoutSubstituteForMotivo01 => false; 
        public int MaximumGpsDeviationToleranceMeters => 5000; 

        public string ComputeDocumentHash(string documentData)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(documentData);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }

    public class StrictProfileBillingAndCartaPortePolicy : IBillingAndCartaPortePolicy
    {
        public string PolicyName => "Specialized_BillingAndCartaPorte_Policy";
        public bool RequirePreDispatchCartaPorteTimbrado => true;
        public bool RequireRealTimeGpsGeoreferenceValidation => true;
        public bool RequireHazMatEnvironmentalInsuranceValidation => true;
        public bool AllowCancellationWithoutSubstituteForMotivo01 => false;
        public int MaximumGpsDeviationToleranceMeters => 500; 

        public string ComputeDocumentHash(string documentData)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(documentData);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
