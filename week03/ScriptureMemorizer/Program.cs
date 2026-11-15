using System;

// Extra creativity: this program adds a clean menu flow, random memory prompts,
// and matching underscore lengths so the scripture is easier to memorize step by step.
class Program
{
    static string GetRandomPrompt()
    {
        string[] prompts =
        {
            "Prompt 1: What does the scripture teach about trust?",
            "Prompt 2: What is the main idea of this verse?",
            "Prompt 3: What should you do when you need guidance?",
            "Prompt 4: Why should you trust the Lord?",
            "Prompt 5: Can you say the verse from memory?",
            "Prompt 6: What does this scripture say about understanding?"
        };

        Random random = new Random();
        int index = random.Next(prompts.Length);
        return prompts[index];
    }

    static void Main()
    {
        Scripture scripture = new Scripture(
            "Proverbs",
            3,
            5,
            6,
            "Trust in the Lord with all thine heart and lean not unto thine own understanding.");

        Console.WriteLine("Scripture Memorizer");

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetReferenceText());
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();
            Console.WriteLine(GetRandomPrompt());
            Console.WriteLine("Press Enter to hide a few words, or type 'quit' to exit.");
            string input = Console.ReadLine();

            if (input == "quit")
            {
                break;
            }

            if (input == "")
            {
                scripture.HideRandomWords();

                if (scripture.AllWordsHidden())
                {
                    Console.Clear();
                    Console.WriteLine(scripture.GetReferenceText());
                    Console.WriteLine(scripture.GetDisplayText());
                    Console.WriteLine();
                    Console.WriteLine("You memorized the scripture!");
                    break;
                }
            }
        }
    }
}
