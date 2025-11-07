using System;

public class Dorm
{
    //private string nav;
    public static void dorm_init()
    {
        Console.WriteLine("");
        Console.WriteLine("You wake up on your floor in your DORM. You wake up in a sweat and you feel like the room is boiling you alive; looking around you see a 'door' and a 'window'.");
        Console.WriteLine("Do you open the DOOR or open the WINDOW?");
        String nav = Console.ReadLine().ToLower();
        dorm_nav(nav);
    }

    public static void dorm_return()
    {
        Console.WriteLine("");
        Console.WriteLine("You are back in your DORM. The room is still boiling you alive");
        Console.WriteLine("Do you open the DOOR or open the WINDOW?");
        String nav = Console.ReadLine().ToLower();
        dorm_nav(nav);
    }

    public static void dorm_nav(String n)
    {
        if (n.Contains("door"))
        {
            Console.WriteLine("");
            Console.WriteLine("You opened the door to the HALLWAY!");
            Hallway.hallway_init();
        }
        else if (n.Contains("window"))
        {
            Console.WriteLine("");
            Console.WriteLine("You opened the window.. but you see a 'notice' on your AC");
            Console.WriteLine("Maybe you should 'read the notice'");
            string read = Console.ReadLine().ToLower();
            read_notice(read);

        } else
        {
            bad_input("Did not understand, Try Again: ", (s) => dorm_nav(s));     
        }
    }

    public static void read_notice(String r)
    {
        if(r.Contains("read"))
        {
            Console.WriteLine("");
            Console.WriteLine("You read the notice and it says 'DO NOT OPEN THE WINDOW' THERE IS A MOLD PROBLEM");
            Console.WriteLine("As you read the notice a strong gust of wind blows in mold spores through the window");
            Console.WriteLine("You breathe them in and you have an asthma attack and YOU DIE!!");
            Program.setIsDead(true);
        }
        else
        {
            bad_input("Did not understand, Try Again: ", (s) => read_notice(s));
        }
    }
    
    private static void bad_input(String message, Action<string> retryFunction)
    {
        Console.WriteLine(message);
        string retry = Console.ReadLine().ToLower();
        retryFunction(retry);
    }
}