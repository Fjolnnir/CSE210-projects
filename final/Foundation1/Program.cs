using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("10 Tips for Better Sleep", "HealthDaily", 540);
        video1.AddComment(new Comment("Sarah M.", "Keeping my room cooler helped immediately."));
        video1.AddComment(new Comment("Marcus88", "Great breakdown of why screens affect melatonin."));
        video1.AddComment(new Comment("Elena R.", "Could you do a follow-up on morning sunlight?"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Building a Mechanical Keyboard from Scratch", "TechBench", 1280);
        video2.AddComment(new Comment("KeyCapFan", "Those tactile switches sound super clean."));
        video2.AddComment(new Comment("DevOwen", "What lube did you use on the stabilizers?"));
        video2.AddComment(new Comment("Alex P.", "Best soldering tutorial I have seen on YouTube."));
        video2.AddComment(new Comment("J.K.", "Ordered the same aluminum case after watching this!"));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("5-Minute Campfire Breakfast Skillet", "TrailKitchen", 315);
        video3.AddComment(new Comment("HikerDan", "Made this in Yellowstone last weekend—10/10."));
        video3.AddComment(new Comment("Clara B.", "Pre-chopping the peppers at home saves so much time."));
        video3.AddComment(new Comment("OutdoorLife", "Cast iron really is the best for camp cooking."));
        videos.Add(video3);

        // Menu loop
        bool isRunning = true;
        while (isRunning)
        {
            DisplayMenu();
            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                DisplayAllVideos(videos);
            }
            else if (choice == "2")
            {
                isRunning = false;
                Console.WriteLine("Exiting program. Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option. Please enter 1 or 2.\n");
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("=== YouTube Product Awareness Tracker ===");
        Console.WriteLine("1. Display all tracked videos and comments");
        Console.WriteLine("2. Quit");
        Console.Write("Select an option: ");
    }

    private static void DisplayAllVideos(List<Video> videos)
    {
        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
        }
    }
}