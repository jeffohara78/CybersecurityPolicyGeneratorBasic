using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CybersecurityPolicyGenerator
{
    public class PolicyGeneratorManager
    {
        private List<GeneratedPolicy> generatedPolicies = new List<GeneratedPolicy>();

        private int nextPolicyId = 1001;

        private string policyFilePath = "generatedPolicies.json";

        public PolicyGeneratorManager()
        {
            LoadPoliciesFromFile();
        }

        public void GenerateNewPolicy()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("       GENERATE SECURITY POLICY");
            Console.WriteLine("======================================");
            Console.WriteLine("This tool helps create a basic cybersecurity");
            Console.WriteLine("policy draft using answers you provide.");
            Console.WriteLine();
            Console.WriteLine("A policy is a written set of rules that explains");
            Console.WriteLine("how people should protect accounts, systems,");
            Console.WriteLine("devices, and company information.");
            Console.WriteLine();
            Console.WriteLine("This generator does not replace legal, HR,");
            Console.WriteLine("compliance, or cybersecurity review.");
            Console.WriteLine("It creates a starting draft that can be edited.");
            Console.WriteLine();
            Console.WriteLine("Enter 0 at any prompt to cancel without saving.");
            Console.WriteLine();

            PolicyRequest request = new PolicyRequest();

            request.OrganizationName = GetTextOrCancel("Organization name: ");

            if (request.OrganizationName == "0")
            {
                Console.WriteLine("Policy generation cancelled.");
                return;
            }

            request.PolicyType = GetPolicyTypeFromUser();

            if (request.PolicyType == "Cancel")
            {
                Console.WriteLine("Policy generation cancelled.");
                return;
            }

            request.PolicyOwner = GetTextOrCancel("Policy owner, such as IT, Security Team, HR, or Compliance: ");

            if (request.PolicyOwner == "0")
            {
                Console.WriteLine("Policy generation cancelled.");
                return;
            }

            request.MinimumPasswordLength = GetPasswordLengthFromUser();

            if (request.MinimumPasswordLength == 0)
            {
                Console.WriteLine("Policy generation cancelled.");
                return;
            }

            request.RequiresMfa = GetYesNoFromUser("\nShould important accounts require multi-factor authentication?");

            request.AllowsRemoteWork = GetYesNoFromUser("\nDoes the organization allow remote work?");

            request.HandlesSensitiveData = GetYesNoFromUser("\nDoes the organization handle sensitive, financial, customer, employee, or confidential data?");

            request.RequiresEmployeeTraining = GetYesNoFromUser("\nShould employees receive security awareness training?");

            GeneratedPolicy policy = BuildPolicy(request);

            generatedPolicies.Add(policy);

            SavePoliciesToFile();

            Console.WriteLine("\nPolicy generated and saved successfully.");
            Console.WriteLine($"Policy ID: {policy.PolicyId}");
            Console.WriteLine($"Policy Title: {policy.PolicyTitle}");
        }

        public void ViewGeneratedPolicies()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          GENERATED POLICIES");
            Console.WriteLine("======================================");

            if (generatedPolicies.Count == 0)
            {
                Console.WriteLine("No policies have been generated yet.");
                return;
            }

            foreach (GeneratedPolicy policy in generatedPolicies)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine($"Policy ID: {policy.PolicyId}");
                Console.WriteLine($"Title: {policy.PolicyTitle}");
                Console.WriteLine($"Date Generated: {policy.DateGenerated}");
            }
        }

        // UPDATED 06/12/2026:
        // Displays both the user's selected policy settings
        // and the full generated policy text.
        public void ViewFullPolicy()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("            VIEW FULL POLICY");
            Console.WriteLine("======================================");

            if (generatedPolicies.Count == 0)
            {
                Console.WriteLine("No policies have been generated yet.");
                return;
            }

            DisplayPolicySummary();

            int policyId = GetIdOrCancel("\nEnter Policy ID to view, or 0 to cancel: ");

            if (policyId == 0)
            {
                Console.WriteLine("View policy cancelled.");
                return;
            }

            GeneratedPolicy policy = generatedPolicies.Find(item => item.PolicyId == policyId);

            if (policy == null)
            {
                Console.WriteLine("No policy with that ID was found.");
                return;
            }

            Console.WriteLine("\n======================================");
            Console.WriteLine("        POLICY SETTINGS SUMMARY");
            Console.WriteLine("======================================");
            Console.WriteLine($"Organization: {policy.OrganizationName}");
            Console.WriteLine($"Policy Type: {policy.PolicyType}");
            Console.WriteLine($"Policy Owner: {policy.PolicyOwner}");
            Console.WriteLine($"Minimum Password Length: {policy.MinimumPasswordLength} characters");
            Console.WriteLine($"Requires MFA: {(policy.RequiresMfa ? "Yes" : "No")}");
            Console.WriteLine($"Allows Remote Work: {(policy.AllowsRemoteWork ? "Yes" : "No")}");
            Console.WriteLine($"Handles Sensitive Data: {(policy.HandlesSensitiveData ? "Yes" : "No")}");
            Console.WriteLine($"Requires Employee Training: {(policy.RequiresEmployeeTraining ? "Yes" : "No")}");
            Console.WriteLine();

            Console.WriteLine("======================================");
            Console.WriteLine(policy.PolicyTitle.ToUpper());
            Console.WriteLine("======================================");
            Console.WriteLine($"Policy ID: {policy.PolicyId}");
            Console.WriteLine($"Date Generated: {policy.DateGenerated}");
            Console.WriteLine();
            Console.WriteLine(policy.PolicyText);
        }

        public void ViewPolicyDashboard()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          POLICY DASHBOARD");
            Console.WriteLine("======================================");

            int passwordPolicies = 0;
            int remoteWorkPolicies = 0;
            int dataProtectionPolicies = 0;
            int generalPolicies = 0;

            foreach (GeneratedPolicy policy in generatedPolicies)
            {
                if (policy.PolicyTitle.Contains("Password"))
                {
                    passwordPolicies++;
                }
                else if (policy.PolicyTitle.Contains("Remote Work"))
                {
                    remoteWorkPolicies++;
                }
                else if (policy.PolicyTitle.Contains("Data Protection"))
                {
                    dataProtectionPolicies++;
                }
                else
                {
                    generalPolicies++;
                }
            }

            Console.WriteLine($"Total Generated Policies: {generatedPolicies.Count}");
            Console.WriteLine();
            Console.WriteLine("--- Policy Type Counts ---");
            Console.WriteLine($"Password Policies: {passwordPolicies}");
            Console.WriteLine($"Remote Work Policies: {remoteWorkPolicies}");
            Console.WriteLine($"Data Protection Policies: {dataProtectionPolicies}");
            Console.WriteLine($"General Security Policies: {generalPolicies}");
        }

        private GeneratedPolicy BuildPolicy(PolicyRequest request)
        {
            string title = $"{request.OrganizationName} - {request.PolicyType}";

            string policyText = "";

            policyText += "1. Purpose\n";
            policyText += $"The purpose of this policy is to define cybersecurity expectations for {request.OrganizationName}. ";
            policyText += "This policy is intended to help protect company systems, accounts, devices, and information from unauthorized access, misuse, or loss.\n\n";

            policyText += "2. Scope\n";
            policyText += "This policy applies to employees, contractors, temporary workers, and any other individuals who access company systems or information. ";
            policyText += "Users are expected to follow this policy when using company-owned or approved technology resources.\n\n";

            policyText += "3. Policy Owner\n";
            policyText += $"The owner of this policy is: {request.PolicyOwner}. ";
            policyText += "The policy owner is responsible for reviewing the policy, answering questions, and coordinating updates when business or security needs change.\n\n";

            policyText += "4. Account and Password Requirements\n";
            policyText += $"Users must create passwords or passphrases that are at least {request.MinimumPasswordLength} characters long. ";
            policyText += "Passwords should not be shared, reused across unrelated systems, or written down in unsecured locations. ";
            policyText += "Users should report suspected password exposure as soon as possible.\n\n";

            policyText += "5. Multi-Factor Authentication\n";

            if (request.RequiresMfa)
            {
                policyText += "Multi-factor authentication is required for important accounts, remote access, administrative accounts, and systems containing sensitive information. ";
                policyText += "Users must not approve authentication prompts they did not initiate.\n\n";
            }
            else
            {
                policyText += "Multi-factor authentication is not currently required for all accounts; however, it is strongly recommended for important systems and should be considered for future improvement.\n\n";
            }

            policyText += "6. Data Protection\n";

            if (request.HandlesSensitiveData)
            {
                policyText += "Sensitive data must be protected from unauthorized access, disclosure, loss, or misuse. ";
                policyText += "Access should be limited to users who need the information for approved business purposes. ";
                policyText += "Sensitive information should not be sent, stored, or shared through unapproved systems.\n\n";
            }
            else
            {
                policyText += "Users should still protect business information and avoid sharing company data through unapproved tools, even if sensitive data is not commonly handled.\n\n";
            }

            policyText += "7. Remote Work\n";

            if (request.AllowsRemoteWork)
            {
                policyText += "Remote workers must use approved devices, secure network connections, and company-approved applications when accessing business systems. ";
                policyText += "Users should avoid using public or shared computers for company work unless specifically approved.\n\n";
            }
            else
            {
                policyText += "Remote work is not generally permitted unless approved by management. ";
                policyText += "Any approved remote access should follow company security requirements.\n\n";
            }

            policyText += "8. Security Awareness Training\n";

            if (request.RequiresEmployeeTraining)
            {
                policyText += "Employees must complete required cybersecurity awareness training. ";
                policyText += "Training may include phishing awareness, password security, data protection, remote work safety, and incident reporting.\n\n";
            }
            else
            {
                policyText += "Formal security awareness training is not currently required, but users should still follow basic cybersecurity practices and report suspicious activity.\n\n";
            }

            policyText += "9. Incident Reporting\n";
            policyText += "Users must report suspicious emails, lost or stolen devices, suspected account compromise, malware warnings, accidental data sharing, or unusual system behavior. ";
            policyText += "Incidents should be reported as soon as possible so the organization can respond quickly and reduce potential harm.\n\n";

            policyText += "10. Review and Updates\n";
            policyText += "This policy should be reviewed periodically and updated when systems, risks, business processes, or legal requirements change. ";
            policyText += "Users may be required to acknowledge updated versions of this policy.\n";

            // UPDATED 06/12/2026:
            // Sends the user's original answers into the generated policy
            // so they can be displayed later in the policy summary.
            GeneratedPolicy policy = new GeneratedPolicy(
                nextPolicyId,
                title,
                policyText,
                request
            );

            nextPolicyId++;

            return policy;
        }

        private string GetPolicyTypeFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose policy type:");
                Console.WriteLine("1. General Security Policy");
                Console.WriteLine("2. Password Policy");
                Console.WriteLine("3. Remote Work Security Policy");
                Console.WriteLine("4. Data Protection Policy");
                Console.WriteLine("0. Cancel and return to main menu");
                Console.Write("Choose option 0 through 4: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "General Security Policy";
                if (choice == "2") return "Password Policy";
                if (choice == "3") return "Remote Work Security Policy";
                if (choice == "4") return "Data Protection Policy";
                if (choice == "0") return "Cancel";

                Console.WriteLine("Invalid option. Please choose 0 through 4.");
            }
        }

        private int GetPasswordLengthFromUser()
        {
            while (true)
            {
                Console.Write("\nMinimum password length, such as 12 or 14, or 0 to cancel: ");

                string input = Console.ReadLine().Trim();

                bool isValidNumber = int.TryParse(input, out int length);

                if (isValidNumber && length == 0)
                {
                    return 0;
                }

                if (isValidNumber && length >= 8)
                {
                    return length;
                }

                Console.WriteLine("Invalid length. Enter 8 or higher, or 0 to cancel.");
            }
        }

        private bool GetYesNoFromUser(string question)
        {
            while (true)
            {
                Console.WriteLine(question);
                Console.WriteLine("1. Yes");
                Console.WriteLine("2. No");
                Console.Write("Choose option 1 or 2: ");

                string choice = Console.ReadLine();

                if (choice == "1") return true;
                if (choice == "2") return false;

                Console.WriteLine("Invalid option. Please choose 1 or 2.");
            }
        }

        private string GetTextOrCancel(string prompt)
        {
            Console.Write(prompt);

            return Console.ReadLine().Trim();
        }

        private int GetIdOrCancel(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine().Trim();

                bool isValidNumber = int.TryParse(input, out int id);

                if (isValidNumber)
                {
                    return id;
                }

                Console.WriteLine("Invalid input. Enter a number, or 0 to cancel.");
            }
        }

        private void DisplayPolicySummary()
        {
            Console.WriteLine("\n--- Generated Policies ---");

            foreach (GeneratedPolicy policy in generatedPolicies)
            {
                Console.WriteLine($"Policy ID: {policy.PolicyId} | {policy.PolicyTitle}");
            }
        }

        private void SavePoliciesToFile()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string policyJson = JsonSerializer.Serialize(generatedPolicies, options);

            File.WriteAllText(policyFilePath, policyJson);
        }

        private void LoadPoliciesFromFile()
        {
            if (File.Exists(policyFilePath))
            {
                string policyJson = File.ReadAllText(policyFilePath);

                if (!string.IsNullOrWhiteSpace(policyJson))
                {
                    generatedPolicies = JsonSerializer.Deserialize<List<GeneratedPolicy>>(policyJson);

                    if (generatedPolicies == null)
                    {
                        generatedPolicies = new List<GeneratedPolicy>();
                    }
                }
            }

            foreach (GeneratedPolicy policy in generatedPolicies)
            {
                if (policy.PolicyId >= nextPolicyId)
                {
                    nextPolicyId = policy.PolicyId + 1;
                }
            }
        }
    }
}