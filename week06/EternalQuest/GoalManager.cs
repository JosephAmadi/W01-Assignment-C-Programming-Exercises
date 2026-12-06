using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Run()
    {
        bool keepRunning = true;

        while (keepRunning)
        {
            DisplayMenu();
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    DisplayGoals();
                    break;
                case "3":
                    RecordGoalEvent();
                    break;
                case "4":
                    DisplayScore();
                    break;
                case "5":
                    SaveGoals();
                    break;
                case "6":
                    LoadGoals();
                    break;
                case "7":
                    keepRunning = false;
                    Console.WriteLine("Keep working toward your goals!");
                    break;
                case null:
                    keepRunning = false;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 7.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine("1. Create a new goal");
        Console.WriteLine("2. List goals");
        Console.WriteLine("3. Record an event");
        Console.WriteLine("4. Show score and quest level");
        Console.WriteLine("5. Save goals");
        Console.WriteLine("6. Load goals");
        Console.WriteLine("7. Quit");
        Console.Write("Select a choice: ");
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        int goalType = ReadInteger("Which type of goal would you like to create? ", 1);

        if (goalType < 1 || goalType > 3)
        {
            Console.WriteLine("That goal type is not available.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadInteger("How many points is this goal worth? ", 0);

        if (goalType == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (goalType == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int targetCount = ReadInteger("How many times should it be accomplished for a bonus? ", 1);
            int bonusPoints = ReadInteger("How many bonus points are awarded when it is complete? ", 0);
            _goals.Add(new ChecklistGoal(name, description, points, targetCount, bonusPoints));
        }

        Console.WriteLine("Goal created.");
    }

    private void DisplayGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals yet.");
            return;
        }

        Console.WriteLine("Your goals are:");

        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }

    private void RecordGoalEvent()
    {
        List<Goal> availableGoals = new List<Goal>();

        foreach (Goal goal in _goals)
        {
            if (!goal.IsComplete())
            {
                availableGoals.Add(goal);
            }
        }

        if (availableGoals.Count == 0)
        {
            Console.WriteLine("There are no incomplete goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");

        for (int index = 0; index < availableGoals.Count; index++)
        {
            Console.WriteLine($"{index + 1}. {availableGoals[index].GetName()}");
        }

        int choice = ReadInteger("Which goal did you accomplish? ", 1);

        if (choice > availableGoals.Count)
        {
            Console.WriteLine("That goal number is not on the list.");
            return;
        }

        int pointsEarned = availableGoals[choice - 1].RecordEvent();
        _score += pointsEarned;
        Console.WriteLine($"Congratulations! You earned {pointsEarned} points.");
        Console.WriteLine($"Your new score is {_score}.");
    }

    private void DisplayScore()
    {
        int level = (_score / 100) + 1;
        int pointsToNextLevel = 100 - (_score % 100);

        Console.WriteLine($"Your current score is {_score} points.");
        Console.WriteLine($"Quest level: {level}");
        Console.WriteLine($"Points to the next level: {pointsToNextLevel}");
    }

    private void SaveGoals()
    {
        string fileName = ReadFileName("Enter a file name to save your goals: ");
        List<string> lines = new List<string> { _score.ToString() };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetSaveString());
        }

        try
        {
            File.WriteAllLines(fileName, lines);
            Console.WriteLine("Goals saved.");
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            Console.WriteLine("The goals could not be saved: " + exception.Message);
        }
    }

    private void LoadGoals()
    {
        string fileName = ReadFileName("Enter a file name to load your goals: ");

        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("That file could not be found.");
                return;
            }

            string[] lines = File.ReadAllLines(fileName);

            if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore) || loadedScore < 0)
            {
                Console.WriteLine("The save file is not valid.");
                return;
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
            {
                Goal goal = CreateGoalFromSaveString(lines[lineIndex]);

                if (goal == null)
                {
                    Console.WriteLine("The save file is not valid. Your current goals were not changed.");
                    return;
                }

                loadedGoals.Add(goal);
            }

            _goals = loadedGoals;
            _score = loadedScore;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            Console.WriteLine("The goals could not be loaded: " + exception.Message);
        }
    }

    private Goal CreateGoalFromSaveString(string line)
    {
        string[] parts = line.Split('|');

        if (parts.Length < 4 || !int.TryParse(parts[3], out int points) || points < 0)
        {
            return null;
        }

        if (parts[0] == "Simple" && parts.Length == 5 && bool.TryParse(parts[4], out bool isComplete))
        {
            return new SimpleGoal(parts[1], parts[2], points, isComplete);
        }

        if (parts[0] == "Eternal" && parts.Length == 4)
        {
            return new EternalGoal(parts[1], parts[2], points);
        }

        if (parts[0] == "Checklist" && parts.Length == 7
            && int.TryParse(parts[4], out int targetCount)
            && int.TryParse(parts[5], out int bonusPoints)
            && int.TryParse(parts[6], out int completedCount)
            && targetCount > 0 && bonusPoints >= 0 && completedCount >= 0 && completedCount <= targetCount)
        {
            return new ChecklistGoal(parts[1], parts[2], points, targetCount, bonusPoints, completedCount);
        }

        return null;
    }

    private int ReadInteger(string prompt, int minimum)
    {
        while (true)
        {
            Console.Write(prompt);
            string answer = Console.ReadLine();

            if (int.TryParse(answer, out int number) && number >= minimum)
            {
                return number;
            }

            Console.WriteLine($"Please enter a whole number that is {minimum} or greater.");
        }
    }

    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                return answer.Trim().Replace('|', '/');
            }

            Console.WriteLine("Please enter some text.");
        }
    }

    private string ReadFileName(string prompt)
    {
        Console.Write(prompt);
        string fileName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            return "eternalQuest.txt";
        }

        return fileName.Trim();
    }
}
