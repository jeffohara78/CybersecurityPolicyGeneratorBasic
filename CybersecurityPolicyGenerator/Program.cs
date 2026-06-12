using System;

namespace CybersecurityPolicyGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            PolicyGeneratorManager manager = new PolicyGeneratorManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("       CYBERSECURITY POLICY GENERATOR");
                Console.WriteLine("==========================================");
                Console.WriteLine("Generate basic cybersecurity policy drafts");
                Console.WriteLine("from guided business and security questions.");
                Console.WriteLine();
                Console.WriteLine("1. Generate new policy");
                Console.WriteLine("2. View generated policy list");
                Console.WriteLine("3. View full policy");
                Console.WriteLine("4. View policy dashboard");
                Console.WriteLine("5. Exit");
                Console.Write("\nChoose an option 1 through 5: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.GenerateNewPolicy();
                }
                else if (choice == "2")
                {
                    manager.ViewGeneratedPolicies();
                }
                else if (choice == "3")
                {
                    manager.ViewFullPolicy();
                }
                else if (choice == "4")
                {
                    manager.ViewPolicyDashboard();
                }
                else if (choice == "5")
                {
                    running = false;
                    Console.WriteLine("Exiting Cybersecurity Policy Generator.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 5.");
                }
            }
        }
    }
}