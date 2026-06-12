using System;

namespace CybersecurityPolicyGenerator
{
    public class GeneratedPolicy
    {
        public int PolicyId { get; set; }
        public DateTime DateGenerated { get; set; }
        public string PolicyTitle { get; set; }
        public string PolicyText { get; set; }

        // NEW 06/12/2026:
        // Stores the answers the user selected when generating the policy.
        public string OrganizationName { get; set; }
        public string PolicyType { get; set; }
        public string PolicyOwner { get; set; }
        public int MinimumPasswordLength { get; set; }
        public bool RequiresMfa { get; set; }
        public bool AllowsRemoteWork { get; set; }
        public bool HandlesSensitiveData { get; set; }
        public bool RequiresEmployeeTraining { get; set; }

        public GeneratedPolicy()
        {
        }

        // UPDATED 06/12/2026:
        // Constructor now stores both the generated policy text
        // and the user's policy settings.
        public GeneratedPolicy(int policyId, string policyTitle, string policyText, PolicyRequest request)
        {
            PolicyId = policyId;
            DateGenerated = DateTime.Now;
            PolicyTitle = policyTitle;
            PolicyText = policyText;

            OrganizationName = request.OrganizationName;
            PolicyType = request.PolicyType;
            PolicyOwner = request.PolicyOwner;
            MinimumPasswordLength = request.MinimumPasswordLength;
            RequiresMfa = request.RequiresMfa;
            AllowsRemoteWork = request.AllowsRemoteWork;
            HandlesSensitiveData = request.HandlesSensitiveData;
            RequiresEmployeeTraining = request.RequiresEmployeeTraining;
        }
    }
}