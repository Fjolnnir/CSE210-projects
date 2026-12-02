using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address lectureAddress = new Address("142 S 2nd E", "Rexburg", "ID", "USA");
        Address receptionAddress = new Address("400 W 100 S", "Provo", "UT", "USA");
        Address outdoorAddress = new Address("3130 N 30th St", "Colorado Springs", "CO", "USA");

        // Create at least one event of each type
        Lecture techLecture = new Lecture(
            "Future of Artificial Intelligence",
            "An in-depth look at modern machine learning architectures.",
            "October 15, 2026",
            "7:00 PM",
            lectureAddress,
            "Dr. Random Lady",
            250
        );

        Reception galaReception = new Reception(
            "Annual Tech Innovators Gala",
            "Networking dinner and awards ceremony for local founders.",
            "November 4, 2026",
            "6:30 PM",
            receptionAddress,
            "rsvp@innovatorsgala.com"
        );

        OutdoorGathering summerFestival = new OutdoorGathering(
            "Community Acoustic Night",
            "Live local music and food trucks under the stars.",
            "July 22, 2026",
            "8:00 PM",
            outdoorAddress,
            "Clear skies, 72°F with a light breeze"
        );

        List<Event> events = new List<Event>
        {
            techLecture,
            galaReception,
            summerFestival
        };

        string choice = "";
        while (choice != "5")
        {
            DisplayMenu();
            choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    DisplayEventMessages(events, "standard");
                    break;
                case "2":
                    DisplayEventMessages(events, "full");
                    break;
                case "3":
                    DisplayEventMessages(events, "short");
                    break;
                case "4":
                    DisplayAllMessages(events);
                    break;
                case "5":
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1-5.\n");
                    break;
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("=== Event Marketing Message Generator ===");
        Console.WriteLine("1. View Standard Details for All Events");
        Console.WriteLine("2. View Full Details for All Events");
        Console.WriteLine("3. View Short Descriptions for All Events");
        Console.WriteLine("4. View All Marketing Messages (Full Report)");
        Console.WriteLine("5. Quit");
        Console.Write("Select an option: ");
    }

    private static void DisplayEventMessages(List<Event> events, string messageType)
    {
        foreach (Event evt in events)
        {
            Console.WriteLine("-----------------------------------------");
            if (messageType == "standard")
            {
                Console.WriteLine(evt.GetStandardDetails());
            }
            else if (messageType == "full")
            {
                Console.WriteLine(evt.GetFullDetails());
            }
            else if (messageType == "short")
            {
                Console.WriteLine(evt.GetShortDescription());
            }
        }
        Console.WriteLine("-----------------------------------------\n");
    }

    private static void DisplayAllMessages(List<Event> events)
    {
        foreach (Event evt in events)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("--- SHORT DESCRIPTION ---");
            Console.WriteLine(evt.GetShortDescription());
            Console.WriteLine("\n--- STANDARD DETAILS ---");
            Console.WriteLine(evt.GetStandardDetails());
            Console.WriteLine("\n--- FULL DETAILS ---");
            Console.WriteLine(evt.GetFullDetails());
            Console.WriteLine("=========================================\n");
        }
    }
}