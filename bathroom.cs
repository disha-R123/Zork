using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

public class Bathroom
{
    static Boolean inBathroom = false;
    public static void bathroom_init()
    {
        if (!inBathroom)
        {
            Console.WriteLine("You are now in the BATHROOM");
            inBathroom = true;
        } 
        
        Console.WriteLine("You see a 'door' to the HALLWAY, a 'sink', 'toilet', and 'shower'");
        Console.WriteLine("What do you do?");
        string nav = Console.ReadLine().ToLower();
        Bathroom.bathroom_nav(nav);
    }

    public static void bathroom_nav(string s)
    {
        if (s.Contains("door"))
        {
            Console.WriteLine("You are now leaving the BATHROOM...");
            inBathroom = false;
            Hallway.hallway_init();

        }
        else if (s.Contains("sink"))
        {
            Console.WriteLine("You turn on the sink, but the water pressure is too high.....");
            Console.WriteLine("*P O P*");
            Console.WriteLine("THE SINK FAUCET BECOMES A PROJECTILE AND HITS YOU IN THE HEAD");
            Console.WriteLine("*C R A S H * * *");
            Console.WriteLine("You fall onto the dirty bathroom floor...");
            Console.WriteLine("Unfortunately you suffered severe brain trauma and DIED...");
            Program.setIsDead(true);

        }
        else if (s.Contains("toilet"))
        {
            Console.WriteLine("As you walking to the toilet, you slip on a mysterious liquid on the floor");
            Console.WriteLine("*S P L O O S H");
            Console.WriteLine("You fall into the toilet bowl and DROWN... unfortunate....");
            Program.setIsDead(true);
        }
        else if (s.Contains("shower"))
        {
            Console.WriteLine("CONGRATS ON TAKING A SHOWER!!!");
            Console.WriteLine("no one could ever catch you being smelly");
            Console.WriteLine("What do you do now? (highly recomend using the DOOR back to the HALLWAY.....)");
            Program.isStinky = false;
            string nav = Console.ReadLine().ToLower();
            bathroom_nav(nav);
        }
        else
        {
            bad_input("I did not understand.....", bathroom_init);
        }
    }

    
    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}
