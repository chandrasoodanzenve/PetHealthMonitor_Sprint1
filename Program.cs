using System;
using System.Collections.Generic;
using System.Linq;
using Day2basics.Models;

namespace PetHealthApp
{
    
    

    class Program
    {
        static void Main(string[] args)
        {
            
            List<PetActivity> activityLogs = new List<PetActivity>();

            Console.WriteLine("===== PET HEALTH MONITORING SYSTEM =====");

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Add New Activity Log");
                Console.WriteLine("2. View All Logs");
                Console.WriteLine("3. Pets Low healthScore alerts");
                Console.WriteLine("4. Exit");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    
                    PetActivity log = new PetActivity();

                    Console.Write("Enter Pet Name: ");
                    log.PetName = Console.ReadLine();

                    Console.Write("Enter Activity (Eating/Playing/Sleeping): ");
                    log.ActivityType = Console.ReadLine();

                    Console.Write("Enter Health Score (1-100): ");
                    log.HealthScore = int.Parse(Console.ReadLine());

                    Console.Write("Enter Breed: ");
                    log.Breed = Console.ReadLine();

                    Console.Write("Enter Weight (kg): ");
                    log.Weight = double.Parse(Console.ReadLine());

                    log.LogTime = DateTime.Now;

                    activityLogs.Add(log);
                    Console.WriteLine(" Log Added Successfully!");
                }
                else if (choice == "2")
                {
                    
                    Console.WriteLine("\n--- Displaying All Logs ---");
                    if (activityLogs.Count == 0) Console.WriteLine("No logs found!");

                    foreach (var item in activityLogs)
                    {
                        Console.WriteLine($"[{item.LogTime}] {item.PetName} was {item.ActivityType} And Pet Breed is {item.Breed} and his Weight: {item.Weight}Kg. Health: {item.HealthScore}%");
                    }
                }
                else if(choice == "3")
                {
                    Console.WriteLine("\n Health Alert : Pets with low healthscore (<50)");

                    var emergencyLogs = activityLogs.Where(log => log.HealthScore < 50).ToList();
                    if (emergencyLogs.Count == 0) Console.WriteLine("No pets in critical condition!");
                    foreach (var item in emergencyLogs)
                    {
                        Console.WriteLine($"[{item.LogTime}] {item.PetName} was {item.ActivityType} And Pet Breed is {item.Breed} and his Weight: {item.Weight}Kg. Health: {item.HealthScore}%");
                    }
                }
                else if (choice == "4")
                {
                    break;
                }

                else
                {
                    Console.WriteLine("Invalid input, try again.");
                }
            }

            Console.WriteLine("System Closing... Have a great day!");
        }
    }
}