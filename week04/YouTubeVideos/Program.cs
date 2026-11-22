using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>
        {
            new Video("A Day in the Mountains", "Alex Morgan", 845),
            new Video("Making the Perfect Cup of Coffee", "Jamie Lee", 612),
            new Video("Beginner's Guide to Gardening", "Taylor Kim", 1080),
            new Video("Building a Desk from Scratch", "Jordan Rivera", 1325)
        };

        videos[0].AddComment(new Comment("Riley", "The views from the trail are amazing."));
        videos[0].AddComment(new Comment("Morgan", "This is inspiring me to go hiking."));
        videos[0].AddComment(new Comment("Casey", "Thanks for sharing this adventure!"));

        videos[1].AddComment(new Comment("Avery", "I tried this method and loved it."));
        videos[1].AddComment(new Comment("Quinn", "Great explanation of the grind size."));
        videos[1].AddComment(new Comment("Drew", "Now I want a cup of coffee."));

        videos[2].AddComment(new Comment("Sam", "These tips helped my garden a lot."));
        videos[2].AddComment(new Comment("Jamie", "Which herbs are easiest to grow indoors?"));
        videos[2].AddComment(new Comment("Parker", "Looking forward to planting this spring."));

        videos[3].AddComment(new Comment("Robin", "The finished desk looks fantastic."));
        videos[3].AddComment(new Comment("Chris", "I appreciate the step-by-step instructions."));
        videos[3].AddComment(new Comment("Lee", "What kind of wood did you use?"));

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.LengthSeconds} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.CommenterName}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}
