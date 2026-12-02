using System;
using System.Collections.Generic;

class Program
{
    private List<Activity> _activities = new List<Activity>();

    static void Main(string[] args)
    {
        Program program = new Program();
        program.RunMenu();
    }

    public void RunMenu()
    {
        // Pre-populate with at least one activity of each type to satisfy the prompt baseline
        _activities.Add(new Running("03 Nov 2022", 30, 3.0));
        _activities.Add(new Cycling("04 Nov 2022", 45, 15.0));
        _activities.Add(new Swimming("05 Nov 2022", 40, 20));

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\nExercise Tracking Menu:");
            Console.WriteLine("1. Add Activity");
            Console.WriteLine("2. Display Activity Summaries");
            Console.WriteLine("3. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddActivity();
                    break;
                case "2":
                    DisplaySummaries();
                    break;
                case "3":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private void AddActivity()
    {
        Console.WriteLine("\nSelect Activity Type:");
        Console.WriteLine("1. Running");
        Console.WriteLine("2. Cycling");
        Console.WriteLine("3. Swimming");
        Console.Write("Choice: ");
        string typeChoice = Console.ReadLine();

        Console.Write("Enter date (e.g., 03 Nov 2022): ");
        string date = Console.ReadLine();

        Console.Write("Enter length in minutes: ");
        int minutes = int.Parse(Console.ReadLine());

        if (typeChoice == "1")
        {
            Console.Write("Enter distance (miles): ");
            double distance = double.Parse(Console.ReadLine());
            _activities.Add(new Running(date, minutes, distance));
        }
        else if (typeChoice == "2")
        {
            Console.Write("Enter speed (mph): ");
            double speed = double.Parse(Console.ReadLine());
            _activities.Add(new Cycling(date, minutes, speed));
        }
        else if (typeChoice == "3")
        {
            Console.Write("Enter number of laps: ");
            int laps = int.Parse(Console.ReadLine());
            _activities.Add(new Swimming(date, minutes, laps));
        }
        else
        {
            Console.WriteLine("Invalid activity type.");
        }
    }

    private void DisplaySummaries()
    {
        Console.WriteLine("\n--- Exercise Summaries ---");
        foreach (Activity activity in _activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}