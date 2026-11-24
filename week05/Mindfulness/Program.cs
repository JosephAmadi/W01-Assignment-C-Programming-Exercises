using System;

class Program
{
    static void Main()
    {
        // Creativity: reflection questions and activity prompts do not repeat until each list has been used.
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();

        while (true)
        {
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == null || choice == "4")
            {
                if (choice == "4")
                {
                    Console.WriteLine("Thank you for taking time to be mindful.");
                }

                break;
            }
            else if (choice == "1")
            {
                breathingActivity.Run();
            }
            else if (choice == "2")
            {
                reflectingActivity.Run();
            }
            else if (choice == "3")
            {
                listingActivity.Run();
            }
            else
            {
                Console.WriteLine("Please choose 1, 2, 3, or 4.");
                Console.WriteLine();
            }
        }
    }
}
