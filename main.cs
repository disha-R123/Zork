using System;

public class Program
{

    public static Boolean isDead = false;

    public static Boolean isStinky = false;

    public static void setIsDead(Boolean b)
    {
        isDead = b;
        if (isDead)
        {
            Console.WriteLine();
            Console.WriteLine("You have died.");
            Console.WriteLine("Would you like to try again? (yes/no)");
            string answer = Console.ReadLine().ToLower();
            if (answer.Contains("y"))
            {
                // reset some global state and restart the game
                isDead = false;
                isStinky = false;
                try
                {
                    // reseting elevator conversation state if present
                    Elevator.Migueled = (false, 0);
                }
                catch { }

                Console.WriteLine();
                Console.WriteLine("Restarting game...");
                Console.WriteLine("");
                init();
            }
            else
            {
                Console.WriteLine("Goodbye.");
                Environment.Exit(0); //exits the program with an exit code
            }
        }
    }
    
    public static void init(){
        Console.WriteLine("");
        Console.WriteLine("INSTRUCTIONS: ");
        Console.WriteLine("If a word is in all CAPS, the input is the word in all CAPS");
        Console.WriteLine("If a word is in 'single quotes' it means an action must be performed on it");
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Welcome to EASTON HALL");
        Console.WriteLine("");


        Console.WriteLine("~Yawn~*");
        Console.WriteLine("*blink* *blink*");
        Dorm.dorm_init();
    }

    

    public static void Main(string[] args)
    {
        init();
    }

}




















