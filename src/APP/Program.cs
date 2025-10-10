using System;

namespace SimsConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SIMS Console ===");
                Console.WriteLine("1) View Incidents");
                Console.WriteLine("2) Report Incident");
                Console.WriteLine("3) Exit");
                Console.Write("Choose option: ");

                var input = Console.ReadLine()?.Trim();

                switch (input)
                {
                    case "1":
                        ViewIncidents();
                        break;
                    case "2":
                        ReportIncident();
                        break;
                    case "3":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try 1, 2, or 3.");
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        static void ViewIncidents()
        {
            Console.WriteLine("[TODO] Will call API: GET /incidents");
        }

        static void ReportIncident()
        {
            Console.WriteLine("[TODO] Will call API: POST /incidents");
        }
    }
}