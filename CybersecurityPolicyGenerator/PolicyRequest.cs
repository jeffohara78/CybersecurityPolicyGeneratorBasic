namespace CybersecurityPolicyGenerator
{
    public class PolicyRequest
    {
        public string OrganizationName { get; set; }

        public string PolicyType { get; set; }

        public bool RequiresMfa { get; set; }

        public int MinimumPasswordLength { get; set; }

        public bool AllowsRemoteWork { get; set; }

        public bool HandlesSensitiveData { get; set; }

        public bool RequiresEmployeeTraining { get; set; }

        public string PolicyOwner { get; set; }

        public PolicyRequest()
        {
            OrganizationName = "";
            PolicyType = "";
            PolicyOwner = "";
        }
    }
}