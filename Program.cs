using System;

namespace DiceSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.WriteLine("How many dice rolls would you like to simulate?");

            // capture the string input
            string input = Console.ReadLine();

            // Convert string to integer 
            int numRolls = int.Parse(input);

            // Test it out to make sure it works
            Console.WriteLine("Progagating " + numRolls + " rolls... ");
            // Inside your Main method:
            DiceRoller dr = new DiceRoller();
            int[] totals = dr.SimulateRolls(numRolls);

            //print header lines
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine("Total number of rolls = " + numRolls + ".\n");

           for (int i = 2; i <= 12; i++)
            {
                //totals is how many times 'i' was rolled
                // numRolls is the total rolls
                // We multiply by 100 to get a number like 18.0 instead of .18
                double percentage = (double)totals[i] / numRolls * 100;

                // Now we print the number like ("2: ")
                // Use Console.Write so the asterisks stay on the SAME line!
                Console.Write(i + ": ");
                // whatever the percentage is, round it and print that many asterisks
                for (int j = 0; j < (int)percentage; j++)
                    // set j equal to zero, then state that the for loop runs while j less than the percentage, after print the asterisk, then add 1 to j, 
                {
                    Console.Write("*");
                }
                Console.WriteLine(); // move to the next line after the asterisks are done
            }
        }
    }
    class DiceRoller
    {
        public int[] SimulateRolls(int numberOfRolls)
        {
            //Initialize the array (size 13 to cover indices 0 - 12)
            int[] rollResults = new int[13];
            // Create a Random object
            Random rand = new Random();
            //Loop for the number of rolls specified
            for (int i = 0; i < numberOfRolls; i++)
            { 
                //Roll two dice (Next(1,7) gives a number a number between 1 and 6)
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1, 7);
                int sum = die1 + die2;
                rollResults[sum]++;
            }
            return rollResults;
        }
    }
}