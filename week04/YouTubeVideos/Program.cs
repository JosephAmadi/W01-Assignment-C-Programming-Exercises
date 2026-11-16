using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to Learn C#", "Coding Teacher", 425);
        video1.AddComment(new Comment("Ava", "Great beginner explanation!"));
        video1.AddComment(new Comment("Mason", "This helped me understand classes."));
        video1.AddComment(new Comment("Zoe", "I liked the examples."));
        video1.AddComment(new Comment("Noah", "Very clear and easy to follow."));

        Video video2 = new Video("Object-Oriented Programming Basics", "Tech Mentor", 510);
        video2.AddComment(new Comment("Emma", "This is a great intro to OOP."));
        video2.AddComment(new Comment("Liam", "I now understand encapsulation better."));
        video2.AddComment(new Comment("Sophia", "The examples were practical."));
        video2.AddComment(new Comment("Jacob", "Very helpful summary."));

        Video video3 = new Video("How to Build a Console App", "App Builder", 390);
        video3.AddComment(new Comment("Olivia", "This made the project easier."));
        video3.AddComment(new Comment("Ethan", "Nice tips on staying organized."));
        video3.AddComment(new Comment("Mia", "The code examples were clear."));
        video3.AddComment(new Comment("Lucas", "I want to build something like this."));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
        }
    }
}
