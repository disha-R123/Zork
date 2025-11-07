using System;
using System.IO.Compression;

public class Hallway
{
    //public static Boolean talkedMan = false; 
    public static void hallway_init()
    {
        Console.WriteLine("");
        Console.WriteLine("Welcome to the 3RD FLOOR HALLWAY!");
        Console.WriteLine("");
        //if (!talkedMan)
        // {
        Console.WriteLine("You look around you are standing in front of the ELEVATOR.");
            Console.WriteLine("You also see a 'door' to the LOUNGE, and further down you see a BATHROOM and a 'man' standing in front of the elevator");
            Console.WriteLine("Do you TALK to the man or IGNORE him?");
            string talk = Console.ReadLine().ToLower();
            hallway_man(talk);
       // }
        //else
        //{
         //   Console.WriteLine("You look around you are standing in front of the ELEVATOR. You also see a 'door' to the LOUNGE, and further down you see a BATHROOM. ");
            //hallway_nav();
        //}
    }

    public static void hallway_man(string t)
    {
        if (t == ("talk"))
        {
            //talkedMan = true;
            Console.WriteLine("");
            Console.WriteLine("You approach the 'man'.");
            Console.WriteLine("'I think something smells in here' he says as he stares directly at at you");
            Console.WriteLine("He asks you: 'When was the last time you took a shower?'");
            shower();
        }
        else if (t == ("ignore"))
        {
            hallway_nav();
        }
        else if (t == ("smell yourself"))
        {
            Console.WriteLine("");
            Console.WriteLine("You sniff yourself and see that you are stinky 🤮");
            Console.WriteLine("You ask the man: 'What should I do?'");
            Console.WriteLine("He says 'I think the LOUNGE might have something'");
            hallway_nav();
        }
        else
        {
            bad_input("Did not understand...Try Again: ", () => hallway_init());
        }
    }

    public static void hallway_nav()
    {
        Console.WriteLine("");
        Console.WriteLine("Do you go to the ELEVATOR or LOUNGE or BATHROOM? ");
        String nav = Console.ReadLine().ToLower();
          if (nav == ("elevator"))
          {
              Elevator.elevator_init(Elevator.Floors.THIRD);
          }
        else if (nav == ("lounge"))
        {
            Lounge.lounge_init();
        }
        else if (nav == ("bathroom"))
        {
            Bathroom.bathroom_init();
        }
        else
        {
            bad_input("Did not understand...Try Again: ", () => hallway_nav());
        }
    }

    public static void shower()
    {
        Console.WriteLine("");
        Console.WriteLine("When was the last time you took a shower? (0 - 500) days (Type a number): "); //item 4
        int days = Int32.Parse(Console.ReadLine());
        if (days > 0)
        { //if stinky
            Program.isStinky = true;
            Console.WriteLine("");
            Console.WriteLine("You reply: 'I took a shower " + days + " days ago ! 😬 '");
            Console.WriteLine("He replies: Bro you're stinky eww just smell yourself 🤢🤢");
            Console.WriteLine("");
            Console.WriteLine("Do you IGNORE the man or SMELL YOURSELF?");
            string talk = Console.ReadLine().ToLower();
            hallway_man(talk);
        }
    else if (days == 0)
        { //if not stinky
            Program.isStinky = false;
            Console.WriteLine("");
            Console.WriteLine("You reply: 'I took a shower " + days + " days ago ! :< '");
            Console.WriteLine("They reply 'Damn you're pretty clean for a CS major, I guess the smell is coming from somewhere else' and walk away");
            Console.WriteLine("Hmmmm....You think the smell is coming from either the LOUNGE or BATHROOM");
            hallway_nav();
        }
        else
        {
            Console.WriteLine("Did not understand (please write a number), Try Again:");
            shower();
        }      
    }

    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
    
}