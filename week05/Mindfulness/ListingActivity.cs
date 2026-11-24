using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _usedPrompts;
    private List<string> _items;

    public ListingActivity()
        : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt peace or gratitude this month?",
            "Who are some of your personal heroes?"
        };
        _usedPrompts = new List<string>();
        _items = new List<string>();
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"--- {GetRandomUnusedItem(_prompts, _usedPrompts)} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        DateTime startTime = DateTime.Now;

        while (GetRemainingSeconds(startTime) > 0)
        {
            Console.Write("Item: ");
            string item = Console.ReadLine();

            if (item == null)
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(item))
            {
                _items.Add(item);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {_items.Count} items.");
        DisplayEndingMessage();
        _items.Clear();
    }
}
