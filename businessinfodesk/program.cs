using System;
 
namespace BusinessInformationDesk.App
{
   internal class Program
   {
       static void Main(string[] args)
       {
           // Display the application title and student information.
           Console.WriteLine("========================================");
           Console.WriteLine("       BUSINESS INFORMATION DESK");
           Console.WriteLine("========================================");
           Console.WriteLine("Student Name: Your Name");
           Console.WriteLine("Course Name: Introduction to C# Programming");
           Console.WriteLine();
           Console.WriteLine("Welcome! This application calculates an annual department budget.");
           Console.WriteLine();
 
           // Ask the user to enter department and staff information.
           Console.Write("Enter department name: ");
           string departmentName = Console.ReadLine() ?? "";
 
           Console.Write("Enter staff member's name: ");
           string staffName = Console.ReadLine() ?? "";
 
           // Read the monthly budget and check whether it is a valid number.
           Console.Write("Enter monthly budget amount: ");
           string budgetInput = Console.ReadLine() ?? "";
 
           decimal monthlyBudget;
 
           if (decimal.TryParse(budgetInput, out monthlyBudget)
               && monthlyBudget >= 0)
           {
               // Calculate the estimated annual budget for twelve months.
               decimal annualBudget = monthlyBudget * 12;
 
               // Display the collected information in a readable format.
               Console.WriteLine();
               Console.WriteLine("========================================");
               Console.WriteLine("       DEPARTMENT BUDGET SUMMARY");
               Console.WriteLine("========================================");
               Console.WriteLine($"Department Name : {departmentName}");
               Console.WriteLine($"Staff Member    : {staffName}");
               Console.WriteLine($"Monthly Budget  : {monthlyBudget:N2}");
               Console.WriteLine($"Annual Budget  : {annualBudget:N2}");
               Console.WriteLine("========================================");
           }
           else
           {
               // Show an error message instead of crashing on invalid input.
               Console.WriteLine();
               Console.WriteLine("Invalid budget amount.");
               Console.WriteLine("Please enter a valid non-negative number.");
           }
 
           Console.WriteLine();
           Console.WriteLine("Press any key to exit...");
           Console.ReadKey();
       }
   }
}