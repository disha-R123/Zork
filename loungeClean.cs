using System;

//when # not stinky
public class LoungeClean
{
    public static void lounge1_init()
    {
        Console.WriteLine("As you open the door you are hit with a pungent smell.");
        Console.WriteLine("You look around and see an AIRFRESHENER and a COMMUNAL FRIDGE.");
        Console.WriteLine("Do you go to the FRIDGE or GRAB THE AIRFRESHENER?");
        string nav = Console.ReadLine().ToLower();
        lounge1_nav(nav);
    }

    public static void lounge1_nav(string s)
    {
        if (s.Contains("fridge") || s.Contains("open"))
        {
            Console.WriteLine("You open the COMMUNAL FRIDGE door");
            Console.WriteLine("You see something in the back...");
            Console.WriteLine("What do you do?");
            string nav = Console.ReadLine().ToLower();
            handle_fridge_nav(nav);
        }
        else if (s.Contains("air") || s.Contains("grab") || s.Contains("airfreshener"))
        {
            Console.WriteLine("You see that the airfreshner has a citrus smell; do you risk it? yes/no");
            handle_airfreshener_choice();
        }
        else if (s.Contains("hallway") || s.Contains("return"))
        {
            Console.WriteLine("You decide to return to the HALLWAY");
            Hallway.hallway_init();
        }
        else
        {
            bad_input("Did not understand... Do you want to open the FRIDGE or RETURN TO THE HALLWAY?", () => lounge1_nav(Console.ReadLine().ToLower()));
        }
    }

    private static void handle_airfreshener_choice()
    {
        string yn = Console.ReadLine().ToLower();
        if (yn.Contains("yes") || yn.Contains("y"))
        {
            Console.WriteLine("You spray the airfreshener, but the citrus smell mixes with the pungent smell of the lounge");
            Console.WriteLine("You suddenly can't breathe, the smell is too strong and you DIE");
            Program.setIsDead(true);
            return;
        }

        if (yn.Contains("no") || yn.Contains("n"))
        {
            Console.WriteLine("You decide not to spray it");
            Console.WriteLine("Do you open the FRIDGE, or RETURN TO THE HALLWAY?");
            string nav = Console.ReadLine().ToLower();
            if (nav.Contains("hallway") || nav.Contains("return"))
            {
                Console.WriteLine("You decide to return to the HALLWAY");
                Hallway.hallway_init();
            }
            else if (nav.Contains("fridge"))
            {
                Console.WriteLine("You open the COMMUNAL FRIDGE door");
                Console.WriteLine("You see something in the back...");
                Console.WriteLine("What do you do?");
                nav = Console.ReadLine().ToLower();
                handle_fridge_nav(nav);
            }
            else
            {
                bad_input("Did not understand... Do you want to open the FRIDGE or RETURN TO THE HALLWAY?", handle_airfreshener_choice);
            }
            return;
        }

        bad_input("Sorry I couldn't understand... Do you spray the airfreshner? (Reply with either 'yes' or 'no')", handle_airfreshener_choice);
    }

    private static void handle_fridge_nav(string s)
    {
        if (s.Contains("look") || s.Contains("grab") || s.Contains("food") || s.Contains("investigate"))
        {
            Console.WriteLine("You look into the fridge...");
            Console.WriteLine("uh oh.... whats that...");
            Console.WriteLine("You see a decapitated head covered in ice");
            Console.WriteLine("AHHHHHH");
            Console.WriteLine("*click* the door unlocks and your friend Jeff enters");
            Console.WriteLine("'You weren't supposed to see that' he says and then traps you in a corner");
            Console.WriteLine("Do you FIGHT or ACCEPT YOUR FATE?");
            handle_fridge_outcome();
        }
        else if (s.Contains("ignore") || s.Contains("hallway") || s.Contains("return"))
        {
            Console.WriteLine("You decide to ignore whats in the fridge...");
            Console.WriteLine("Now do you return to the HALLWAY or use the 'airfreshener' ?");
            string nav = Console.ReadLine().ToLower();
            lounge1_nav(nav);

        }
    }

    private static void handle_fridge_outcome()
    {
        string outcome = Console.ReadLine().ToLower();
        if (outcome.Contains("fight"))
        {
            Console.WriteLine("You grab Jeff and pull him to the ground");
            Console.WriteLine("You drag him to a window and defenestrate him");
            Console.WriteLine("At that moment you hear a loud yell and its Jeff's girlfriend");
            Console.WriteLine("She comes running at you with a knife");
            Console.WriteLine("*pchhh* She stabs you and you fall backwards");
            Console.WriteLine("You hit your head and bleed out on the floor");
            Console.WriteLine("You are DEAD");
            Program.setIsDead(true);
        }
        else if (outcome.Contains("accept") || outcome.Contains("accept your fate"))
        {
            Console.WriteLine("You accept your fate and Jeff pins you against the window and defenestrates (def: to throw out a window) you");
            Console.WriteLine("You are DEAD");
            Program.setIsDead(true);
        }
        else
        {
            bad_input("Did not understand...Try Again: ", handle_fridge_outcome);
        }
    }

    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}