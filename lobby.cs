using System;
using System.Text.RegularExpressions;

public class Lobby
{
    public static void lobby_init()
    {
        Console.WriteLine("");
        Console.WriteLine("You are now in the LOBBY");
        Console.WriteLine("You see a mysterious 'door', a 'whiteboard', ");
        Console.WriteLine("and the ELEVATOR behind you ");
        Console.WriteLine("");
        lobby_nav(ask_lobby());
    }

    public static string ask_lobby(){
        Console.WriteLine("Do you OPEN THE DOOR, get on the ELEVATOR or go to the 'whiteboard'");
        string nav = Console.ReadLine().ToLower();
        return nav;
    }

    public static void lobby_nav(string n)
    {
        if (n.Contains("door"))
        {
            Console.WriteLine("You open the door...");
            Outside.outside_init();
        }
        else if (n.Contains("read"))
        {
            Console.WriteLine("'Daily vote: Skibbidi toilet rizz (a), or omega rizzler gyatt(b) ");
            Console.WriteLine("What is your vote a or b?");
            string voting = Console.ReadLine();
            vote(voting);

        }
        else if (n.Contains("whiteboard"))
        {
            read_whiteboard();
        }
        else if (n.Contains("elevator"))
        {
            Console.WriteLine("* ding * ");
            Console.WriteLine("* the ELEVATOR door is now opening");
            Elevator.elevator_init(Elevator.Floors.LOBBY);
        }
        else
        {
            bad_input("Sorry, I did not understand... Try again...", lobby_init);
        }

    }

    public static void read_whiteboard()
    {
        Console.WriteLine("You approach the whiteboard, there's something written on it...");
        Console.WriteLine("What do you do?");
        string read = Console.ReadLine().ToLower();
        lobby_nav(read);
    }
    
    public static void vote(string vote){
        if (vote == "a")
        {
            Console.WriteLine("You voted correctly good job!");
        }
        else if (vote == "b"){
            Console.WriteLine("thats just wrong bro...");
        } else {
            Console.WriteLine("Sure trying to be different...Whatever man");
        }
        lobby_nav(ask_lobby());
        
    }
    
    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}