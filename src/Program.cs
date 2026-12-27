using System;

namespace GuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // I couldn't be bothered to add a check for reponses outside of y/n so it just finishes the program
            Console.WriteLine("[Y]/[N] START GUESSING GAME");
            string userSatus = Console.ReadLine().ToLower();


            // Note: Program is not actually Alive
            int textIndex = 0;
            String[] textArr =
            {
                "Excuse me?! No? It's not like I wanted you to play!",
                "Quit being so stubborn!",
                "Do you have any idea how hard I worked on this for you?",
                "I-I meant everybody! You're not special.",
                "Why even bother loading it if you're not going to play?!",
                "You have to be joking.",
                "But come on at least try it",
                "Forget I even asked."
            };


            while (userSatus == "n")
            {
                if (textIndex >= textArr.Length) { break; };

                Console.WriteLine(textIndex);
                Console.WriteLine(textArr[textIndex]);
                Console.WriteLine("[Y]/[N] START GUESSING GAME");

                userSatus = Console.ReadLine().ToLower();
                textIndex++;
            }

            while (userSatus == "y")
            {
                int attempts = 0;

                Random random = new Random();
                int target;
                int? guess = null;

                int? min = null;
                int? max = null;
                int range;
                int idealAttempts;

                bool isValid;

                do
                {

                    do
                    {
                        try
                        {
                            Console.Write("Set Minimum: ");
                            min = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Set Maximum: ");
                            max = Convert.ToInt32(Console.ReadLine());

                        }
                        catch (FormatException e)
                        {
                            Console.WriteLine("[Minimum] OR [Maximum] ARE NOT INTEGERS");
                            Console.WriteLine("SET NEW [Minimum] & [Maximum]");
                        }

                    }while (min is null || max is null);

                    
                    range = max!.Value - min!.Value;

                    isValid = (range > 0) ? true : false;

                    if (!isValid)
                    {
                        Console.WriteLine("INVALID [Minimum] AND [Maximum]");
                        Console.WriteLine("SET NEW [Minimum] & [Maximum]");
                    }

                }while (!isValid);


                Console.WriteLine("VALID [Minimum] AND [Maximum]");
                Console.WriteLine("SETTING UP GAME");
                target = random.Next(min!.Value, max!.Value + 1);
                idealAttempts = (int)Math.Ceiling(Math.Log2(range + 1)); //eww math

                do
                {
                    attempts++;
                    double winProb = 1.0 / (range + 1) * 100;

                    Console.WriteLine("RANGE: " + min + " <-> " + max);
                    Console.WriteLine("CHOICES: " + (range + 1));
                    Console.WriteLine("WIN CHANCE: " + winProb + "%");
                    
                    do
                    {
                        try
                        {
                            Console.Write("\vInput Guess: ");
                            guess = Convert.ToInt32(Console.ReadLine());

                        }
                        catch (FormatException e)
                        {   
                            guess = null;
                            Console.WriteLine("[Guess] IS NOT AN INTEGER");
                            Console.WriteLine("SET NEW [Guess]");
                        }

                    }while (guess is null);

                    

                    if (guess > target)
                    {
                        Console.WriteLine("Lower!");
                        if (guess - 1 < max)
                        {
                            max = guess - 1;
                        }
                    }
                    else if (guess < target)
                    {
                        Console.WriteLine("Higher!");
                        if (guess + 1 > min)
                        {
                            min = guess + 1;
                        }
                    }

                    range = max!.Value - min!.Value;
                    
                }while (guess != target);

                Console.WriteLine("\vYou Won in " + attempts + " tries!");


                if (attempts < idealAttempts)
                {
                    Console.WriteLine("Great Game");
                }
                else if (attempts < idealAttempts * 2)
                {
                    Console.WriteLine("Good Game");
                }
                else
                {
                    Console.WriteLine("BAD Game"); // BAD MORNING
                }

                Console.WriteLine("\v[Y]/[N] CONTINUE GUESSING GAME");
                userSatus = Console.ReadLine().ToLower();

            }
        }
    }
}
