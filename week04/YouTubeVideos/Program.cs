using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Morning Desk Setup & Productivity Routine", "TechWithLiam", 645);
        video1.AddComment(new Comment("Maya Lin", "Love that mechanical keyboard and clean desk mat."));
        video1.AddComment(new Comment("Devon Brooks", "What monitor arm are you using in this clip?"));
        video1.AddComment(new Comment("Priya Nair", "Super calm morning routine, great pacing."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("5 Trail Running Essentials for Beginners", "OutdoorPulse", 512);
        video2.AddComment(new Comment("Carlos Mendez", "Those hydration vests make a huge difference on long runs."));
        video2.AddComment(new Comment("Hannah Abbott", "Helpful breakdown without overcomplicating gear."));
        video2.AddComment(new Comment("Samira Patel", "Tried those trail shoes last weekend and they grip well."));
        video2.AddComment(new Comment("Noah Lindholm", "Would love a follow-up on electrolytes for hot weather."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Home Espresso Bar Tour & Grinder Comparison", "BrewCraftDaily", 780);
        video3.AddComment(new Comment("Elena Novak", "The single-dose grinder looks super consistent."));
        video3.AddComment(new Comment("Tariq Hassan", "Great side-by-side shot pull comparison."));
        video3.AddComment(new Comment("Grace Okafor", "That scale timer integration is so clean."));
        videos.Add(video3);

        // Video 4
        Video video4 = new Video("Packing Light for a 4-Day City Trip", "RouteAndCarry", 430);
        video4.AddComment(new Comment("Benny Alvarez", "Packing cubes save me every single time."));
        video4.AddComment(new Comment("Chloe Bennett", "That carry-on backpack fits way more than it looks."));
        video4.AddComment(new Comment("Owen Gallagher", "Solid tip on rolling knitwear instead of folding."));
        videos.Add(video4);

        // Display all videos and their comments
        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
        }

        Console.WriteLine("--------------------------------------------------");
    }
}