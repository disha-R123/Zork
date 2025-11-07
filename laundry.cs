using System;
//3 deaths
public class Laundry
{
    public static void laundry_init()
    {
        Console.WriteLine("");
        Console.WriteLine("You are now in the LAUNDRY ROOM");
        Console.WriteLine("You see a door to the BASEMENT behnind you");
        Console.WriteLine("The laundry room has its own microclimate; it is incredibly humid, practically its own jungle");
        if (Program.isStinky)
        {
            Console.WriteLine("Your scent is attracting random flies into the room.");
        }
        Console.WriteLine("");
        Console.WriteLine("You 'look' around and see something on one of the washing machines.");
        Console.WriteLine("What do you do?");

        string nav = Console.ReadLine().ToLower();
        laundry_nav(nav);
    }

    public static void laundry_nav(string n)
    {
        if (n.Contains("look") || n.Contains("see") || n.Contains("wash"))
        {
            Console.WriteLine("You look closer and see that it is some sort of fungi.");
            fungi_choice();
        }
        else if (n.Contains("basement"))
        {
            Console.WriteLine("You try and open the door but its locked....");
            Console.WriteLine("You 'look' around again and see something on one of the washing machines....");
            Console.WriteLine("What do you do?");
            string nav = Console.ReadLine().ToLower();
            laundry_nav(nav);

        }
        else
        {
            bad_input("I did not understand; try again: (maybe try and 'look') ", () => laundry_init());
        }
    }

    private static void fungi_choice()
    {
        Console.WriteLine("What do you do?");
        string choice = Console.ReadLine().ToLower();

        if (choice.Contains("touch"))
        {
            Console.WriteLine("You touched the fungi!");
            Console.WriteLine("It exploded and left a beautiful lavender scent.");
            if (Program.isStinky)
            {
                Console.WriteLine("All of the flies following you fly away.");
                Console.WriteLine("You finally smell good now!!");
                Program.isStinky = false;
            }
            exit_choice();
        }
        else if (choice.Contains("eat"))
        {
            Console.WriteLine("You ate the fungi. Are you dumb?");
            Console.WriteLine("The mushroom causes you to violently throw up, eventually making you even throw up your organs.");
            Console.WriteLine("YOU DIE!!!!");
            Program.setIsDead(true);
        }
        else if (choice.Contains("ignore"))
        {
            if (Program.isStinky)
            {
                giant_fly_sequence();
            }
            else
            {
                Console.WriteLine("You ignore the fungi.");
                plant_ending_sequence();
            }
        }
        else
        {
            bad_input("I didn't understand; maybe try touching, eating or ignoring it.... ", fungi_choice);
        }
    }

    private static void giant_fly_sequence()
    {
        Console.WriteLine("Your stench is getting even stronger.");
        Console.WriteLine("*buzz* *buzz*");
        Console.WriteLine("What's that? you think.");
        Console.WriteLine("Which direction is that noise coming from? (down left right front back up)");
        string dir = Console.ReadLine().ToLower();
        check_direction(dir);
    }

    private static void check_direction(String dir)
    {

        if (dir.Contains("up"))
        {
            Console.WriteLine("You look up and see a giant fly.");
            Console.WriteLine("It lands on you and sucks out all of your blood.");
            Console.WriteLine("I guess it thought you were a dead animal???.");
            Console.WriteLine("Anyways, YOU DIE!!!");
            Program.setIsDead(true);
        }
        else if (dir.Contains("down") || dir.Contains("left") || dir.Contains("right"))
        {
            Console.WriteLine("You look " + dir + " and see nothing.");
            Console.WriteLine("Give another direction");
            dir = Console.ReadLine().ToLower();
            check_direction(dir);
        }
        else
        {
            bad_input("I didn't understand; Type in a directiion next time.... ", giant_fly_sequence);
        }
    }

    private static void plant_ending_sequence()
    {
        Console.WriteLine("Do you want to leave the laundry room? yes/no");
        string leave = Console.ReadLine().ToLower();

        if (leave.Contains("yes"))
        {
            Basement.basement_init();
        }
        else if (leave.Contains("no"))
        {

            Console.WriteLine("You love the jungle like climate of the laundry room and decide to buy several tropical plants to raise in there");
            Console.WriteLine("You spend every hour of every day in there raising your plants until you become known as the crazy plant person of the basement laundry room ");
            Console.WriteLine("Eventually you illegally ship a plant from Brazil to raise but the FBI catches you and you get sentenced");
            Console.Write(" to life in prison where you rot for the rest of your life.");
            Console.WriteLine("YOU DIE!!! (in maybe 50- 60 yrs or so)");
            Program.setIsDead(true);
        }
        else
        {
            bad_input("I didn't understand; try again: ", () => plant_ending_sequence());
        }
    }

    private static void exit_choice()
    {
        Console.WriteLine("Do you want to go back to the Hallway? yes/no");
        string choice = Console.ReadLine().ToLower();

        if (choice == "yes" || choice == "no")  // Either way we go back
        {
            Basement.basement_init();
        }
        else
        {
            bad_input("I didn't understand; try again: ", () => exit_choice());
        }
    }

    private static void bad_input(String message, Action retryFunction)
    {
        Console.WriteLine(message);
        retryFunction();
    }
}