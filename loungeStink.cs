using System;

// when # you are stinky 
public class LoungeStink
{
    public static void lounge2_init()
    {

        Console.WriteLine("You open the door to the LOUNGE. You see AIRFRESHENER, SHOWER WIPES, and BODYWASH.");
        Console.WriteLine("Do you grab the BODYWASH, AIRFRESHENER, or SHOWER WIPES?");
        string nav = Console.ReadLine().ToLower();
        lounge2_nav(nav);
    }

    public static void lounge2_nav(string s)
    {
        if (s.Contains("body") || s.Contains("wash") || s.Contains("bodywash"))
        {
            Console.WriteLine("You grab the bodywash");
            Console.WriteLine("Oh no! It's empty! I guess you can't take a shower in the lounge");
            Console.WriteLine("What do you do now?");
            string choice = Console.ReadLine().ToLower();
            lounge2_nav(choice);
        }
        else if (s.Contains("air") || s.Contains("fresh") || s.Contains("airfreshener"))
        {
            Console.WriteLine("You grab the 'airfreshener'");
            string airfreshener = Console.ReadLine().ToLower();
            while (airfreshener != "use the airfreshener")
            {
                Console.WriteLine("Hint: use the _____");
                airfreshener = Console.ReadLine().ToLower();
            }

            Console.WriteLine("You spray the airfreshener on yourself and you smell a little better");
            Program.isStinky = false;
            Console.WriteLine("*clink* a 'key' falls down");
            handle_key_sequence();
        }
        else if (s.Contains("shower") || s.Contains("wipe") || s.Contains("wipes"))
        {
            Console.WriteLine("You use shower wipes, and now smell like mix of clorox and sweat... Def not better.");
            Console.WriteLine("You dont really care and head back to the HALLWAY.");
            Hallway.hallway_nav();
        }
        else if (s.Contains("leave"))
        {
            Console.WriteLine("You try to leave but you notice a piece of 'paper' on the door");
            Console.WriteLine("What do you do?");
            string choice = Console.ReadLine().ToLower();
            lounge2_nav(choice);
        }
        else if (s.Contains("read") || s.Contains("paper") || s.Contains("look"))
        {
            Console.WriteLine("You read the paper");
            Console.WriteLine("'I locked you in' - Man ");
            Console.WriteLine("You are locked in");
            Console.WriteLine("You still see the SHOWER WIPES and AIRFRESHENER");
            Console.WriteLine("Do you grab the SHOWER WIPES or AIRFRESHENER?");
            string choice = Console.ReadLine().ToLower();
            lounge2_nav(choice);
        }
        else
        {
            bad_input("Did not understand...Try Again: ", () => lounge2_init());
        }
    }

    private static void handle_key_sequence()
    {
        Console.WriteLine("What do you do?");
        string pickUp = Console.ReadLine().ToLower();
        if (!pickUp.Contains("key"))
        {
            bad_input("I dont understand, try again", handle_key_sequence);
            return;
        }

        Console.WriteLine("You pick up the 'key'");
        Console.WriteLine("Should we LEAVE? yes/ no");
        string stinkyChoice = Console.ReadLine().ToLower();

        if (stinkyChoice == "yes")
        {
            Console.WriteLine("The 'door' to the HALLWAY is still locked...");
            Console.WriteLine("But we have a 'key' now.. What should you do?");
            string useChoice = Console.ReadLine().ToLower();
            if (useChoice.Contains("use") || useChoice.Contains("key"))
            {
                Console.WriteLine("You opened the door to the HALLWAY");
                Hallway.hallway_nav();
            }
            else
            {
                bad_input("I did not understand...Try Again: ", () => lounge2_init());
            }
        }
        else
        {
            Console.WriteLine("I guess you don't want to leave....");
            Console.WriteLine("You DIE alone in the LOUNGE");
            Program.setIsDead(true);
        }
    }

    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}