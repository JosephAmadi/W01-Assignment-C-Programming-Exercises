using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetDuration()
    {
        return _duration;
    }

    protected void DisplayStartingMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();

        while (true)
        {
            Console.Write("How long, in seconds, would you like for your session? ");
            string answer = Console.ReadLine();

            if (int.TryParse(answer, out _duration) && _duration > 0)
            {
                break;
            }

            Console.WriteLine("Please enter a number greater than zero.");
        }

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(2);
        Console.WriteLine($"You have completed the {_name} for {_duration} seconds.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        char[] animation = { '|', '/', '-', '\\' };
        int steps = seconds * 4;

        for (int i = 0; i < steps; i++)
        {
            Console.Write(animation[i % animation.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }

    protected int GetRemainingSeconds(DateTime startTime)
    {
        double remaining = _duration - (DateTime.Now - startTime).TotalSeconds;

        if (remaining <= 0)
        {
            return 0;
        }

        return (int)Math.Ceiling(remaining);
    }

    protected string GetRandomUnusedItem(List<string> items, List<string> usedItems)
    {
        if (usedItems.Count == items.Count)
        {
            usedItems.Clear();
        }

        List<string> availableItems = new List<string>();

        foreach (string item in items)
        {
            if (!usedItems.Contains(item))
            {
                availableItems.Add(item);
            }
        }

        int index = Random.Shared.Next(availableItems.Count);
        string selectedItem = availableItems[index];
        usedItems.Add(selectedItem);
        return selectedItem;
    }
}
