using System;

public class Basement
{
    public static void basement_init()
    {
        Console.WriteLine("You are now in the BASEMENT");
        Console.WriteLine("You look around and see a DOOR to the LAUNDRY ROOM a DARK HALLWAY, and an ELEVATOR behind you");
        ask_basement();
    }

    public static void ask_basement()
    {
        Console.WriteLine("Do you OPEN THE DOOR, go into the DARK HALLWAY, or go into the ELEVATOR?");
        string nav = Console.ReadLine().ToLower();
        basement_nav(nav);
    }

    public static void basement_nav(string s)
    {
        if (s.Contains("door") || s.Contains("laundry"))
        {
            Laundry.laundry_init();
        }
        else if (s.Contains("hallway"))
        {
            DarkHallway.d_hallway_init();
        }
        else if (s.Contains("elevator"))
        {
            Elevator.elevator_init(Elevator.Floors.BASEMENT);
        }
        else
        {
            bad_input("Did not understand....Try again...", ask_basement);
        }
    }
    
    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}
